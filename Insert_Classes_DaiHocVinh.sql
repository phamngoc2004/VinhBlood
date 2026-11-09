-- ==============================================================================
-- KỊCH BẢN LÀM MỚI TOÀN BỘ DANH SÁCH LỚP SINH HOẠT TRƯỜNG ĐẠI HỌC VINH
-- CƠ SỞ DỮ LIỆU: [VinhBlood].[dbo].[tb_Class]
-- ĐẶC BIỆT: Ngành CNTT dùng mã: 63K1 -> 63K5 và 64K1 -> 64K5
--           Khoa Kinh tế dùng mã: 63KT1..63KT3, 64KT1..64KT4, 65KT1..65KT3 (tránh trùng UQ_tb_Class_Code)
-- ==============================================================================

USE [VinhBlood]
GO

SET NOCOUNT ON;

-- 1. Gỡ tạm liên kết ClassId trong bảng tb_Donor (nếu có) để tránh vướng Foreign Key
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 'tb_Donor')
BEGIN
    UPDATE [dbo].[tb_Donor] SET [ClassId] = NULL WHERE [ClassId] IS NOT NULL;
END

-- 2. Xóa sạch dữ liệu cũ trong tb_Class và Reset Identity ClassId về 0 (để bắt đầu lại từ 1)
DELETE FROM [dbo].[tb_Class];
DBCC CHECKIDENT ('[dbo].[tb_Class]', RESEED, 0);
PRINT N'==> Đã dọn sạch bảng tb_Class và reset ClassId về 1.';

-- 3. Khai báo danh sách đầy đủ các lớp
DECLARE @Classes TABLE (
    [Code] NVARCHAR(50),
    [Name] NVARCHAR(200),
    [CourseYear] INT,
    [Course] NVARCHAR(50),
    [AcademicYear] NVARCHAR(50),
    [DeptCode] NVARCHAR(50)
);

INSERT INTO @Classes ([Code], [Name], [CourseYear], [Course], [AcademicYear], [DeptCode]) VALUES
-- =====================================================================
-- 1. KHOA CÔNG NGHỆ THÔNG TIN (Khoa CNTT - Viện KT&CN)
-- Khóa 63: 5 lớp từ 63K1 đến 63K5
-- Khóa 64: 5 lớp từ 64K1 đến 64K5
-- =====================================================================
(N'63K1', N'Công nghệ thông tin 63K1', 2022, N'K63', N'2022 - 2026', N'CNTT'),
(N'63K2', N'Công nghệ thông tin 63K2', 2022, N'K63', N'2022 - 2026', N'CNTT'),
(N'63K3', N'Công nghệ thông tin 63K3', 2022, N'K63', N'2022 - 2026', N'CNTT'),
(N'63K4', N'Công nghệ thông tin 63K4', 2022, N'K63', N'2022 - 2026', N'CNTT'),
(N'63K5', N'Công nghệ thông tin 63K5', 2022, N'K63', N'2022 - 2026', N'CNTT'),

(N'64K1', N'Công nghệ thông tin 64K1', 2023, N'K64', N'2023 - 2027', N'CNTT'),
(N'64K2', N'Công nghệ thông tin 64K2', 2023, N'K64', N'2023 - 2027', N'CNTT'),
(N'64K3', N'Công nghệ thông tin 64K3', 2023, N'K64', N'2023 - 2027', N'CNTT'),
(N'64K4', N'Công nghệ thông tin 64K4', 2023, N'K64', N'2023 - 2027', N'CNTT'),
(N'64K5', N'Công nghệ thông tin 64K5', 2023, N'K64', N'2023 - 2027', N'CNTT'),

-- =====================================================================
-- 2. KHOA KINH TẾ (Trường Kinh tế - ĐH Vinh)
-- Khóa 63: 63KT1, 63KT2, 63KT3
-- Khóa 64: 64KT1, 64KT2, 64KT3, 64KT4 (Mã KT để không trùng với 64K1..64K4 của CNTT)
-- Khóa 65: 65KT1, 65KT2, 65KT3
-- =====================================================================
(N'63KT1', N'Kinh tế & Quản trị 63KT1', 2022, N'K63', N'2022 - 2026', N'KT'),
(N'63KT2', N'Tài chính - Ngân hàng 63KT2', 2022, N'K63', N'2022 - 2026', N'KT'),
(N'63KT3', N'Kế toán doanh nghiệp 63KT3', 2022, N'K63', N'2022 - 2026', N'KT'),

