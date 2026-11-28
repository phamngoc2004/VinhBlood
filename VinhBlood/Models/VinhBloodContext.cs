using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VinhBlood.Models;

public partial class VinhBloodContext : DbContext
{
    public VinhBloodContext()
    {
    }

    public VinhBloodContext(DbContextOptions<VinhBloodContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbAbout> TbAbouts { get; set; }

    public virtual DbSet<TbAboutFeature> TbAboutFeatures { get; set; }

    public virtual DbSet<TbAccount> TbAccounts { get; set; }

    public virtual DbSet<TbBlog> TbBlogs { get; set; }

    public virtual DbSet<TbBlogCategory> TbBlogCategories { get; set; }

    public virtual DbSet<TbBlogComment> TbBlogComments { get; set; }

    public virtual DbSet<TbBloodType> TbBloodTypes { get; set; }

    public virtual DbSet<TbCampaign> TbCampaigns { get; set; }

    public virtual DbSet<TbChat> TbChats { get; set; }

    public virtual DbSet<TbClass> TbClasses { get; set; }

    public virtual DbSet<TbContact> TbContacts { get; set; }

    public virtual DbSet<TbDepartment> TbDepartments { get; set; }

    public virtual DbSet<TbDonation> TbDonations { get; set; }

    public virtual DbSet<TbDonationGift> TbDonationGifts { get; set; }

    public virtual DbSet<TbDonor> TbDonors { get; set; }

    public virtual DbSet<TbGift> TbGifts { get; set; }

    public virtual DbSet<TbMenu> TbMenus { get; set; }

    public virtual DbSet<TbNotify> TbNotifies { get; set; }

    public virtual DbSet<TbRegister> TbRegisters { get; set; }

    public virtual DbSet<TbRole> TbRoles { get; set; }

    public virtual DbSet<TbService> TbServices { get; set; }

    public virtual DbSet<TbSetting> TbSettings { get; set; }

    public virtual DbSet<TbStock> TbStocks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("data source=PNgoc\\SQLEXPRESS;initial catalog=VinhBlood;integrated security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbAbout>(entity =>
        {
            entity.HasKey(e => e.AboutId);

            entity.ToTable("tb_About");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PartnerDescription).HasMaxLength(1000);
            entity.Property(e => e.PartnerTitle).HasMaxLength(300);
            entity.Property(e => e.Subtitle).HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(300);
        });

