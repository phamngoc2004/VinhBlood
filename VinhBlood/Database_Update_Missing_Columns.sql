-- ===================================================================================
-- KỊCH BẢN CẬP NHẬT CSDL HỆ THỐNG QUẢN LÝ HIẾN MÁU VINHBLOOD
-- Bổ sung các cột còn thiếu cho 12 module vòng đời hiến máu tình nguyện
-- Database: VinhBlood
-- Lưu ý: Kịch bản dùng cú pháp kiểm tra an toàn (Idempotent), chạy nhiều lần không lỗi
-- ===================================================================================

USE [VinhBlood];
GO

-- ===================================================================================
-- 1. BẢNG tb_Donor (Module M02 - Quản lý sinh viên & người hiến máu)
-- ===================================================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donor') AND name = 'AvatarUrl')
BEGIN
    ALTER TABLE [dbo].[tb_Donor] ADD [AvatarUrl] NVARCHAR(500) NULL;
    PRINT N'Đã thêm cột tb_Donor.AvatarUrl';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donor') AND name = 'Course')
BEGIN
    ALTER TABLE [dbo].[tb_Donor] ADD [Course] NVARCHAR(50) NULL;
    PRINT N'Đã thêm cột tb_Donor.Course (Khóa học, ví dụ K62, K63)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donor') AND name = 'TotalDonationCount')
BEGIN
    ALTER TABLE [dbo].[tb_Donor] ADD [TotalDonationCount] INT NOT NULL DEFAULT(0);
    PRINT N'Đã thêm cột tb_Donor.TotalDonationCount (Tổng số lần hiến máu)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donor') AND name = 'LastDonationDate')
BEGIN
    ALTER TABLE [dbo].[tb_Donor] ADD [LastDonationDate] DATETIME NULL;
    PRINT N'Đã thêm cột tb_Donor.LastDonationDate (Ngày hiến máu gần nhất)';
END
GO

-- ===================================================================================
-- 2. BẢNG tb_Campaign (Module M03 - Quản lý chiến dịch hiến máu tập trung)
-- ===================================================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Campaign') AND name = 'RegistrationStartDate')
BEGIN
    ALTER TABLE [dbo].[tb_Campaign] ADD [RegistrationStartDate] DATETIME NULL;
    PRINT N'Đã thêm cột tb_Campaign.RegistrationStartDate';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Campaign') AND name = 'RegistrationEndDate')
BEGIN
    ALTER TABLE [dbo].[tb_Campaign] ADD [RegistrationEndDate] DATETIME NULL;
    PRINT N'Đã thêm cột tb_Campaign.RegistrationEndDate';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Campaign') AND name = 'MedicalPartner')
BEGIN
    ALTER TABLE [dbo].[tb_Campaign] ADD [MedicalPartner] NVARCHAR(200) NULL;
    PRINT N'Đã thêm cột tb_Campaign.MedicalPartner (Đơn vị y tế phối hợp)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Campaign') AND name = 'TargetBloodUnits')
BEGIN
    ALTER TABLE [dbo].[tb_Campaign] ADD [TargetBloodUnits] INT NULL;
    PRINT N'Đã thêm cột tb_Campaign.TargetBloodUnits (Mục tiêu số đơn vị máu)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Campaign') AND name = 'IsPublished')
BEGIN
    ALTER TABLE [dbo].[tb_Campaign] ADD [IsPublished] BIT NOT NULL DEFAULT(1);
    PRINT N'Đã thêm cột tb_Campaign.IsPublished (Trạng thái công khai)';
END
GO

-- ===================================================================================
-- 3. BẢNG tb_Register (Module M04, M05, M06, M08 - Đăng ký, Lịch hẹn, Khai báo & Sàng lọc)
-- ===================================================================================
-- Nhóm 3.1: Lịch hẹn & QR Check-in (M08)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'AppointmentTime')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [AppointmentTime] NVARCHAR(50) NULL;
    PRINT N'Đã thêm cột tb_Register.AppointmentTime (Khung giờ hẹn)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'CheckInToken')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [CheckInToken] NVARCHAR(100) NULL;
    PRINT N'Đã thêm cột tb_Register.CheckInToken (Token bảo mật của mã QR)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'CheckInTime')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [CheckInTime] DATETIME NULL;
    PRINT N'Đã thêm cột tb_Register.CheckInTime (Thời gian điểm danh thực tế)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'CheckedInBy')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [CheckedInBy] INT NULL;
    PRINT N'Đã thêm cột tb_Register.CheckedInBy';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'RejectReason')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [RejectReason] NVARCHAR(255) NULL;
    PRINT N'Đã thêm cột tb_Register.RejectReason';
