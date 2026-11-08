-- ===================================================================================
-- SỬA LỖI: CHECK constraint "CK_tb_Register_Status" TRONG CSDL VINHBLOOD
-- Lỗi xảy ra khi cập nhật Status = 'Declared', 'CheckedIn', 'Eligible', 'Postponed'...
-- ===================================================================================

USE [VinhBlood];
GO

-- 1. Xóa ràng buộc CHECK cũ trên cột Status của bảng tb_Register
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_tb_Register_Status')
BEGIN
    ALTER TABLE [dbo].[tb_Register] DROP CONSTRAINT [CK_tb_Register_Status];
    PRINT N'Đã xóa ràng buộc giới hạn cũ: CK_tb_Register_Status';
END
GO

-- 2. Tạo ràng buộc mới mở rộng đầy đủ tất cả trạng thái của quy trình hiến máu:
-- 'Pending'   : Chờ xác nhận đăng ký
-- 'Confirmed' : Đã duyệt đăng ký
-- 'Approved'  : Đồng ý tham gia
-- 'Declared'  : Đã khai báo y tế trực tuyến
-- 'CheckedIn' : Đã quét mã QR điểm danh tại bàn đón tiếp
-- 'Eligible'  : Đã khám sàng lọc - Đủ điều kiện hiến máu
-- 'Postponed' : Đã khám sàng lọc - Tạm hoãn hiến máu
-- 'Completed' : Hoàn tất hiến máu thành công
-- 'Rejected'  : Bị từ chối tiếp nhận
-- 'Cancelled' : Sinh viên hủy đăng ký
-- 'NoShow'    : Vắng mặt không đến
ALTER TABLE [dbo].[tb_Register] 
ADD CONSTRAINT [CK_tb_Register_Status] 
CHECK ([Status] IN (
    'Pending', 
    'Confirmed', 
    'Approved', 
    'Declared', 
    'CheckedIn', 
    'Eligible', 
    'Postponed', 
    'Completed', 
    'Rejected', 
    'Cancelled', 
    'NoShow'
));
PRINT N'Đã tạo lại ràng buộc CK_tb_Register_Status hỗ trợ đầy đủ các trạng thái!';
GO

-- 3. Đồng thời mở rộng cho tb_Campaign nếu có ràng buộc tương tự
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_tb_Campaign_Status')
BEGIN
    ALTER TABLE [dbo].[tb_Campaign] DROP CONSTRAINT [CK_tb_Campaign_Status];
    ALTER TABLE [dbo].[tb_Campaign] ADD CONSTRAINT [CK_tb_Campaign_Status] 
    CHECK ([Status] IN ('Draft', 'Open', 'Published', 'RegistrationClosed', 'InProgress', 'Completed', 'Cancelled', 'Closed'));
    PRINT N'Đã chuẩn hóa ràng buộc CK_tb_Campaign_Status!';
END
GO

PRINT N'===================================================================================';
PRINT N'SỬA LỖI RÀNG BUỘC CSDL THÀNH CÔNG! BẠN CÓ THỂ LÀM KHAI BÁO Y TẾ BÌNH THƯỜNG!';
PRINT N'===================================================================================';
GO

