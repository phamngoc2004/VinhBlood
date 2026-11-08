using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbAbout
{
    public int AboutId { get; set; }

    public string Subtitle { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public string? PartnerTitle { get; set; }

    public string? PartnerDescription { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<TbAboutFeature> TbAboutFeatures { get; set; } = new List<TbAboutFeature>();
}
