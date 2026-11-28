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

            // Thống kê chuyên môn Y tế / Bác sĩ
            ViewBag.WaitingScreeningCount = await _context.TbRegisters.CountAsync(r => r.Status == "CheckedIn");
            ViewBag.EligibleCount = await _context.TbRegisters.CountAsync(r => r.Status == "Eligible");
            ViewBag.PostponedCount = await _context.TbRegisters.CountAsync(r => r.Status == "Postponed");
            ViewBag.TodayDonationsCount = await _context.TbDonations.CountAsync(d => d.DonationDate.Date == DateTime.Today);
            ViewBag.TodayVolumeMl = await _context.TbDonations.Where(d => d.DonationDate.Date == DateTime.Today).SumAsync(d => (int?)d.VolumeMl) ?? 0;
            ViewBag.LowStockCount = await _context.TbStocks.CountAsync(s => s.Quantity < s.MinimumQuantity);

            // Danh sách sinh viên đang chờ Bác sĩ khám lâm sàng
            ViewBag.WaitingScreeningList = await _context.TbRegisters
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .Include(r => r.Campaign)
                .Where(r => r.Status == "CheckedIn")
                .OrderBy(r => r.AppointmentDate)
                .Take(6)
                .ToListAsync();

            // Thống kê Ban tổ chức (Organizer)
            ViewBag.OrganizerCheckedInCount = ViewBag.WaitingScreeningCount;
            ViewBag.OrganizerPendingCount = await _context.TbRegisters.CountAsync(r => r.Status == "Pending" || r.Status == "Confirmed");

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
