-- ==============================================================
-- KỊCH BẢN TẠO BẢNG & CỘT SERVICE TRONG CSDL VINHBLOOD
-- ==============================================================
USE [VinhBlood];
GO

-- 1. TẠO BẢNG tb_Service (DỊCH VỤ CỦA CLB HIẾN MÁU VINHBLOOD)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tb_Service')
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

    -- Dữ liệu dịch vụ mẫu ban đầu
    INSERT INTO [dbo].[tb_Service] ([Name], [Description], [Icon], [Order], [IsActive])
    VALUES 
    (N'Khám Sàng Lọc Sức Khỏe', N'Đo huyết áp, nhịp tim và kiểm tra tổng quát miễn phí trước khi hiến máu.', N'bi-heart-pulse-fill', 1, 1),
    (N'Xét Nghiệm Máu Nhanh', N'Kiểm tra nhóm máu (ABO, Rh) và xét nghiệm nhanh huyết sắc tố, kháng nguyên virus.', N'bi-droplet-half', 2, 1),
    (N'Tiếp Nhận Máu Toàn Phần & Gạn Tách', N'Lấy máu an toàn 100% bằng túi kim vô trùng sử dụng duy nhất một lần.', N'bi-shield-check', 3, 1),
    (N'Cấp Giấy Chứng Nhận & Cộng Điểm Rèn Luyện', N'Số hóa chứng nhận hiến máu có mã QR tra cứu và tự động gửi danh sách cộng ĐRL Tiêu chí 3.', N'bi-award-fill', 4, 1),
    (N'Chế Độ Bồi Dưỡng & Quà Lưu Niệm', N'Cung cấp suất ăn nhẹ dinh dưỡng, gói thuốc bổ máu và quà lưu niệm độc quyền VinhBlood.', N'bi-gift-fill', 5, 1);
    
    PRINT N'Đã tạo thành công bảng [tb_Service] và nạp dữ liệu dịch vụ mẫu.';
END
ELSE
BEGIN
    PRINT N'Bảng [tb_Service] đã tồn tại.';
END
GO

-- 2. BỔ SUNG CỘT [Service] VÀO BẢNG tb_Register (NẾU CHƯA CÓ)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'Service')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [Service] NVARCHAR(100) NULL;
    PRINT N'Đã thêm cột [Service] vào bảng [tb_Register].';
END
GO

-- 3. BỔ SUNG CỘT [Service] VÀO BẢNG tb_Campaign (NẾU CHƯA CÓ)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('tb_Campaign') AND name = 'Service')
BEGIN
    ALTER TABLE [dbo].[tb_Campaign] ADD [Service] NVARCHAR(100) NULL;
    PRINT N'Đã thêm cột [Service] vào bảng [tb_Campaign].';
END
GO

