using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbDepartment
{
    public int DepartmentId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<TbClass> TbClasses { get; set; } = new List<TbClass>();
}
