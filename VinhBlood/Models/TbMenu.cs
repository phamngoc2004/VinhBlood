using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbMenu
{
    public int MenuId { get; set; }

    public string Title { get; set; } = null!;

    public string Url { get; set; } = null!;

    public string? Icon { get; set; }

    public int? ParentId { get; set; }

    public int SortOrder { get; set; }

    public string Target { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual ICollection<TbMenu> InverseParent { get; set; } = new List<TbMenu>();

    public virtual TbMenu? Parent { get; set; }
}