END
GO

-- Nhóm 3.2: Khai báo sức khỏe trực tuyến của sinh viên (M05)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'Weight')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [Weight] DECIMAL(5,2) NULL;
    PRINT N'Đã thêm cột tb_Register.Weight (Cân nặng khai báo kg)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'Height')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [Height] DECIMAL(5,2) NULL;
    PRINT N'Đã thêm cột tb_Register.Height (Chiều cao khai báo cm)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'HasChronicDisease')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [HasChronicDisease] BIT NULL DEFAULT(0);
    PRINT N'Đã thêm cột tb_Register.HasChronicDisease';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'HasRecentTattoo')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [HasRecentTattoo] BIT NULL DEFAULT(0);
    PRINT N'Đã thêm cột tb_Register.HasRecentTattoo (Xăm hình 6 tháng)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'HasRecentAntibiotics')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [HasRecentAntibiotics] BIT NULL DEFAULT(0);
    PRINT N'Đã thêm cột tb_Register.HasRecentAntibiotics (Dùng kháng sinh)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'HasRecentAlcohol')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [HasRecentAlcohol] BIT NULL DEFAULT(0);
    PRINT N'Đã thêm cột tb_Register.HasRecentAlcohol (Uống bia rượu 24h)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'IsHealthyFeeling')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [IsHealthyFeeling] BIT NULL DEFAULT(1);
    PRINT N'Đã thêm cột tb_Register.IsHealthyFeeling (Cảm thấy khỏe mạnh)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'IsFemaleSpecific')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [IsFemaleSpecific] BIT NULL DEFAULT(0);
    PRINT N'Đã thêm cột tb_Register.IsFemaleSpecific (Kỳ kinh nguyệt / thai sản)';
END
GO

-- Nhóm 3.3: Khám lâm sàng & sàng lọc y tế do Bác sĩ thực hiện (M06)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'ActualWeight')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [ActualWeight] DECIMAL(5,2) NULL;
    PRINT N'Đã thêm cột tb_Register.ActualWeight (Cân nặng cân thực tế tại bàn khám)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'BloodPressure')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [BloodPressure] NVARCHAR(20) NULL;
    PRINT N'Đã thêm cột tb_Register.BloodPressure (Huyết áp mmHg)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'HeartRate')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [HeartRate] INT NULL;
    PRINT N'Đã thêm cột tb_Register.HeartRate (Nhịp tim bpm)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'Hemoglobin')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [Hemoglobin] DECIMAL(5,2) NULL;
    PRINT N'Đã thêm cột tb_Register.Hemoglobin (Huyết sắc tố g/dL)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'ScreeningResult')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [ScreeningResult] NVARCHAR(30) NULL;
    PRINT N'Đã thêm cột tb_Register.ScreeningResult (Eligible / Deferred / Ineligible)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'ScreeningReason')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [ScreeningReason] NVARCHAR(500) NULL;
    PRINT N'Đã thêm cột tb_Register.ScreeningReason (Lý do y tế nếu tạm hoãn)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'DeferralDays')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [DeferralDays] INT NULL;
    PRINT N'Đã thêm cột tb_Register.DeferralDays (Số ngày tạm hoãn)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'ScreenedBy')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [ScreenedBy] INT NULL;
    PRINT N'Đã thêm cột tb_Register.ScreenedBy (Bác sĩ phụ trách khám)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Register') AND name = 'ScreenedDate')
BEGIN
    ALTER TABLE [dbo].[tb_Register] ADD [ScreenedDate] DATETIME NULL;
    PRINT N'Đã thêm cột tb_Register.ScreenedDate (Thời gian khám sàng lọc)';
END
GO

-- ===================================================================================
-- 4. BẢNG tb_Donation (Module M07 & M09 - Quản lý hiến máu & Giấy chứng nhận)
-- ===================================================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donation') AND name = 'CertificateCode')
BEGIN
    ALTER TABLE [dbo].[tb_Donation] ADD [CertificateCode] NVARCHAR(50) NULL;
    PRINT N'Đã thêm cột tb_Donation.CertificateCode (Mã giấy chứng nhận, vd: VBD-2026-00001)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donation') AND name = 'DonationType')
BEGIN
    ALTER TABLE [dbo].[tb_Donation] ADD [DonationType] NVARCHAR(50) NULL DEFAULT(N'Hiến máu toàn phần');
    PRINT N'Đã thêm cột tb_Donation.DonationType (Toàn phần / Huyết tương / Tiểu cầu)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donation') AND name = 'CertificateIssuedDate')
