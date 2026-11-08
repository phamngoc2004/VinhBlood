using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class DonorController : Controller
    {
        private readonly VinhBloodContext _context;

        public DonorController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Donor/Profile
        public async Task<IActionResult> Profile(string? studentCode)
        {
            int? accountId = HttpContext.Session.GetInt32("AccountId");
            TbDonor? donor = null;

            if (accountId.HasValue)
            {
                var account = await _context.TbAccounts
                    .Include(a => a.Donor)
                    .ThenInclude(d => d.BloodType)
                    .Include(a => a.Donor)
                    .ThenInclude(d => d.Class)
                    .ThenInclude(c => c.Department)
                    .FirstOrDefaultAsync(a => a.AccountId == accountId.Value);

                if (account != null)
                {
                    // Kiểm tra xem Donor hiện tại có hợp lệ không (tránh trường hợp bị trỏ nhầm vào donor mẫu ID=1 Nguyễn Văn An)
                    bool isInvalidDonor = (account.Donor == null) 
                                       || (account.Donor.DonorId == 1 && account.FullName != account.Donor.FullName);

                    if (!isInvalidDonor)
                    {
                        donor = account.Donor;
                    }
                    else
                    {
                        // Tìm kiếm xem đã có hồ sơ theo SĐT, Email hoặc Họ tên chưa (loại trừ hồ sơ mẫu #1 nếu tên khác)
                        donor = await _context.TbDonors
                            .Include(d => d.BloodType)
                            .Include(d => d.Class)
                            .ThenInclude(c => c.Department)
                            .FirstOrDefaultAsync(d => (d.DonorId != 1 || d.FullName == account.FullName) && (
                                                   (!string.IsNullOrEmpty(account.Phone) && d.Phone == account.Phone)
                                                || (!string.IsNullOrEmpty(account.Email) && d.Email == account.Email)
                                                || d.FullName == account.FullName));

                        if (donor == null)
                        {
                            // Tạo mới hồ sơ người hiến máu chuẩn theo thông tin của người dùng đăng nhập
                            donor = new TbDonor
                            {
                                Code = "DN" + DateTime.Now.ToString("yyMMddHHmmss"),
                                FullName = account.FullName,
                                Phone = string.IsNullOrWhiteSpace(account.Phone) ? ("09" + new Random().Next(10000000, 99999999).ToString()) : account.Phone,
                                Email = account.Email,
                                DonorType = "Student",
                                IsActive = true,
                                CreatedDate = DateTime.Now
                            };
                            _context.TbDonors.Add(donor);
                            await _context.SaveChangesAsync();
                        }

                        // Gán liên kết và lưu lại cho tài khoản
                        account.DonorId = donor.DonorId;
                        await _context.SaveChangesAsync();
                    }
                }
            }

            // Nếu tra cứu công khai theo mã sinh viên
            if (donor == null && !string.IsNullOrWhiteSpace(studentCode))
            {
                donor = await _context.TbDonors
                    .Include(d => d.BloodType)
                    .Include(d => d.Class)
                    .ThenInclude(c => c.Department)
                    .FirstOrDefaultAsync(d => d.StudentCode == studentCode.Trim() || d.Code == studentCode.Trim() || d.Phone == studentCode.Trim());
            }

            // Nếu người dùng chưa đăng nhập và không truyền mã tra cứu -> Chuyển hướng đăng nhập
            if (donor == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để xem hồ sơ và thẻ hiến máu của bạn!";
                return RedirectToAction("Login", "Account", new { returnUrl = "/Donor/Profile" });
            }

            // Tự động gom các đơn đăng ký trước đó có SĐT hoặc Email trùng khớp về hồ sơ này
            if (!string.IsNullOrEmpty(donor.Phone) || !string.IsNullOrEmpty(donor.Email))
            {
                var unlinked = await _context.TbRegisters
                    .Where(r => r.DonorId != donor.DonorId && r.Donor != null && (
                        (!string.IsNullOrEmpty(donor.Phone) && r.Donor.Phone == donor.Phone) ||
                        (!string.IsNullOrEmpty(donor.Email) && r.Donor.Email == donor.Email) ||
                        (r.Donor.FullName == donor.FullName)
                    ))
                    .ToListAsync();

                if (unlinked.Any())
                {
                    foreach (var u in unlinked)
                    {
                        u.DonorId = donor.DonorId;
                    }
                    await _context.SaveChangesAsync();
                }
            }

            // Lấy danh sách lịch sử đăng ký của chính người dùng này
            ViewBag.Registrations = await _context.TbRegisters
                .Include(r => r.Campaign)
                .Where(r => r.DonorId == donor.DonorId)
                .OrderByDescending(r => r.RegisterDate)
                .ToListAsync();

            // Lấy danh sách các lượt hiến máu và giấy chứng nhận thực tế của chính người dùng này
            ViewBag.Donations = await _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .Include(d => d.TbDonationGifts)
                .ThenInclude(dg => dg.Gift)
                .Where(d => d.Register.DonorId == donor.DonorId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            return View(donor);
        }

        // GET: /Donor/Certificate/5
        public async Task<IActionResult> Certificate(int id)
        {
            var donation = await _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.Register)
                .ThenInclude(r => r.Donor)
                .ThenInclude(dn => dn.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .FirstOrDefaultAsync(d => d.DonationId == id);

            if (donation == null)
            {
                return NotFound("Không tìm thấy thông tin giấy chứng nhận!");
            }

            return View(donation);
        }
    }
}

