using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbDonor
{
    public int DonorId { get; set; }

    public string Code { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string DonorType { get; set; } = null!;

    public string? StudentCode { get; set; }

    public int? ClassId { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? CitizenId { get; set; }

    public string? Address { get; set; }

    public int? BloodTypeId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? AvatarUrl { get; set; }

    public string? Course { get; set; }

    public int TotalDonationCount { get; set; }

    public DateTime? LastDonationDate { get; set; }

    public virtual TbBloodType? BloodType { get; set; }

    public virtual TbClass? Class { get; set; }

    public virtual ICollection<TbAccount> TbAccounts { get; set; } = new List<TbAccount>();

    public virtual ICollection<TbChat> TbChats { get; set; } = new List<TbChat>();

    public virtual ICollection<TbNotify> TbNotifies { get; set; } = new List<TbNotify>();

    public virtual ICollection<TbRegister> TbRegisters { get; set; } = new List<TbRegister>();
}
