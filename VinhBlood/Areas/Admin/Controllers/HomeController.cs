using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly VinhBloodContext _context;

        public HomeController(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalCampaigns = await _context.TbCampaigns.CountAsync();
            ViewBag.TotalRegistrations = await _context.TbRegisters.CountAsync();
            ViewBag.TotalBlogs = await _context.TbBlogs.CountAsync();
            ViewBag.TotalContacts = await _context.TbContacts.CountAsync();
            ViewBag.TotalMenus = await _context.TbMenus.CountAsync();
            ViewBag.TotalComments = await _context.TbBlogComments.CountAsync();
            ViewBag.TotalGifts = await _context.TbGifts.CountAsync();
            ViewBag.TotalNotifies = await _context.TbNotifies.CountAsync();
            ViewBag.TotalAccounts = await _context.TbAccounts.CountAsync();
            ViewBag.TotalDonors = await _context.TbDonors.CountAsync();
            ViewBag.TotalDonations = await _context.TbDonations.CountAsync();
            ViewBag.TotalVolumeMl = await _context.TbDonations.SumAsync(d => (int?)d.VolumeMl) ?? 0;
            ViewBag.TotalStockBags = await _context.TbStocks.SumAsync(s => (int?)s.Quantity) ?? 0;

            ViewBag.RecentRegistrations = await _context.TbRegisters
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .Include(r => r.Campaign)
                .OrderByDescending(r => r.RegisterDate)
                .Take(5)
                .ToListAsync();

            ViewBag.UpcomingCampaigns = await _context.TbCampaigns
                .OrderBy(c => c.StartDate)
                .Take(3)
                .ToListAsync();

            return View();
        }
    }
}
