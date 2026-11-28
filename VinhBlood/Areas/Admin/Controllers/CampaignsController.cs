using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CampaignsController : Controller
    {
        private readonly VinhBloodContext _context;

        public CampaignsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Campaigns
        public async Task<IActionResult> Index()
        {
            var campaigns = await _context.TbCampaigns
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(campaigns);
        }

        // GET: Admin/Campaigns/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var campaign = await _context.TbCampaigns
                .Include(c => c.TbRegisters)
                    .ThenInclude(r => r.Donor)
                .FirstOrDefaultAsync(m => m.CampaignId == id);

            if (campaign == null) return NotFound();

            return View(campaign);
        }

        // GET: Admin/Campaigns/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Campaigns/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbCampaign campaign)
        {
            ModelState.Remove("Service");
            ModelState.Remove("CreatedByNavigation");

            if (ModelState.IsValid)
            {
                campaign.CreatedDate = DateTime.Now;
                if (string.IsNullOrWhiteSpace(campaign.Code))
                {
                    campaign.Code = "CD" + DateTime.Now.ToString("yyyy-MM");
                }
                if (campaign.ReceivedNumber == null)
                {
                    campaign.ReceivedNumber = 0;
                }
                _context.TbCampaigns.Add(campaign);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm chiến dịch hiến máu mới thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(campaign);
        }

        // GET: Admin/Campaigns/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var campaign = await _context.TbCampaigns.FindAsync(id);
            if (campaign == null) return NotFound();

            return View(campaign);
        }

        // POST: Admin/Campaigns/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbCampaign campaign)
        {
            if (id != campaign.CampaignId) return NotFound();

            var existing = await _context.TbCampaigns.FindAsync(id);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(campaign.Name))
            {
                ModelState.AddModelError("Name", "Vui lòng nhập tên chiến dịch!");
            }
            if (string.IsNullOrWhiteSpace(campaign.Location))
            {
                ModelState.AddModelError("Location", "Vui lòng nhập địa điểm tổ chức!");
            }

            ModelState.Remove("Service");
            ModelState.Remove("CreatedByNavigation");

            if (ModelState.IsValid)
            {
                existing.Code = string.IsNullOrWhiteSpace(campaign.Code) ? existing.Code : campaign.Code.Trim();
                existing.Name = campaign.Name.Trim();
                existing.Description = campaign.Description;
                existing.StartDate = campaign.StartDate;
                existing.EndDate = campaign.EndDate;
                existing.Location = campaign.Location.Trim();
                existing.TargetNumber = campaign.TargetNumber;
                existing.ReceivedNumber = campaign.ReceivedNumber ?? existing.ReceivedNumber;
                existing.Status = campaign.Status;
                existing.ImageUrl = campaign.ImageUrl;
                existing.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Cập nhật thông tin chiến dịch '{existing.Name}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(campaign);
        }

        // GET: Admin/Campaigns/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var campaign = await _context.TbCampaigns
                .FirstOrDefaultAsync(m => m.CampaignId == id);

            if (campaign == null) return NotFound();

            return View(campaign);
        }

        // POST: Admin/Campaigns/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var campaign = await _context.TbCampaigns
                .Include(c => c.TbRegisters)
                .FirstOrDefaultAsync(m => m.CampaignId == id);

            if (campaign != null)
            {
                if (campaign.TbRegisters.Any())
                {
                    TempData["ErrorMessage"] = $"Chiến dịch '{campaign.Name}' đã có {campaign.TbRegisters.Count} lượt sinh viên đăng ký/tham gia hiến máu. Để bảo toàn lịch sử hiến máu và ĐRL, bạn không thể xóa hoàn toàn mà nên chuyển trạng thái sang Đã kết thúc (Closed).";
                    return RedirectToAction(nameof(Index));
                }

                try
                {
                    _context.TbCampaigns.Remove(campaign);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Xóa chiến dịch '{campaign.Name}' thành công!";
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "Không thể xóa chiến dịch do đang có dữ liệu liên kết!";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

