using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DonorsController : Controller
    {
        private readonly VinhBloodContext _context;

        public DonorsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Admin/Donors
        public async Task<IActionResult> Index(string? search, int? departmentId, int? bloodTypeId, int page = 1)
        {
            var query = _context.TbDonors
                .Include(d => d.BloodType)
                .Include(d => d.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.TbRegisters)
                .ThenInclude(r => r.TbDonation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(d => d.FullName.Contains(term)
                    || (d.StudentCode != null && d.StudentCode.Contains(term))
                    || d.Phone.Contains(term)
                    || (d.CitizenId != null && d.CitizenId.Contains(term))
                    || d.Code.Contains(term));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(d => d.Class != null && d.Class.DepartmentId == departmentId.Value);
            }

            if (bloodTypeId.HasValue && bloodTypeId.Value > 0)
            {
                query = query.Where(d => d.BloodTypeId == bloodTypeId.Value);
            }

            var donors = await query
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();

            ViewBag.Departments = await _context.TbDepartments.OrderBy(d => d.Name).ToListAsync();
            ViewBag.BloodTypes = await _context.TbBloodTypes.ToListAsync();
            ViewBag.Search = search;
            ViewBag.SelectedDepartmentId = departmentId;
            ViewBag.SelectedBloodTypeId = bloodTypeId;

            // Metrics
            ViewBag.TotalDonors = donors.Count;
            ViewBag.TotalStudents = donors.Count(d => d.DonorType == "Student");
            ViewBag.TotalExternal = donors.Count(d => d.DonorType != "Student");

            return View(donors);
        }

        // GET: /Admin/Donors/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var donor = await _context.TbDonors
                .Include(d => d.BloodType)
                .Include(d => d.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.TbRegisters)
                .ThenInclude(r => r.Campaign)
                .Include(d => d.TbRegisters)
                .ThenInclude(r => r.TbDonation)
                .ThenInclude(dn => dn.BloodType)
                .FirstOrDefaultAsync(d => d.DonorId == id);

            if (donor == null)
            {
                return NotFound("Không tìm thấy hồ sơ người hiến máu!");
            }

            var donations = donor.TbRegisters.Where(r => r.TbDonation != null).Select(r => r.TbDonation!).OrderByDescending(d => d.DonationDate).ToList();
            var registrations = donor.TbRegisters.OrderByDescending(r => r.RegisterDate).ToList();
            var totalMl = donations.Sum(d => d.VolumeMl);
            string cardQrData = $"🩸 THẺ HIẾN MÁU ĐIỆN TỬ - ĐH VINH\n" +
                                $"Họ tên: {donor.FullName}\n" +
                                $"Mã ID: {donor.Code}\n" +
                                (!string.IsNullOrWhiteSpace(donor.StudentCode) ? $"MSSV: {donor.StudentCode}\n" : "") +
                                $"SĐT: {donor.Phone}\n" +
                                $"Nhóm máu: {(donor.BloodType?.Name ?? "Chưa rõ")}\n" +
                                $"Đã hiến: {donations.Count} lần ({totalMl} ml)\n" +
                                $"CLB VinhBlood";

            ViewBag.Donations = donations;
            ViewBag.Registrations = registrations;
            ViewBag.TotalMl = totalMl;
            ViewBag.CardQrData = cardQrData;

            return View(donor);
        }

        // GET: /Admin/Donors/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.BloodTypeId = new SelectList(await _context.TbBloodTypes.ToListAsync(), "BloodTypeId", "Name");
            ViewBag.ClassId = new SelectList(await _context.TbClasses.Include(c => c.Department).ToListAsync(), "ClassId", "Name");
            return View();
        }

        // POST: /Admin/Donors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbDonor donor)
        {
            if (string.IsNullOrWhiteSpace(donor.Code))
            {
                donor.Code = "DN" + DateTime.Now.ToString("yyMMddHHmmss");
            }
            donor.CreatedDate = DateTime.Now;
            donor.IsActive = true;

            _context.TbDonors.Add(donor);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Thêm mới hồ sơ sinh viên {donor.FullName} thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Donors/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var donor = await _context.TbDonors.FindAsync(id);
            if (donor == null)
            {
                return NotFound();
            }

            ViewBag.BloodTypeId = new SelectList(await _context.TbBloodTypes.ToListAsync(), "BloodTypeId", "Name", donor.BloodTypeId);
            ViewBag.ClassId = new SelectList(await _context.TbClasses.Include(c => c.Department).ToListAsync(), "ClassId", "Name", donor.ClassId);

            return View(donor);
        }

        // POST: /Admin/Donors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbDonor donor)
        {
            if (id != donor.DonorId)
            {
                return NotFound();
            }

            var existing = await _context.TbDonors.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.FullName = donor.FullName;
            existing.StudentCode = donor.StudentCode;
            existing.CitizenId = donor.CitizenId;
            existing.Phone = donor.Phone;
            existing.Email = donor.Email;
            existing.Gender = donor.Gender;
            existing.DateOfBirth = donor.DateOfBirth;
            existing.Address = donor.Address;
            existing.DonorType = donor.DonorType;
            existing.BloodTypeId = donor.BloodTypeId;
            existing.ClassId = donor.ClassId;
            existing.IsActive = donor.IsActive;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Cập nhật thông tin sinh viên {existing.FullName} thành công!";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Donors/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var donor = await _context.TbDonors.FindAsync(id);
            if (donor != null)
            {
                donor.IsActive = !donor.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã cập nhật trạng thái hồ sơ của {donor.FullName}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

