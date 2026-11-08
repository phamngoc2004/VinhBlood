using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly VinhBloodContext _context;

        public HomeController(ILogger<HomeController> logger, VinhBloodContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // BÀI THỰC HÀNH 6: Truyền danh mục và dữ liệu mới nhất sang View qua ViewBag
            ViewBag.blogCategories = await _context.TbBlogCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            ViewBag.campaignNew = await _context.TbCampaigns
                .OrderBy(c => c.StartDate)
                .Take(3)
                .ToListAsync();

            ViewBag.blogNew = await _context.TbBlogs
                .Include(b => b.Category)
                .Where(b => b.Status == "Published")
                .OrderByDescending(b => b.PublishedDate ?? b.CreatedDate)
                .Take(3)
                .ToListAsync();

            return View();
        }

        public async Task<IActionResult> About()
        {
            var about = await _context.TbAbouts
                .Include(a => a.TbAboutFeatures)
                .FirstOrDefaultAsync(a => a.IsActive);

            return View(about);
        }

        public IActionResult Contact()
        {
            return RedirectToAction("Index", "Contact");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
