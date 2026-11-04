using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbNotify
{
    public int NotifyId { get; set; }

    public int DonorId { get; set; }

    public int? DonationId { get; set; }

    public string Channel { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string Receiver { get; set; } = null!;

    public DateTime? SendDate { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public virtual TbDonation? Donation { get; set; }

    public virtual TbDonor Donor { get; set; } = null!;
}
