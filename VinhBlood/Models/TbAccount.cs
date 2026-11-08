using System;
using System.Collections.Generic;

namespace VinhBlood.Models;

public partial class TbAccount
{
    public int AccountId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int? DonorId { get; set; }

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? LastLogin { get; set; }

    public string? AvatarUrl { get; set; }

    public virtual TbDonor? Donor { get; set; }

    public virtual TbRole Role { get; set; } = null!;

    public virtual ICollection<TbBlogComment> TbBlogComments { get; set; } = new List<TbBlogComment>();

    public virtual ICollection<TbBlog> TbBlogs { get; set; } = new List<TbBlog>();

    public virtual ICollection<TbCampaign> TbCampaigns { get; set; } = new List<TbCampaign>();

    public virtual ICollection<TbContact> TbContactAccounts { get; set; } = new List<TbContact>();

    public virtual ICollection<TbContact> TbContactRepliedByNavigations { get; set; } = new List<TbContact>();

    public virtual ICollection<TbDonation> TbDonations { get; set; } = new List<TbDonation>();
}
