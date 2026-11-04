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

    public virtual TbCampaign Campaign { get; set; } = null!;

    public virtual TbDonor Donor { get; set; } = null!;

    public virtual TbDonation? TbDonation { get; set; }
}
