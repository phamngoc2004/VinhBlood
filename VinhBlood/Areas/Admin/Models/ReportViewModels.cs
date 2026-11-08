namespace VinhBlood.Areas.Admin.Models
{
    public class BloodGroupStatViewModel
    {
        public string BloodType { get; set; } = string.Empty;
        public int Count { get; set; }
        public int TotalVolume { get; set; }
    }

    public class DepartmentStatViewModel
    {
        public string Department { get; set; } = string.Empty;
        public int Count { get; set; }
        public int TotalVolume { get; set; }
    }
}