(N'64KT1', N'Kinh tế đầu tư 64KT1', 2023, N'K64', N'2023 - 2027', N'KT'),
(N'64KT2', N'Quản trị kinh doanh 64KT2', 2023, N'K64', N'2023 - 2027', N'KT'),
(N'64KT3', N'Kế toán doanh nghiệp 64KT3', 2023, N'K64', N'2023 - 2027', N'KT'),
(N'64KT4', N'Thương mại điện tử 64KT4', 2023, N'K64', N'2023 - 2027', N'KT'),

(N'65KT1', N'Logistics & Chuỗi cung ứng 65KT1', 2024, N'K65', N'2024 - 2028', N'KT'),
(N'65KT2', N'Kinh tế số & Đầu tư 65KT2', 2024, N'K65', N'2024 - 2028', N'KT'),
(N'65KT3', N'Quản trị khách sạn & Du lịch 65KT3', 2024, N'K65', N'2024 - 2028', N'KT'),

-- =====================================================================
-- 3. KHOA NGOẠI NGỮ (Khoa Ngoại ngữ - ĐH Vinh)
-- =====================================================================
(N'63N1', N'Ngôn ngữ Anh 63N1', 2022, N'K63', N'2022 - 2026', N'NN'),
(N'64N1', N'Ngoại ngữ 64N1', 2023, N'K64', N'2023 - 2027', N'NN'),
(N'64N2', N'Ngôn ngữ Trung Quốc 64N2', 2023, N'K64', N'2023 - 2027', N'NN'),
(N'64N3', N'Ngôn ngữ Hàn Quốc 64N3', 2023, N'K64', N'2023 - 2027', N'NN'),
(N'65N1', N'Ngôn ngữ Anh thương mại 65N1', 2024, N'K65', N'2024 - 2028', N'NN'),
(N'65N2', N'Ngôn ngữ Nhật Bản 65N2', 2024, N'K65', N'2024 - 2028', N'NN'),

-- =====================================================================
-- 4. KHOA LUẬT (Khoa Luật - ĐH Vinh)
-- =====================================================================
(N'63L1', N'Luật học 63L1', 2022, N'K63', N'2022 - 2026', N'L'),
(N'64L1', N'Luật Kinh tế 64L1', 2023, N'K64', N'2023 - 2027', N'L'),
(N'64L2', N'Luật Hành chính & Tư pháp 64L2', 2023, N'K64', N'2023 - 2027', N'L'),
(N'65L1', N'Luật Kinh tế số 65L1', 2024, N'K65', N'2024 - 2028', N'L'),
(N'65L2', N'Luật Quốc tế 65L2', 2024, N'K65', N'2024 - 2028', N'L'),

-- =====================================================================
-- 5. KHOA SƯ PHẠM (Trường Sư phạm - ĐH Vinh)
-- =====================================================================
(N'63SP1', N'Sư phạm Toán học 63SP1', 2022, N'K63', N'2022 - 2026', N'SP'),
(N'63SP2', N'Sư phạm Ngữ văn 63SP2', 2022, N'K63', N'2022 - 2026', N'SP'),
(N'64SP1', N'Sư phạm Tiếng Anh 64SP1', 2023, N'K64', N'2023 - 2027', N'SP'),
(N'64SP2', N'Giáo dục Tiểu học 64SP2', 2023, N'K64', N'2023 - 2027', N'SP'),
(N'64SP3', N'Giáo dục Mầm non 64SP3', 2023, N'K64', N'2023 - 2027', N'SP'),
(N'64SP4', N'Sư phạm Lịch sử & Địa lý 64SP4', 2023, N'K64', N'2023 - 2027', N'SP'),
(N'65SP1', N'Sư phạm Khoa học Tự nhiên 65SP1', 2024, N'K65', N'2024 - 2028', N'SP'),
(N'65SP2', N'Giáo dục Thể chất 65SP2', 2024, N'K65', N'2024 - 2028', N'SP'),
(N'65SP3', N'Giáo dục Quốc phòng - An ninh 65SP3', 2024, N'K65', N'2024 - 2028', N'SP'),

