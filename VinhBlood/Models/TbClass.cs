using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbClass
{
    public int ClassId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? CourseYear { get; set; }

    public string? Course { get; set; }

    public string? AcademicYear { get; set; }

    public int DepartmentId { get; set; }

    public bool IsActive { get; set; }

    public virtual TbDepartment Department { get; set; } = null!;

    public virtual ICollection<TbDonor> TbDonors { get; set; } = new List<TbDonor>();
}
