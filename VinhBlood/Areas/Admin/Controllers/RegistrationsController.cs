using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RegistrationsController : Controller
    {
        private readonly VinhBloodContext _context;

        public RegistrationsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Registrations
        public async Task<IActionResult> Index(int? campaignId, string? status, string? search)
        {
            var query = _context.TbRegisters
                .Include(r => r.Campaign)
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .AsQueryable();

            if (campaignId.HasValue && campaignId.Value > 0)
            {
                query = query.Where(r => r.CampaignId == campaignId.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(r => r.Status == status);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(r => r.Donor.FullName.ToLower().Contains(s)
                                      || r.Donor.Phone.Contains(s)
                                      || r.Code.ToLower().Contains(s));
            }

            var list = await query.OrderByDescending(r => r.RegisterDate).ToListAsync();

            ViewBag.Campaigns = new SelectList(await _context.TbCampaigns.OrderBy(c => c.StartDate).ToListAsync(), "CampaignId", "Name", campaignId);
            ViewBag.SelectedCampaignId = campaignId;
            ViewBag.SelectedStatus = status;
            ViewBag.Search = search;

            return View(list);
        }

        // GET: Admin/Registrations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var registration = await _context.TbRegisters
                .Include(r => r.Campaign)
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .FirstOrDefaultAsync(m => m.RegisterId == id);

            if (registration == null) return NotFound();

            return View(registration);
        }

        // POST: Admin/Registrations/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var reg = await _context.TbRegisters.FindAsync(id);
            if (reg != null)
            {
                reg.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cập nhật trạng thái phiếu đăng ký thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Registrations/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reg = await _context.TbRegisters
                .Include(r => r.Donor)
                .Include(r => r.TbDonation)
                .FirstOrDefaultAsync(r => r.RegisterId == id);

            if (reg != null)
            {
                if (reg.TbDonation != null || reg.Status == "Completed")
                {
                    TempData["ErrorMessage"] = $"Hồ sơ đăng ký {reg.Code} ({reg.Donor?.FullName}) đã được lấy máu thành công nên không thể xóa để bảo toàn dữ liệu hiến máu!";
                    return RedirectToAction(nameof(Index));
                }

                try
                {
                    _context.TbRegisters.Remove(reg);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Đã xóa đơn đăng ký {reg.Code} thành công!";
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "Không thể xóa đơn đăng ký này do có ràng buộc dữ liệu liên quan!";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

