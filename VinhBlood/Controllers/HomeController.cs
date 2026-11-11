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
            // Thống kê tổng hợp từ 3 bảng thực tế trong CSDL: tb_Donor, tb_Donation, tb_Campaign
            int totalDonors = await _context.TbDonors.CountAsync();
            int totalDonations = await _context.TbDonations.CountAsync();
            int totalCampaigns = await _context.TbCampaigns.CountAsync();

            ViewBag.TotalDonors = totalDonors.ToString("N0") + "+";
            ViewBag.TotalDonations = totalDonations.ToString("N0") + "+";
            ViewBag.TotalCampaigns = totalCampaigns.ToString("N0") + "+";

            // Top 3 sinh viên có số lần hiến máu nhiều nhất từ tb_Donor (kèm lớp, nhóm máu và lịch sử hiến)
            var activeStudents = await _context.TbDonors
                .Include(d => d.Class)
                .Include(d => d.BloodType)
                .Include(d => d.TbRegisters)
                    .ThenInclude(r => r.TbDonation)
                .Where(d => d.IsActive && (d.DonorType == "Student" || d.ClassId != null || !string.IsNullOrEmpty(d.StudentCode)))
                .ToListAsync();

            if (!activeStudents.Any())
            {
                activeStudents = await _context.TbDonors
                    .Include(d => d.Class)
                    .Include(d => d.BloodType)
                    .Include(d => d.TbRegisters)
                        .ThenInclude(r => r.TbDonation)
                    .Where(d => d.IsActive)
                    .ToListAsync();
            }

            ViewBag.topDonors = activeStudents
                .OrderByDescending(d => Math.Max(d.TotalDonationCount, d.TbRegisters.Count(r => r.TbDonation != null)))
                .ThenBy(d => d.DonorId)
                .Take(3)
                .ToList();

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

            // Dữ liệu động từ CSDL cho các danh sách chọn trong Form đăng ký hiến máu trang chủ
            var regCampaigns = await _context.TbCampaigns
                .Where(c => c.IsPublished)
                .OrderBy(c => c.Status == "Open" ? 0 : 1)
                .ThenBy(c => c.StartDate)
                .ToListAsync();
            if (!regCampaigns.Any())
            {
                regCampaigns = await _context.TbCampaigns
                    .OrderBy(c => c.Status == "Open" ? 0 : 1)
                    .ThenBy(c => c.StartDate)
                    .ToListAsync();
            }
            ViewBag.regCampaigns = regCampaigns;

            var regDepartments = await _context.TbDepartments
                .Where(d => d.IsActive)
                .OrderBy(d => d.DepartmentId)
                .ToListAsync();
            if (!regDepartments.Any())
            {
                regDepartments = await _context.TbDepartments.OrderBy(d => d.DepartmentId).ToListAsync();
            }
            ViewBag.regDepartments = regDepartments;

            var regClasses = await _context.TbClasses
                .Where(c => c.IsActive)
                .OrderBy(c => c.ClassId)
                .ToListAsync();
            if (!regClasses.Any())
            {
                regClasses = await _context.TbClasses.OrderBy(c => c.ClassId).ToListAsync();
            }
            ViewBag.regClasses = regClasses;

            ViewBag.regBloodTypes = await _context.TbBloodTypes
                .OrderBy(b => b.BloodTypeId)
                .ToListAsync();

            var regGifts = await _context.TbGifts
                .Where(g => g.IsActive)
                .OrderBy(g => g.GiftId)
                .ToListAsync();
            if (!regGifts.Any())
            {
                regGifts = await _context.TbGifts.OrderBy(g => g.GiftId).ToListAsync();
            }
            ViewBag.regGifts = regGifts;

            return View();
        }

        public IActionResult About()
        {
            return RedirectToAction("Index", "About");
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
