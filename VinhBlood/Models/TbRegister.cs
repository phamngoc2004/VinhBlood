using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbRegister
{
    public int RegisterId { get; set; }

    public string Code { get; set; } = null!;

    public int DonorId { get; set; }

    public int CampaignId { get; set; }

    public DateTime RegisterDate { get; set; }

    public DateTime? AppointmentDate { get; set; }

    public string Status { get; set; } = null!;

    public string? Note { get; set; }

    // Module M08: Lịch hẹn & QR Check-in
    public string? AppointmentTime { get; set; }

    public string? CheckInToken { get; set; }

    public DateTime? CheckInTime { get; set; }

    public int? CheckedInBy { get; set; }

    public string? RejectReason { get; set; }

    public string? Service { get; set; }

    // Module M05: Khai báo sức khỏe trực tuyến của sinh viên
    public decimal? Weight { get; set; }

    public decimal? Height { get; set; }

    public bool? HasChronicDisease { get; set; }

    public bool? HasRecentTattoo { get; set; }

    public bool? HasRecentAntibiotics { get; set; }

    public bool? HasRecentAlcohol { get; set; }

    public bool? IsHealthyFeeling { get; set; }

    public bool? IsFemaleSpecific { get; set; }

    // Module M06: Khám lâm sàng & sàng lọc y tế của Bác sĩ
    public decimal? ActualWeight { get; set; }

    public string? BloodPressure { get; set; }

    public int? HeartRate { get; set; }

    public decimal? Hemoglobin { get; set; }

    public string? ScreeningResult { get; set; }

    public string? ScreeningReason { get; set; }

    public int? DeferralDays { get; set; }

    public int? ScreenedBy { get; set; }

    public DateTime? ScreenedDate { get; set; }

    public virtual TbCampaign Campaign { get; set; } = null!;

    public virtual TbDonor Donor { get; set; } = null!;

    public virtual TbDonation? TbDonation { get; set; }
}
