using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbAboutFeature
{
    public int FeatureId { get; set; }

    public int AboutId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Icon { get; set; } = null!;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual TbAbout About { get; set; } = null!;
}
