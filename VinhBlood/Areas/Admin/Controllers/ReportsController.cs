using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Areas.Admin.Models;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReportsController : Controller
    {
        private readonly VinhBloodContext _context;

        public ReportsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Admin/Reports
        public async Task<IActionResult> Index(int? campaignId)
        {
            var campaigns = await _context.TbCampaigns
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            ViewBag.Campaigns = campaigns;

            int activeCampaignId = campaignId ?? campaigns.FirstOrDefault()?.CampaignId ?? 0;
            ViewBag.SelectedCampaignId = activeCampaignId;

            // Query donations
            var donationsQuery = _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.Register)
                .ThenInclude(r => r.Donor)
                .ThenInclude(dn => dn.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .AsQueryable();

            if (activeCampaignId > 0)
            {
                donationsQuery = donationsQuery.Where(d => d.Register.CampaignId == activeCampaignId);
            }

            var donations = await donationsQuery.OrderByDescending(d => d.DonationDate).ToListAsync();

            // Nhóm theo nhóm máu
            var bloodGroupStats = donations
                .GroupBy(d => d.BloodType.Name)
                .Select(g => new BloodGroupStatViewModel { BloodType = g.Key, Count = g.Count(), TotalVolume = g.Sum(d => d.VolumeMl) })
                .ToList();

            // Nhóm theo Khoa / Viện
            var deptStats = donations
                .Where(d => d.Register.Donor.Class?.Department != null)
                .GroupBy(d => d.Register.Donor.Class!.Department.Name)
                .Select(g => new DepartmentStatViewModel { Department = g.Key, Count = g.Count(), TotalVolume = g.Sum(d => d.VolumeMl) })
                .OrderByDescending(g => g.Count)
                .ToList();

            ViewBag.BloodGroupStats = bloodGroupStats;
            ViewBag.DeptStats = deptStats;
            ViewBag.TotalDonations = donations.Count;
            ViewBag.TotalVolume = donations.Sum(d => d.VolumeMl);
            ViewBag.TotalStudents = donations.Count(d => !string.IsNullOrEmpty(d.Register.Donor.StudentCode));

            return View(donations);
        }

        // GET: /Admin/Reports/ExportTrainingPoints
        public async Task<IActionResult> ExportTrainingPoints(int? campaignId)
        {
            var query = _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.Register)
                .ThenInclude(r => r.Donor)
                .ThenInclude(dn => dn.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .Where(d => !string.IsNullOrEmpty(d.Register.Donor.StudentCode))
                .AsQueryable();

            if (campaignId.HasValue && campaignId.Value > 0)
            {
                query = query.Where(d => d.Register.CampaignId == campaignId.Value);
            }

            var students = await query.OrderBy(d => d.Register.Donor.FullName).ToListAsync();

            var sb = new StringBuilder();
            // UTF-8 BOM so Excel opens Vietnamese characters correctly
            sb.Append('\uFEFF');

            // Header row
            sb.AppendLine("STT,Mã Sinh Viên,Họ và Tên,Lớp Sinh Hoạt,Khoa / Viện Đào Tạo,Chiến Dịch Hiến Máu,Ngày Hiến Máu,Thể Tích (ml),Nhóm Máu,Mã Chứng Nhận,Điểm Rèn Luyện Cộng");

            int index = 1;
            foreach (var item in students)
            {
                var donor = item.Register.Donor;
                var camp = item.Register.Campaign;
                var certCode = $"VBD-{item.DonationDate.Year}-{item.DonationId:D5}";

                string line = $"{index}," +
                              $"\"{donor.StudentCode}\"," +
                              $"\"{donor.FullName}\"," +
                              $"\"{(donor.Class?.Name ?? "N/A")}\"," +
                              $"\"{(donor.Class?.Department?.Name ?? "Trường ĐH Vinh")}\"," +
                              $"\"{camp.Name}\"," +
                              $"\"{item.DonationDate:dd/MM/yyyy}\"," +
                              $"{item.VolumeMl}," +
                              $"\"{item.BloodType.Name}\"," +
                              $"\"{certCode}\"," +
                              $"\"+10 Điểm (TC3 Tình Nguyện)\"";

                sb.AppendLine(line);
                index++;
            }

            var fileName = $"DS_CongDiemRenLuyen_HienMau_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", fileName);
        }
    }
}

