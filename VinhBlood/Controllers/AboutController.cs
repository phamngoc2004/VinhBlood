using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class AboutController : Controller
    {
        private readonly VinhBloodContext _context;

        public AboutController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /About
        public async Task<IActionResult> Index()
        {
            var about = await _context.TbAbouts
                .Include(a => a.TbAboutFeatures.OrderBy(f => f.SortOrder))
                .FirstOrDefaultAsync(a => a.IsActive);

            // Thống kê số liệu thực tế của CLB để hiển thị trên trang Giới thiệu
            ViewBag.TotalDonors = await _context.TbDonors.CountAsync(d => d.IsActive);
            ViewBag.TotalDonations = await _context.TbDonations.CountAsync();
            ViewBag.TotalCampaigns = await _context.TbCampaigns.CountAsync();
            ViewBag.TotalVolumeMl = await _context.TbDonations.SumAsync(d => (int?)d.VolumeMl) ?? 0;

            return View(about);
        }
    }
}

