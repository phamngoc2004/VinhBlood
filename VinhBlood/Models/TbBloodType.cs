using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbBloodType
{
    public int BloodTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? RhType { get; set; } = "+";

    public string? CanDonateTo { get; set; }

    public string? CanReceiveFrom { get; set; }

    public virtual ICollection<TbDonation> TbDonations { get; set; } = new List<TbDonation>();

    public virtual ICollection<TbDonor> TbDonors { get; set; } = new List<TbDonor>();

    public virtual TbStock? TbStock { get; set; }
}
