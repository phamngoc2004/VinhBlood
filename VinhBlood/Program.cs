using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// Đăng ký dịch vụ gửi email
builder.Services.AddScoped<IEmailService, EmailService>();

// Cấu hình Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(120);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Đăng ký kết nối Entity Framework Core với SQL Server
builder.Services.AddDbContext<VinhBloodContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Tự động kiểm tra và đồng bộ cấu trúc CSDL (Bảng Service, Ràng buộc Status, Phân quyền)
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<VinhBloodContext>();
    
    // 1. Xóa hoặc mở rộng ràng buộc CK_tb_Register_Status để cho phép các trạng thái quy trình y tế
    db.Database.ExecuteSqlRaw(@"
        IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_tb_Register_Status')
        BEGIN
            ALTER TABLE [dbo].[tb_Register] DROP CONSTRAINT [CK_tb_Register_Status];
        END
    ");

    // 2. Tạo bảng tb_Service nếu chưa có
    db.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'tb_Service')
        BEGIN
            CREATE TABLE [dbo].[tb_Service] (
                [ServiceId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                [Name] NVARCHAR(200) NOT NULL,
                [Description] NVARCHAR(1000) NULL,
                [Icon] NVARCHAR(100) NULL,
                [ImageUrl] NVARCHAR(500) NULL,
                [Order] INT NULL DEFAULT 0,
                [IsActive] BIT NOT NULL DEFAULT 1,
                [CreatedDate] DATETIME NOT NULL DEFAULT SYSDATETIME()
            );

            INSERT INTO [dbo].[tb_Service] ([Name], [Description], [Icon], [Order], [IsActive])
            VALUES 
            (N'Khám Sàng Lọc Sức Khỏe', N'Đo huyết áp, nhịp tim và kiểm tra tổng quát miễn phí trước khi hiến máu.', N'bi-heart-pulse-fill', 1, 1),
            (N'Xét Nghiệm Máu Nhanh', N'Kiểm tra nhóm máu (ABO, Rh) và xét nghiệm nhanh huyết sắc tố, kháng nguyên virus.', N'bi-droplet-half', 2, 1),
            (N'Tiếp Nhận Máu Toàn Phần & Gạn Tách', N'Lấy máu an toàn 100% bằng túi kim vô trùng sử dụng duy nhất một lần.', N'bi-shield-check', 3, 1),
            (N'Cấp Giấy Chứng Nhận & Cộng Điểm Rèn Luyện', N'Số hóa chứng nhận hiến máu có mã QR tra cứu và tự động gửi danh sách cộng ĐRL Tiêu chí 3.', N'bi-award-fill', 4, 1),
            (N'Chế Độ Bồi Dưỡng & Quà Lưu Niệm', N'Cung cấp suất ăn nhẹ dinh dưỡng, gói thuốc bổ máu và quà lưu niệm độc quyền VinhBlood.', N'bi-gift-fill', 5, 1);
        END
    ");

    // 3. Thêm cột Service vào tb_Register và tb_Campaign nếu chưa có
    db.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'Service')
        BEGIN
            ALTER TABLE [dbo].[tb_Register] ADD [Service] NVARCHAR(100) NULL;
        END

        IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Campaign') AND name = 'Service')
        BEGIN
            ALTER TABLE [dbo].[tb_Campaign] ADD [Service] NVARCHAR(100) NULL;
        END
    ");

    // 4. Đồng bộ quyền cho tài khoản Bác sĩ / Y tế
    db.Database.ExecuteSqlRaw(@"
        IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'tb_Role') AND EXISTS (SELECT 1 FROM sys.tables WHERE name = 'tb_Account')
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM [dbo].[tb_Role] WHERE [RoleName] = 'Medical')
            BEGIN
                INSERT INTO [dbo].[tb_Role] ([RoleName], [Description]) VALUES ('Medical', N'Bác sĩ / Cán bộ y tế khám sàng lọc');
            END

            DECLARE @medRoleId INT = (SELECT TOP 1 [RoleId] FROM [dbo].[tb_Role] WHERE [RoleName] = 'Medical');
            IF @medRoleId IS NOT NULL
            BEGIN
                UPDATE [dbo].[tb_Account]
                SET [RoleId] = @medRoleId
                WHERE [Username] LIKE 'bs_%' 
                   OR [Username] LIKE 'doctor%' 
                   OR [FullName] LIKE N'%BS.%' 
                   OR [FullName] LIKE N'%Bác sĩ%';
            END
        END

        -- 5. Cập nhật đường dẫn Menu Giới thiệu sang /About độc lập
        IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'tb_Menu')
        BEGIN
            UPDATE [dbo].[tb_Menu] SET [Url] = '/About' WHERE [Url] = '/Home/About';
        END
    ");
}
catch (Exception ex)
{
    Console.WriteLine($"DB AutoSync notice: {ex.Message}");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
