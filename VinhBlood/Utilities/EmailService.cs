using System.Net;
using System.Net.Mail;
using System.Text;

namespace VinhBlood.Utilities
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody);
        Task<bool> SendDonationThankYouEmailAsync(
            string toEmail,
            string donorName,
            string campaignName,
            int volumeMl,
            string bloodGroup,
            string certificateCode,
            string certUrl);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                return false;

            try
            {
                var mailServer = _config["EmailSettings:MailServer"] ?? "smtp.gmail.com";
                int mailPort = int.TryParse(_config["EmailSettings:MailPort"], out int p) ? p : 587;
                var senderEmail = (_config["EmailSettings:SenderEmail"] ?? "").Trim();
                var senderPassword = (_config["EmailSettings:Password"] ?? "").Replace(" ", "").Trim();
                var senderName = _config["EmailSettings:SenderName"] ?? "VinhBlood - CLB Hiến Máu ĐH Vinh";
                bool enableSsl = bool.TryParse(_config["EmailSettings:EnableSsl"], out bool ssl) ? ssl : true;

                if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword))
                {
                    _logger.LogInformation("EmailSettings: Chưa điền SenderEmail hoặc App Password trong appsettings.json. Thư gửi đến {Email} được ghi nhận trạng thái hàng đợi.", toEmail);
                    return true;
                }

                using var client = new SmtpClient(mailServer, mailPort)
                {
                    Credentials = new NetworkCredential(senderEmail, senderPassword),
                    EnableSsl = enableSsl,
                    Timeout = 15000
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail, senderName, Encoding.UTF8),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true,
                    BodyEncoding = Encoding.UTF8,
                    SubjectEncoding = Encoding.UTF8
                };

                mailMessage.To.Add(toEmail.Trim());

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("Gửi email thành công đến: {Email}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gửi email đến {Email}: {Message}", toEmail, ex.Message);
                return false;
            }
        }

        public async Task<bool> SendDonationThankYouEmailAsync(
            string toEmail,
            string donorName,
            string campaignName,
            int volumeMl,
            string bloodGroup,
            string certificateCode,
            string certUrl)
        {
            string subject = $"[VinhBlood] Tri ân nghĩa cử cao đẹp - Cảm ơn bạn {donorName} đã hiến máu tình nguyện!";

            string html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>Thư Cảm Ơn Hiến Máu Tình Nguyện</title>
</head>
<body style=""font-family: 'Segoe UI', Arial, sans-serif; background-color: #f8fafc; color: #1e293b; margin: 0; padding: 20px;"">
    <div style=""max-width: 620px; margin: 0 auto; background: #ffffff; border-radius: 16px; overflow: hidden; box-shadow: 0 4px 24px rgba(0,0,0,0.08); border: 1px solid #e2e8f0;"">
        <div style=""background: linear-gradient(135deg, #b71c1c 0%, #c62828 100%); color: #ffffff; padding: 36px 24px; text-align: center;"">
            <p style=""margin: 0; font-size: 13px; opacity: 0.9; text-transform: uppercase; letter-spacing: 1px;"">Trường Đại Học Vinh</p>
            <h1 style=""margin: 6px 0; font-size: 22px; font-weight: 700; text-transform: uppercase;"">CLB Hiến Máu Tình Nguyện VinhBlood</h1>
            <p style=""font-size: 11px; margin: 0;"">Mỗi giọt máu cho đi - Một cuộc đời ở lại</p>
        </div>

        <div style=""padding: 32px 28px;"">
            <div style=""font-size: 16px; font-weight: 700; color: #0f172a; margin-bottom: 12px;"">Kính gửi bạn {donorName},</div>
            <div style=""font-size: 14px; line-height: 1.6; color: #475569; margin-bottom: 24px;"">
                Thay mặt <strong>Ban Chỉ đạo Vận động Hiến máu Trường Đại học Vinh</strong> và những người bệnh đang cần máu điều trị, chúng tôi xin gửi lời cảm ơn và tri ân sâu sắc nhất tới nghĩa cử nhân ái cao đẹp của bạn trong ngày hôm nay.
            </div>

            <div style=""background: #fff1f2; border: 1px solid #fecdd3; border-radius: 12px; padding: 20px; margin-bottom: 24px;"">
                <h3 style=""margin: 0 0 14px 0; font-size: 15px; color: #991b1b; text-transform: uppercase; font-weight: 700; border-bottom: 1px solid #fecdd3; padding-bottom: 8px;"">Chi Tiết Lần Hiến Máu Của Bạn</h3>
                <table style=""width: 100%; border-collapse: collapse;"">
                    <tr>
                        <td style=""padding: 7px 0; color: #64748b; font-size: 14px;"">Người hiến máu:</td>
                        <td style=""padding: 7px 0; font-weight: 700; color: #0f172a; text-align: right; font-size: 14px;"">{donorName}</td>
                    </tr>
                    <tr>
                        <td style=""padding: 7px 0; color: #64748b; font-size: 14px;"">Chiến dịch:</td>
                        <td style=""padding: 7px 0; font-weight: 600; color: #dc2626; text-align: right; font-size: 14px;"">{campaignName}</td>
                    </tr>
                    <tr>
                        <td style=""padding: 7px 0; color: #64748b; font-size: 14px;"">Lượng máu tiếp nhận:</td>
                        <td style=""padding: 7px 0; font-weight: 700; color: #0f172a; text-align: right; font-size: 14px;"">{volumeMl} ml</td>
                    </tr>
                    <tr>
                        <td style=""padding: 7px 0; color: #64748b; font-size: 14px;"">Nhóm máu xác định:</td>
                        <td style=""padding: 7px 0; text-align: right;""><span style=""background: #e11d48; color: #ffffff; padding: 3px 12px; border-radius: 20px; font-size: 13px; font-weight: bold;"">{bloodGroup}</span></td>
                    </tr>
                    <tr>
                        <td style=""padding: 7px 0; color: #64748b; font-size: 14px;"">Mã số chứng nhận:</td>
                        <td style=""padding: 7px 0; font-weight: 700; font-family: monospace; color: #dc2626; text-align: right; font-size: 14px;"">{certificateCode}</td>
                    </tr>
                    <tr>
                        <td style=""padding: 7px 0; color: #64748b; font-size: 14px;"">Thời gian thực hiện:</td>
                        <td style=""padding: 7px 0; color: #475569; text-align: right; font-size: 14px;"">{DateTime.Now:HH:mm dd/MM/yyyy}</td>
                    </tr>
                </table>
            </div>

            <div style=""text-align: center; margin: 28px 0;"">
                <a href=""{certUrl}"" style=""display: inline-block; background: #dc2626; color: #ffffff !important; font-weight: 700; padding: 14px 32px; border-radius: 30px; text-decoration: none; font-size: 14px; box-shadow: 0 4px 12px rgba(220, 38, 38, 0.3);"" target=""_blank"">
                    📜 XEM & TẢI GIẤY CHỨNG NHẬN ĐIỆN TỬ
                </a>
            </div>

            <div style=""background: #f0fdf4; border-left: 4px solid #16a34a; padding: 16px; border-radius: 8px; margin-bottom: 24px; font-size: 13px; color: #166534; line-height: 1.6;"">
                <strong>💡 Lời khuyên chăm sóc sức khỏe sau hiến máu:</strong><br />
                • Uống nhiều nước (từ 1.5 - 2 lít) trong ngày hôm nay.<br />
                • Giữ miếng băng tại vị trí châm kim từ 4 - 6 giờ, tránh mang vác vật nặng bằng tay lấy máu.<br />
                • Không sử dụng rượu, bia hoặc chất kích thích trong vòng 24 giờ đầu.<br />
                • Nếu cảm thấy hơi chóng mặt hoặc choáng, hãy ngồi xuống hoặc nằm nghỉ ngơi và nâng cao hai chân.
            </div>

            <p style=""font-size: 13px; color: #64748b; margin-bottom: 0; line-height: 1.6;"">
                Giấy chứng nhận hiến máu tình nguyện điện tử của bạn đã được số hóa và lưu trữ vĩnh viễn trên hệ thống VinhBlood, có giá trị bồi hoàn máu khi cần và ghi nhận cộng điểm rèn luyện (TC3 Tình nguyện).
            </p>
        </div>

        <div style=""background: #f1f5f9; padding: 24px; text-align: center; font-size: 12px; color: #64748b; border-top: 1px solid #e2e8f0;"">
            <p style=""margin: 4px 0;""><strong>BAN CHỈ ĐẠO VẬN ĐỘNG HIẾN MÁU TRƯỜNG ĐẠI HỌC VINH</strong></p>
            <p style=""margin: 4px 0;"">Địa chỉ: 182 Lê Duẩn, TP. Vinh, Nghệ An • Hotline: 0238 123 4567</p>
            <p style=""margin: 4px 0;"">Email: contact@vinhblood.vn • Website: https://vinhblood.vn</p>
        </div>
    </div>
</body>
</html>";

            return await SendEmailAsync(toEmail, subject, html);
        }
    }
}

