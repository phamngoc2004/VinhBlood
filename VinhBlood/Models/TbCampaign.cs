using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbCampaign
{
    public int CampaignId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Location { get; set; } = null!;

    public int? TargetNumber { get; set; }

    public string Status { get; set; } = null!;

    public int? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ImageUrl { get; set; }

    public int? ReceivedNumber { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public DateTime? RegistrationStartDate { get; set; }

    public DateTime? RegistrationEndDate { get; set; }

    public string? MedicalPartner { get; set; }

    public int? TargetBloodUnits { get; set; }

    public bool IsPublished { get; set; } = true;

    public int? ServiceId { get; set; }

    public virtual TbService? Service { get; set; }

    public virtual TbAccount? CreatedByNavigation { get; set; }

    public virtual ICollection<TbRegister> TbRegisters { get; set; } = new List<TbRegister>();
}
