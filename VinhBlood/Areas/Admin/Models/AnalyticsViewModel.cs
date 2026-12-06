using System;
using System.Collections.Generic;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Models
{
    public class AnalyticsViewModel
    {
        // Bộ lọc
        public int? SelectedCampaignId { get; set; }
        public string SelectedTimeRange { get; set; } = "all";
        public List<TbCampaign> Campaigns { get; set; } = new();

        // Chỉ số KPI Tổng quan
        public int TotalDonations { get; set; }
        public int TotalVolumeMl { get; set; }
        public double TotalStandardUnits => Math.Round((double)TotalVolumeMl / 250, 1);
        public int TotalRegistrations { get; set; }
        public int EligibleCount { get; set; }
        public int PostponedCount { get; set; }
        public int PendingScreeningCount { get; set; }
        public double ScreeningPassRate => (EligibleCount + PostponedCount) > 0
            ? Math.Round((double)EligibleCount / (EligibleCount + PostponedCount) * 100, 1)
            : 0;

        public int TotalUniqueDonors { get; set; }
        public int FirstTimeDonors { get; set; }
        public int RepeatDonors { get; set; }
        public double RepeatDonorRate => TotalUniqueDonors > 0
            ? Math.Round((double)RepeatDonors / TotalUniqueDonors * 100, 1)
            : 0;

        public int TotalStockBags { get; set; }
        public int LowStockCount { get; set; }

        // 1. Biểu đồ Xu hướng theo Tháng (Trend over Time)
        public List<string> TrendLabels { get; set; } = new();
        public List<int> TrendVolumes { get; set; } = new();
        public List<int> TrendCounts { get; set; } = new();

        // 2. Biểu đồ Phân bổ Nhóm Máu
        public List<string> BloodLabels { get; set; } = new();
        public List<int> BloodCounts { get; set; } = new();
        public List<int> BloodVolumes { get; set; } = new();
        public List<double> BloodPercentages { get; set; } = new();

        // 3. Biểu đồ Xếp hạng Khoa / Viện
        public List<string> DeptLabels { get; set; } = new();
        public List<int> DeptCounts { get; set; } = new();
        public List<int> DeptVolumes { get; set; } = new();

        // 4. Biểu đồ Gói thể tích hiến (250ml, 350ml, 450ml)
        public int Volume250Count { get; set; }
        public int Volume350Count { get; set; }
        public int Volume450Count { get; set; }

        // 5. Biểu đồ Giới tính & Đối tượng
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public int OtherGenderCount { get; set; }
        public int StudentCount { get; set; }
        public int NonStudentCount { get; set; }

        // 6. Biểu đồ Tồn kho dự trữ
        public List<string> StockLabels { get; set; } = new();
        public List<int> StockCurrentQuantities { get; set; } = new();
        public List<int> StockMinQuantities { get; set; } = new();

        // Bảng tổng hợp chi tiết theo chiến dịch
        public List<CampaignAnalyticsItem> CampaignBreakdowns { get; set; } = new();
    }

    public class CampaignAnalyticsItem
    {
        public int CampaignId { get; set; }
        public string CampaignName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int RegisteredCount { get; set; }
        public int DonatedCount { get; set; }
        public int TotalVolumeMl { get; set; }
        public double SuccessRate { get; set; }
        public string TopDepartment { get; set; } = string.Empty;
    }
}
