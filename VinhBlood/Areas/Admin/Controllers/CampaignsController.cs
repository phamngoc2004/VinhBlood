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

            if (ModelState.IsValid)
            {
                try
                {
                    campaign.UpdatedDate = DateTime.Now;
                    _context.Update(campaign);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật thông tin chiến dịch thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TbCampaigns.Any(e => e.CampaignId == campaign.CampaignId))
                        return NotFound();
                    else
                        throw;
                }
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
            var campaign = await _context.TbCampaigns.FindAsync(id);
            if (campaign != null)
            {
                _context.TbCampaigns.Remove(campaign);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa chiến dịch thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