BEGIN
    ALTER TABLE [dbo].[tb_Donation] ADD [CertificateIssuedDate] DATETIME NULL;
    PRINT N'Đã thêm cột tb_Donation.CertificateIssuedDate (Ngày cấp chứng nhận)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Donation') AND name = 'ConfirmedBy')
BEGIN
    ALTER TABLE [dbo].[tb_Donation] ADD [ConfirmedBy] INT NULL;
    PRINT N'Đã thêm cột tb_Donation.ConfirmedBy (Nhân viên y tế lấy máu xác nhận)';
END
GO

-- ===================================================================================
-- 5. BẢNG tb_Account (Module M01 - Quản lý tài khoản)
-- ===================================================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Account') AND name = 'AvatarUrl')
BEGIN
    ALTER TABLE [dbo].[tb_Account] ADD [AvatarUrl] NVARCHAR(500) NULL;
    PRINT N'Đã thêm cột tb_Account.AvatarUrl';
END
GO

-- ===================================================================================
-- 6. BẢNG tb_Class (Module M02 - Lớp & Khóa học)
-- ===================================================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Class') AND name = 'Course')
BEGIN
    ALTER TABLE [dbo].[tb_Class] ADD [Course] NVARCHAR(50) NULL;
    PRINT N'Đã thêm cột tb_Class.Course (Khóa học)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_Class') AND name = 'AcademicYear')
BEGIN
    ALTER TABLE [dbo].[tb_Class] ADD [AcademicYear] NVARCHAR(50) NULL;
    PRINT N'Đã thêm cột tb_Class.AcademicYear (Niên khóa)';
END
GO

-- ===================================================================================
-- 7. BẢNG tb_BloodType (Đặc tính nhóm máu & Truyền nhận máu)
-- ===================================================================================
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_BloodType') AND name = 'RhType')
BEGIN
    ALTER TABLE [dbo].[tb_BloodType] ADD [RhType] NVARCHAR(10) NULL DEFAULT('+');
    PRINT N'Đã thêm cột tb_BloodType.RhType (Yếu tố Rh + hoặc -)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_BloodType') AND name = 'CanDonateTo')
BEGIN
    ALTER TABLE [dbo].[tb_BloodType] ADD [CanDonateTo] NVARCHAR(100) NULL;
    PRINT N'Đã thêm cột tb_BloodType.CanDonateTo';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('tb_BloodType') AND name = 'CanReceiveFrom')
BEGIN
    ALTER TABLE [dbo].[tb_BloodType] ADD [CanReceiveFrom] NVARCHAR(100) NULL;
    PRINT N'Đã thêm cột tb_BloodType.CanReceiveFrom';
END
GO

-- ===================================================================================
-- 8. KHỞI TẠO 4 NHÓM QUYỀN CHUẨN CỦA HỆ THỐNG (BẢNG tb_Role)
-- ===================================================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[tb_Role] WHERE [RoleName] = 'Admin')
BEGIN
    INSERT INTO [dbo].[tb_Role] ([RoleName], [Description]) 
    VALUES ('Admin', N'Quản trị viên: Toàn quyền quản trị hệ thống, dữ liệu và tài khoản');
    PRINT N'Đã thêm vai trò Admin';
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tb_Role] WHERE [RoleName] = 'Organizer')
BEGIN
    INSERT INTO [dbo].[tb_Role] ([RoleName], [Description]) 
    VALUES ('Organizer', N'Ban tổ chức: Quản lý chiến dịch, tiếp nhận đăng ký, điểm danh QR');
    PRINT N'Đã thêm vai trò Organizer';
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tb_Role] WHERE [RoleName] = 'Medical')
BEGIN
    INSERT INTO [dbo].[tb_Role] ([RoleName], [Description]) 
    VALUES ('Medical', N'Nhân viên y tế: Thực hiện khám sàng lọc và lấy máu');
    PRINT N'Đã thêm vai trò Medical';
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[tb_Role] WHERE [RoleName] = 'Student')
BEGIN
    INSERT INTO [dbo].[tb_Role] ([RoleName], [Description]) 
    VALUES ('Student', N'Sinh viên: Đăng ký hiến máu, khai báo sức khỏe, nhận chứng nhận');
    PRINT N'Đã thêm vai trò Student';
END
GO

PRINT N'===================================================================================';
PRINT N'CẬP NHẬT CÁC CỘT CÒN THIẾU VÀ VAI TRÒ VÀO CSDL VINHBLOOD THÀNH CÔNG 100%!';
PRINT N'===================================================================================';
GO