-- =====================================================================
-- 6. KHỐI KỸ THUẬT & CÔNG NGHỆ (Xây dựng, Cơ điện tử, Tự động hóa, Ô tô, Điện)
-- =====================================================================
(N'63XD1', N'Kỹ thuật Xây dựng công trình 63XD1', 2022, N'K63', N'2022 - 2026', N'XD'),
(N'64CDT1', N'Kỹ thuật Cơ điện tử 64CDT1', 2023, N'K64', N'2023 - 2027', N'CDT'),
(N'64TDH1', N'Kỹ thuật Điều khiển & Tự động hóa 64TDH1', 2023, N'K64', N'2023 - 2027', N'DKTDH'),
(N'65OT1', N'Kỹ thuật Ô tô 65OT1', 2024, N'K65', N'2024 - 2028', N'KTOT'),
(N'65D1', N'Kỹ thuật Điện - Điện tử 65D1', 2024, N'K65', N'2024 - 2028', N'KTDIEN'),

-- =====================================================================
-- 7. KHỐI BÁO CHÍ, DU LỊCH & XÃ HỘI NHÂN VĂN
-- =====================================================================
(N'63BC1', N'Báo chí & Truyền thông đa phương tiện 63BC1', 2022, N'K63', N'2022 - 2026', N'BC'),
(N'64DL1', N'Du lịch & Quản trị lữ hành 64DL1', 2023, N'K64', N'2023 - 2027', N'DL'),
(N'64QL1', N'Quản lý Nhà nước & Xã hội 64QL1', 2023, N'K64', N'2023 - 2027', N'QLNN'),
(N'65CT1', N'Công tác Xã hội 65CT1', 2024, N'K65', N'2024 - 2028', N'XHH'),

-- =====================================================================
-- 8. KHỐI NÔNG NGHIỆP, THÚ Y, SINH HỌC & MÔI TRƯỜNG
-- =====================================================================
(N'63TY1', N'Bác sĩ Thú y 63TY1', 2022, N'K63', N'2022 - 2027', N'TY'),
(N'64SH1', N'Công nghệ Sinh học 64SH1', 2023, N'K64', N'2023 - 2027', N'CNSH'),
(N'64TP1', N'Công nghệ Thực phẩm 64TP1', 2023, N'K64', N'2023 - 2027', N'CNTP'),
(N'65DD1', N'Quản lý Đất đai & Bất động sản 65DD1', 2024, N'K65', N'2024 - 2028', N'QLDD'),
(N'65MT1', N'Khoa học Môi trường 65MT1', 2024, N'K65', N'2024 - 2028', N'QLTNMT'),

-- =====================================================================
-- 9. KHỐI Y DƯỢC & ĐIỀU DƯỠNG
-- =====================================================================
(N'64DUOC1', N'Dược học 64DUOC1', 2023, N'K64', N'2023 - 2028', N'DUOC'),
(N'65DD1_Y', N'Điều dưỡng đa khoa 65DD1', 2024, N'K65', N'2024 - 2028', N'DD');

-- 4. INSERT toàn bộ danh sách lớp vào [tb_Class]
INSERT INTO [dbo].[tb_Class] ([Code], [Name], [CourseYear], [Course], [AcademicYear], [DepartmentId], [IsActive])
SELECT 
    c.[Code],
    c.[Name],
    c.[CourseYear],
    c.[Course],
    c.[AcademicYear],
    ISNULL(
        (SELECT TOP 1 [DepartmentId] FROM [dbo].[tb_Department] d WHERE d.[Code] = c.[DeptCode]),
        ISNULL((SELECT TOP 1 [DepartmentId] FROM [dbo].[tb_Department] WHERE [Code] = 'CNTT'), 1)
    ) AS [DepartmentId],
    1 AS [IsActive]
FROM @Classes c;

PRINT N'==> Đã tạo mới toàn bộ các lớp sinh hoạt của Trường Đại học Vinh!';

-- 5. Xem lại danh sách toàn bộ các lớp sau khi thêm mới
SELECT 
    c.[ClassId],
    c.[Code],
    c.[Name],
    c.[Course],
    c.[CourseYear],
    c.[AcademicYear],
    d.[Name] AS [DepartmentName],
    c.[IsActive]
FROM [dbo].[tb_Class] c
LEFT JOIN [dbo].[tb_Department] d ON c.[DepartmentId] = d.[DepartmentId]
ORDER BY c.[CourseYear] DESC, c.[ClassId] ASC;
GO
