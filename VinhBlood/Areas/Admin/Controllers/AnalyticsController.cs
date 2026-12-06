using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Areas.Admin.Models;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AnalyticsController : Controller
    {
        private readonly VinhBloodContext _context;

        public AnalyticsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Analytics
        public async Task<IActionResult> Index(int? campaignId, string? timeRange)
        {
            // Kiểm tra phân quyền truy cập
            if (!Function.IsStaffOrAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào mục Thống kê & Phân tích!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var vm = new AnalyticsViewModel
            {
                SelectedCampaignId = campaignId,
                SelectedTimeRange = string.IsNullOrEmpty(timeRange) ? "all" : timeRange,
                Campaigns = await _context.TbCampaigns.OrderByDescending(c => c.StartDate).ToListAsync()
            };

            // Xác định mốc thời gian lọc
            DateTime? startDateFilter = null;
            DateTime now = DateTime.Now;

            if (vm.SelectedTimeRange == "thisMonth")
            {
                startDateFilter = new DateTime(now.Year, now.Month, 1);
            }
            else if (vm.SelectedTimeRange == "last6Months")
            {
                startDateFilter = now.AddMonths(-6);
            }
            else if (vm.SelectedTimeRange == "thisYear")
            {
                startDateFilter = new DateTime(now.Year, 1, 1);
            }

            // 1. Truy vấn Donations
            var donationsQuery = _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.Register)
                    .ThenInclude(r => r.Donor)
                        .ThenInclude(dn => dn.Class)
                            .ThenInclude(c => c.Department)
                .Include(d => d.Register)
                    .ThenInclude(r => r.Campaign)
                .AsQueryable();

            if (campaignId.HasValue && campaignId.Value > 0)
            {
                donationsQuery = donationsQuery.Where(d => d.Register.CampaignId == campaignId.Value);
            }
            if (startDateFilter.HasValue)
            {
                donationsQuery = donationsQuery.Where(d => d.DonationDate >= startDateFilter.Value);
            }

            var donations = await donationsQuery.OrderByDescending(d => d.DonationDate).ToListAsync();

            // 2. Truy vấn Registrations
            var regQuery = _context.TbRegisters
                .Include(r => r.Donor)
                .Include(r => r.Campaign)
                .AsQueryable();

            if (campaignId.HasValue && campaignId.Value > 0)
            {
                regQuery = regQuery.Where(r => r.CampaignId == campaignId.Value);
            }
            if (startDateFilter.HasValue)
            {
                regQuery = regQuery.Where(r => r.RegisterDate >= startDateFilter.Value);
            }

            var registrations = await regQuery.ToListAsync();

            // 3. Tính toán các KPI tổng quan
            vm.TotalDonations = donations.Count;
            vm.TotalVolumeMl = donations.Sum(d => d.VolumeMl);
            vm.TotalRegistrations = registrations.Count;

            vm.EligibleCount = registrations.Count(r => r.Status == "Eligible" || r.Status == "Completed");
            vm.PostponedCount = registrations.Count(r => r.Status == "Postponed");
            vm.PendingScreeningCount = registrations.Count(r => r.Status == "CheckedIn" || r.Status == "Confirmed" || r.Status == "Pending");

            // Thống kê người hiến (Unique, Lần đầu, Nhắc lại)
            var uniqueDonorIds = donations.Select(d => d.Register.DonorId).Distinct().ToList();
            vm.TotalUniqueDonors = uniqueDonorIds.Count;

            var donorList = await _context.TbDonors
                .Where(dn => uniqueDonorIds.Contains(dn.DonorId))
                .ToListAsync();

            vm.RepeatDonors = donorList.Count(dn => dn.TotalDonationCount > 1);
            vm.FirstTimeDonors = Math.Max(0, vm.TotalUniqueDonors - vm.RepeatDonors);

            // Kho máu dự trữ
            var stocks = await _context.TbStocks.Include(s => s.BloodType).ToListAsync();
            vm.TotalStockBags = stocks.Sum(s => s.Quantity);
            vm.LowStockCount = stocks.Count(s => s.Quantity < s.MinimumQuantity);

            // 4. BIỂU ĐỒ 1: Xu hướng theo thời gian (Trend over Time)
            var trendGroups = donations
                .GroupBy(d => new { d.DonationDate.Year, d.DonationDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .TakeLast(12)
                .ToList();

            if (!trendGroups.Any())
            {
                // Fallback mốc tháng gần nhất nếu chưa có dữ liệu lọc
                for (int m = 5; m >= 0; m--)
                {
                    var dt = now.AddMonths(-m);
                    vm.TrendLabels.Add($"T{dt.Month:D2}/{dt.Year}");
                    vm.TrendVolumes.Add(0);
                    vm.TrendCounts.Add(0);
                }
            }
            else
            {
                foreach (var g in trendGroups)
                {
                    vm.TrendLabels.Add($"T{g.Key.Month:D2}/{g.Key.Year}");
                    vm.TrendVolumes.Add(g.Sum(d => d.VolumeMl));
                    vm.TrendCounts.Add(g.Count());
                }
            }

            // 5. BIỂU ĐỒ 2: Cơ cấu phân bổ Nhóm Máu
            var bloodGroups = donations
                .GroupBy(d => d.BloodType?.Name ?? "Chưa rõ")
                .OrderByDescending(g => g.Count())
                .ToList();

            foreach (var bg in bloodGroups)
            {
                vm.BloodLabels.Add(bg.Key);
                vm.BloodCounts.Add(bg.Count());
                vm.BloodVolumes.Add(bg.Sum(d => d.VolumeMl));
                double pct = vm.TotalDonations > 0 ? Math.Round((double)bg.Count() / vm.TotalDonations * 100, 1) : 0;
                vm.BloodPercentages.Add(pct);
            }

            // 6. BIỂU ĐỒ 3: Xếp hạng Top Khoa / Viện
            var deptGroups = donations
                .Where(d => d.Register.Donor?.Class?.Department != null)
                .GroupBy(d => d.Register.Donor.Class!.Department.Name)
                .Select(g => new { Dept = g.Key, Count = g.Count(), Volume = g.Sum(d => d.VolumeMl) })
                .OrderByDescending(g => g.Count)
                .Take(8)
                .ToList();

            foreach (var dg in deptGroups)
            {
                vm.DeptLabels.Add(dg.Dept);
                vm.DeptCounts.Add(dg.Count);
                vm.DeptVolumes.Add(dg.Volume);
            }

            // 7. BIỂU ĐỒ 4: Gói thể tích hiến (250ml, 350ml, 450ml)
            vm.Volume250Count = donations.Count(d => d.VolumeMl <= 250);
            vm.Volume350Count = donations.Count(d => d.VolumeMl > 250 && d.VolumeMl <= 350);
            vm.Volume450Count = donations.Count(d => d.VolumeMl > 350);

            // 8. BIỂU ĐỒ 5: Giới tính & Đối tượng
            vm.MaleCount = donations.Count(d => d.Register.Donor?.Gender == "Nam");
            vm.FemaleCount = donations.Count(d => d.Register.Donor?.Gender == "Nữ");
            vm.OtherGenderCount = donations.Count(d => d.Register.Donor?.Gender != "Nam" && d.Register.Donor?.Gender != "Nữ");

            vm.StudentCount = donations.Count(d => !string.IsNullOrEmpty(d.Register.Donor?.StudentCode));
            vm.NonStudentCount = donations.Count - vm.StudentCount;

            // 9. BIỂU ĐỒ 6: Tồn kho dự trữ
            foreach (var st in stocks.OrderBy(s => s.BloodTypeId))
            {
                vm.StockLabels.Add(st.BloodType?.Name ?? $"Nhóm {st.BloodTypeId}");
                vm.StockCurrentQuantities.Add(st.Quantity);
                vm.StockMinQuantities.Add(st.MinimumQuantity);
            }

            // 10. Bảng tổng hợp chi tiết theo Chiến dịch
            var allCampaigns = vm.Campaigns;
            foreach (var camp in allCampaigns)
            {
                var campDonations = donations.Where(d => d.Register.CampaignId == camp.CampaignId).ToList();
                var campRegs = registrations.Where(r => r.CampaignId == camp.CampaignId).ToList();

                var topDept = campDonations
                    .Where(d => d.Register.Donor?.Class?.Department != null)
                    .GroupBy(d => d.Register.Donor.Class!.Department.Name)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault() ?? "Trường ĐH Vinh";

                int regCount = campRegs.Count;
                int donCount = campDonations.Count;
                double successRate = regCount > 0 ? Math.Round((double)donCount / regCount * 100, 1) : 0;

                vm.CampaignBreakdowns.Add(new CampaignAnalyticsItem
                {
                    CampaignId = camp.CampaignId,
                    CampaignName = camp.Name,
                    StartDate = camp.StartDate,
                    RegisteredCount = regCount,
                    DonatedCount = donCount,
                    TotalVolumeMl = campDonations.Sum(d => d.VolumeMl),
                    SuccessRate = successRate,
                    TopDepartment = topDept
                });
            }

            return View(vm);
        }
    }
}