        modelBuilder.Entity<TbAboutFeature>(entity =>
        {
            entity.HasKey(e => e.FeatureId);

            entity.ToTable("tb_AboutFeature");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.About).WithMany(p => p.TbAboutFeatures)
                .HasForeignKey(d => d.AboutId)
                .HasConstraintName("FK_tb_AboutFeature_About");
        });

        modelBuilder.Entity<TbAccount>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("tb_Account");

            entity.HasIndex(e => e.Email, "UQ_tb_Account_Email").IsUnique();

            entity.HasIndex(e => e.Username, "UQ_tb_Account_Username").IsUnique();

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Donor).WithMany(p => p.TbAccounts)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_tb_Account_Donor");

            entity.HasOne(d => d.Role).WithMany(p => p.TbAccounts)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Account_Role");
        });

        modelBuilder.Entity<TbBlog>(entity =>
        {
            entity.HasKey(e => e.BlogId);

            entity.ToTable("tb_Blog");

            entity.HasIndex(e => e.CategoryId, "IX_tb_Blog_CategoryId");

            entity.HasIndex(e => new { e.Status, e.PublishedDate }, "IX_tb_Blog_Status");

            entity.HasIndex(e => e.Slug, "UQ_tb_Blog_Slug").IsUnique();

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SeoDescription).HasMaxLength(500);
            entity.Property(e => e.SeoKeywords).HasMaxLength(500);
            entity.Property(e => e.SeoTitle).HasMaxLength(250);
            entity.Property(e => e.Slug)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Draft");
            entity.Property(e => e.Summary).HasMaxLength(1000);
            entity.Property(e => e.Title).HasMaxLength(250);

            entity.HasOne(d => d.Author).WithMany(p => p.TbBlogs)
                .HasForeignKey(d => d.AuthorId)
                .HasConstraintName("FK_tb_Blog_Author");

            entity.HasOne(d => d.Category).WithMany(p => p.TbBlogs)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Blog_Category");
        });

        modelBuilder.Entity<TbBlogCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.ToTable("tb_BlogCategory");

            entity.HasIndex(e => e.Name, "UQ_tb_BlogCategory_Name").IsUnique();

            entity.HasIndex(e => e.Slug, "UQ_tb_BlogCategory_Slug").IsUnique();

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Slug)
                .HasMaxLength(180)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbBlogComment>(entity =>
        {
            entity.HasKey(e => e.CommentId);

            entity.ToTable("tb_BlogComment");

            entity.HasIndex(e => e.BlogId, "IX_tb_BlogComment_BlogId");

            entity.Property(e => e.Content).HasMaxLength(1000);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);

            entity.HasOne(d => d.Account).WithMany(p => p.TbBlogComments)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_tb_BlogComment_Account");

            entity.HasOne(d => d.Blog).WithMany(p => p.TbBlogComments)
                .HasForeignKey(d => d.BlogId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_BlogComment_Blog");
        });

        modelBuilder.Entity<TbBloodType>(entity =>
        {
            entity.HasKey(e => e.BloodTypeId);

            entity.ToTable("tb_BloodType");

            entity.HasIndex(e => e.Code, "UQ_tb_BloodType_Code").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TbCampaign>(entity =>
        {
            entity.HasKey(e => e.CampaignId);

            entity.ToTable("tb_Campaign");

            entity.HasIndex(e => e.Code, "UQ_tb_Campaign_Code").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Location).HasMaxLength(300);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Draft");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TbCampaigns)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_tb_Campaign_Account");

            entity.HasOne(d => d.Service).WithMany()
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK_tb_Campaign_Service");
        });

        modelBuilder.Entity<TbChat>(entity =>
        {
            entity.HasKey(e => e.ChatId);

            entity.ToTable("tb_Chat");

            entity.HasIndex(e => new { e.ConversationCode, e.CreatedDate }, "IX_tb_Chat_Conversation");

            entity.Property(e => e.ChatType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Support");
            entity.Property(e => e.ConversationCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.SenderName).HasMaxLength(150);
            entity.Property(e => e.SenderType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Waiting");

            entity.HasOne(d => d.Donor).WithMany(p => p.TbChats)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_tb_Chat_Donor");
        });

        modelBuilder.Entity<TbClass>(entity =>
        {
            entity.HasKey(e => e.ClassId);

            entity.ToTable("tb_Class");

            entity.HasIndex(e => e.Code, "UQ_tb_Class_Code").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Department).WithMany(p => p.TbClasses)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Class_Department");
        });

        modelBuilder.Entity<TbContact>(entity =>
        {
            entity.HasKey(e => e.ContactId);

            entity.ToTable("tb_Contact");

            entity.HasIndex(e => new { e.Status, e.CreatedDate }, "IX_tb_Contact_Status");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.Message).HasMaxLength(2000);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ReplyContent).HasMaxLength(2000);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("New");
            entity.Property(e => e.Subject).HasMaxLength(250);

            entity.HasOne(d => d.Account).WithMany(p => p.TbContactAccounts)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_tb_Contact_Account");

            entity.HasOne(d => d.RepliedByNavigation).WithMany(p => p.TbContactRepliedByNavigations)
                .HasForeignKey(d => d.RepliedBy)
                .HasConstraintName("FK_tb_Contact_RepliedBy");
        });

        modelBuilder.Entity<TbDepartment>(entity =>
        {
            entity.HasKey(e => e.DepartmentId);

            entity.ToTable("tb_Department");

            entity.HasIndex(e => e.Code, "UQ_tb_Department_Code").IsUnique();

            entity.HasIndex(e => e.Name, "UQ_tb_Department_Name").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<TbDonation>(entity =>
        {
            entity.HasKey(e => e.DonationId);

            entity.ToTable("tb_Donation");

            entity.HasIndex(e => e.DonationDate, "IX_tb_Donation_Date");

            entity.HasIndex(e => e.RegisterId, "UQ_tb_Donation_Register").IsUnique();

            entity.Property(e => e.HealthNote).HasMaxLength(1000);
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Accepted");

            entity.HasOne(d => d.BloodType).WithMany(p => p.TbDonations)
                .HasForeignKey(d => d.BloodTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Donation_BloodType");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TbDonations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_tb_Donation_Account");

            entity.HasOne(d => d.Register).WithOne(p => p.TbDonation)
                .HasForeignKey<TbDonation>(d => d.RegisterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Donation_Register");
        });

        modelBuilder.Entity<TbDonationGift>(entity =>
        {
            entity.HasKey(e => e.DonationGiftId);

            entity.ToTable("tb_DonationGift");

            entity.HasIndex(e => new { e.DonationId, e.GiftId }, "UQ_tb_DonationGift").IsUnique();

            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.ReceivedDate).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Donation).WithMany(p => p.TbDonationGifts)
                .HasForeignKey(d => d.DonationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_DonationGift_Donation");

            entity.HasOne(d => d.Gift).WithMany(p => p.TbDonationGifts)
                .HasForeignKey(d => d.GiftId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_DonationGift_Gift");
        });

        modelBuilder.Entity<TbDonor>(entity =>
        {
            entity.HasKey(e => e.DonorId);

            entity.ToTable("tb_Donor");

            entity.HasIndex(e => e.FullName, "IX_tb_Donor_FullName");

            entity.HasIndex(e => e.Code, "UQ_tb_Donor_Code").IsUnique();

            entity.HasIndex(e => e.CitizenId, "UX_tb_Donor_CitizenId")
                .IsUnique()
                .HasFilter("([CitizenId] IS NOT NULL)");

            entity.HasIndex(e => e.StudentCode, "UX_tb_Donor_StudentCode")
                .IsUnique()
                .HasFilter("([StudentCode] IS NOT NULL)");

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.CitizenId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.DonorType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StudentCode)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.BloodType).WithMany(p => p.TbDonors)
                .HasForeignKey(d => d.BloodTypeId)
                .HasConstraintName("FK_tb_Donor_BloodType");

            entity.HasOne(d => d.Class).WithMany(p => p.TbDonors)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_tb_Donor_Class");
        });

        modelBuilder.Entity<TbGift>(entity =>
        {
            entity.HasKey(e => e.GiftId);

            entity.ToTable("tb_Gift");

            entity.HasIndex(e => e.Code, "UQ_tb_Gift_Code").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<TbMenu>(entity =>
        {
            entity.HasKey(e => e.MenuId);

            entity.ToTable("tb_Menu");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Icon)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Target)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("_self");
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.Url)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_tb_Menu_Parent");
        });

        modelBuilder.Entity<TbNotify>(entity =>
        {
            entity.HasKey(e => e.NotifyId);

            entity.ToTable("tb_Notify");

            entity.HasIndex(e => new { e.Status, e.Channel }, "IX_tb_Notify_Status");

            entity.Property(e => e.Channel)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Content).HasMaxLength(1000);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Receiver)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pending");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Donation).WithMany(p => p.TbNotifies)
                .HasForeignKey(d => d.DonationId)
                .HasConstraintName("FK_tb_Notify_Donation");

            entity.HasOne(d => d.Donor).WithMany(p => p.TbNotifies)
                .HasForeignKey(d => d.DonorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Notify_Donor");
        });

        modelBuilder.Entity<TbRegister>(entity =>
        {
            entity.HasKey(e => e.RegisterId);

            entity.ToTable("tb_Register");

            entity.HasIndex(e => e.CampaignId, "IX_tb_Register_CampaignId");

            entity.HasIndex(e => e.DonorId, "IX_tb_Register_DonorId");

            entity.HasIndex(e => e.Code, "UQ_tb_Register_Code").IsUnique();

            entity.HasIndex(e => new { e.DonorId, e.CampaignId }, "UQ_tb_Register_Donor_Campaign").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.RegisterDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Campaign).WithMany(p => p.TbRegisters)
                .HasForeignKey(d => d.CampaignId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Register_Campaign");

            entity.HasOne(d => d.Donor).WithMany(p => p.TbRegisters)
                .HasForeignKey(d => d.DonorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Register_Donor");
        });

        modelBuilder.Entity<TbRole>(entity =>
        {
            entity.HasKey(e => e.RoleId);

            entity.ToTable("tb_Role");

            entity.HasIndex(e => e.RoleName, "UQ_tb_Role_Name").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<TbService>(entity =>
        {
            entity.HasKey(e => e.ServiceId);

            entity.ToTable("tb_Service");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Order).HasDefaultValue(0);
        });

        modelBuilder.Entity<TbSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId);

            entity.ToTable("tb_Setting");

            entity.HasIndex(e => e.SettingKey, "UQ_tb_Setting_Key").IsUnique();

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.SettingGroup)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("General");
            entity.Property(e => e.SettingKey)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TbStock>(entity =>
        {
            entity.HasKey(e => e.StockId);

            entity.ToTable("tb_Stock");

            entity.HasIndex(e => e.BloodTypeId, "UQ_tb_Stock_BloodType").IsUnique();

            entity.Property(e => e.MinimumQuantity).HasDefaultValue(10);
            entity.Property(e => e.UpdatedDate).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.BloodType).WithOne(p => p.TbStock)
                .HasForeignKey<TbStock>(d => d.BloodTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_Stock_BloodType");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
