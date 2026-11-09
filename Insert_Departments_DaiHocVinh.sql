-- ==============================================================================
-- KỊCH BẢN THÊM TOÀN BỘ CÁC TRƯỜNG, KHOA, VIỆN & NGÀNH CỦA TRƯỜNG ĐẠI HỌC VINH
-- CƠ SỞ DỮ LIỆU: [VinhBlood].[dbo].[tb_Department]
-- ==============================================================================

USE [VinhBlood]
GO

SET NOCOUNT ON;

-- 1. Bảng tạm chứa danh mục toàn bộ các Khoa / Viện / Ngành của Trường Đại học Vinh
DECLARE @Departments TABLE (
    [Code] NVARCHAR(50),
    [Name] NVARCHAR(200)
);

INSERT INTO @Departments ([Code], [Name]) VALUES
-- Khối Sư phạm & Giáo dục (Trường Sư phạm - ĐH Vinh)
(N'SPTOAN', N'Khoa Sư phạm Toán học'),
(N'SPVAN', N'Khoa Sư phạm Ngữ văn'),
(N'SPTA', N'Khoa Sư phạm Tiếng Anh'),
(N'SPLI', N'Khoa Sư phạm Vật lý'),
(N'SPHOA', N'Khoa Sư phạm Hóa học'),
(N'SPSINH', N'Khoa Sư phạm Sinh học'),
(N'SPSU', N'Khoa Sư phạm Lịch sử'),
(N'SPDIA', N'Khoa Sư phạm Địa lý'),
(N'SPTHOC', N'Khoa Sư phạm Tin học'),
(N'SPMN', N'Khoa Giáo dục Mầm non'),
(N'SPTH', N'Khoa Giáo dục Tiểu học'),
(N'SPTC', N'Khoa Giáo dục Thể chất'),
(N'GDQP', N'Trung tâm Giáo dục Quốc phòng - An ninh'),
(N'TLY', N'Khoa Tâm lý học Giáo dục'),

-- Khối Kinh tế & Quản trị (Trường Kinh tế - ĐH Vinh)
(N'QTKD', N'Khoa Quản trị Kinh doanh'),
(N'TCNH', N'Khoa Tài chính - Ngân hàng'),
(N'KTOAN', N'Khoa Kế toán'),
(N'KTDN', N'Khoa Kinh tế Đầu tư & Kinh tế số'),
(N'TMDT', N'Khoa Thương mại Điện tử'),
(N'LOG', N'Khoa Logistics & Quản lý Chuỗi cung ứng'),
(N'QTKS', N'Khoa Quản trị Khách sạn & Du lịch'),
(N'MKT', N'Khoa Marketing & Truyền thông số'),

-- Khối Kỹ thuật & Công nghệ (Viện Kỹ thuật & Công nghệ - ĐH Vinh)
(N'KTPM', N'Khoa Kỹ thuật Phần mềm'),
(N'KHMT', N'Khoa Khoa học Máy tính & Dữ liệu'),
(N'TTNT', N'Khoa Trí tuệ Nhân tạo (AI)'),
(N'ATTT', N'Khoa An toàn Thông tin & Mạng máy tính'),
(N'CDT', N'Khoa Kỹ thuật Cơ điện tử'),
(N'DKTDH', N'Khoa Kỹ thuật Điều khiển & Tự động hóa'),
(N'KTDIEN', N'Khoa Kỹ thuật Điện - Điện tử'),
(N'XD', N'Khoa Kỹ thuật Xây dựng'),
(N'KTCT', N'Khoa Kỹ thuật Công trình Giao thông'),
(N'KTOT', N'Khoa Kỹ thuật Ô tô'),
(N'KTCK', N'Khoa Kỹ thuật Cơ khí'),
(N'KTHH', N'Khoa Kỹ thuật Hóa học'),

-- Khối Khoa học Xã hội & Nhân văn (Trường KHXH&NV - ĐH Vinh)
(N'BC', N'Khoa Báo chí & Truyền thông'),
(N'DL', N'Khoa Du lịch & Quản trị Lữ hành'),
(N'QLNN', N'Khoa Quản lý Nhà nước'),
(N'XHH', N'Khoa Xã hội học & Công tác Xã hội'),
(N'CTH', N'Khoa Chính trị học & Triết học'),
(N'NV', N'Khoa Văn học & Ngôn ngữ'),
(N'LS', N'Khoa Lịch sử'),

-- Khối Luật (Khoa Luật - ĐH Vinh)
(N'LKT', N'Khoa Luật Kinh tế'),
(N'LHC', N'Khoa Luật Hành chính - Tư pháp'),
(N'LQT', N'Khoa Luật Quốc tế'),

-- Khối Ngoại ngữ (Khoa Ngoại ngữ - ĐH Vinh)
(N'NNA', N'Khoa Ngôn ngữ Anh'),
(N'NNT', N'Khoa Ngôn ngữ Trung Quốc'),
(N'NNH', N'Khoa Ngôn ngữ Hàn Quốc'),
(N'NNJ', N'Khoa Ngôn ngữ Nhật Bản'),
(N'NNP', N'Khoa Ngôn ngữ Pháp'),

-- Khối Nông nghiệp - Sinh học - Môi trường (Viện Nông nghiệp & TN - Viện CNSH)
(N'TY', N'Khoa Thú y'),
(N'NH', N'Khoa Nông học & Cây trồng'),
(N'CNSH', N'Khoa Công nghệ Sinh học'),
(N'CNTP', N'Khoa Công nghệ Thực phẩm'),
(N'QLDD', N'Khoa Quản lý Đất đai'),
(N'QLTNMT', N'Khoa Khoa học Môi trường & Tài nguyên'),
(N'NTTS', N'Khoa Nuôi trồng Thủy sản'),
(N'LN', N'Khoa Lâm nghiệp & Lâm sinh'),

-- Khối Y Dược & Khoa học Sức khỏe
(N'DUOC', N'Khoa Dược học'),
(N'DD', N'Khoa Điều dưỡng');

-- 2. Chỉ INSERT các khoa/ngành chưa tồn tại (giữ nguyên 5 khoa ban đầu: CNTT, KT, NN, L, SP)
INSERT INTO [dbo].[tb_Department] ([Code], [Name], [IsActive])
SELECT src.[Code], src.[Name], 1
FROM @Departments src
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[tb_Department] target 
    WHERE target.[Code] = src.[Code] OR target.[Name] = src.[Name]
);

PRINT N'==> Đã bổ sung toàn bộ các Trường, Khoa, Viện và Ngành đào tạo của Trường Đại học Vinh!';

-- 3. Truy vấn xem kết quả
SELECT [DepartmentId], [Code], [Name], [IsActive]
FROM [dbo].[tb_Department]
ORDER BY [DepartmentId] ASC;
GO

