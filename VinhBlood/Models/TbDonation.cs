using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbDonation
{
    public int DonationId { get; set; }

    public int RegisterId { get; set; }

    public DateTime DonationDate { get; set; }

    public int BloodTypeId { get; set; }

    public int VolumeMl { get; set; }

    public string Result { get; set; } = null!;

    public string? HealthNote { get; set; }

    public int? CreatedBy { get; set; }

    public string? CertificateCode { get; set; }

    public string? DonationType { get; set; } = "Hiến máu toàn phần";

    public DateTime? CertificateIssuedDate { get; set; }

    public int? ConfirmedBy { get; set; }

    public virtual TbBloodType BloodType { get; set; } = null!;

    public virtual TbAccount? CreatedByNavigation { get; set; }

    public virtual TbRegister Register { get; set; } = null!;

    public virtual ICollection<TbDonationGift> TbDonationGifts { get; set; } = new List<TbDonationGift>();

    public virtual ICollection<TbNotify> TbNotifies { get; set; } = new List<TbNotify>();
}
