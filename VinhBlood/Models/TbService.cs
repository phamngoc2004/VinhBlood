using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbService
{
    public int ServiceId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Icon { get; set; }

    public string? ImageUrl { get; set; }

    public int? Order { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }
}

