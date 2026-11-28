using System.Text;
using System.Text.Json;

namespace VinhBlood.Utilities
{
    public interface IZaloService
    {
        Task<bool> SendZaloMessageAsync(string phone, string title, string content);
        string BuildScreeningEligibleMessage(
            string donorName,
            string campaignName,
            string bloodPressure,
            int heartRate,
            double weight,
            int hemoglobin,
            string hbsAg,
            int volumeMl,
            string? doctorNotes);

        string BuildScreeningPostponedMessage(
            string donorName,
            string campaignName,
            string postponeReason,
            string bloodPressure,
            int heartRate,
            double weight,
            int hemoglobin,
            string? doctorNotes);

        string BuildDonationThankYouMessage(
            string donorName,
            string campaignName,
            int volumeMl,
            string bloodGroup,
            string certificateCode,
            string certUrl);
    }

    public class ZaloService : IZaloService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<ZaloService> _logger;
        private readonly HttpClient _httpClient;

        public ZaloService(IConfiguration config, ILogger<ZaloService> logger, HttpClient httpClient)
        {
            _config = config;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<bool> SendZaloMessageAsync(string phone, string title, string content)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string cleanPhone = phone.Trim().Replace(" ", "").Replace(".", "").Replace("-", "");
            if (cleanPhone.StartsWith("0"))
            {
                cleanPhone = "84" + cleanPhone.Substring(1);
            }

            try
            {
                var accessToken = _config["ZaloSettings:AccessToken"];
                var templateId = _config["ZaloSettings:ZnsTemplateId"];

                // Nếu đã cấu hình Zalo OA Access Token & Template ID thì gọi API Zalo ZNS chính thức
                if (!string.IsNullOrWhiteSpace(accessToken) && !string.IsNullOrWhiteSpace(templateId))
                {
                    var payload = new
                    {
                        phone = cleanPhone,
                        template_id = templateId,
                        template_data = new
                        {
                            title = title,
                            content = content,
                            send_time = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
                        }
                    };

                    using var request = new HttpRequestMessage(HttpMethod.Post, "https://business.openapi.zalo.me/message/template");
                    request.Headers.Add("access_token", accessToken);
                    request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

                    var response = await _httpClient.SendAsync(request);
                    var responseBody = await response.Content.ReadAsStringAsync();

                    _logger.LogInformation("Gửi tin nhắn Zalo ZNS tới {Phone}: Status {StatusCode}, Response: {Body}", cleanPhone, response.StatusCode, responseBody);
                    return response.IsSuccessStatusCode;
                }
                else
                {
                    // Chế độ mô phỏng / Hàng đợi nội bộ hệ thống VinhBlood
                    _logger.LogInformation("[Zalo Queue] Đã ghi nhận thông báo Zalo cho SĐT {Phone}: Tiêu đề '{Title}'", cleanPhone, title);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gọi dịch vụ gửi tin nhắn Zalo tới {Phone}: {Message}", cleanPhone, ex.Message);
                return false;
            }
        }

        public string BuildScreeningEligibleMessage(
            string donorName,
            string campaignName,
            string bloodPressure,
            int heartRate,
            double weight,
            int hemoglobin,
            string hbsAg,
            int volumeMl,
            string? doctorNotes)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Xin chào bạn {donorName},");
            sb.AppendLine($"Bác sĩ Bàn Khám Sàng Lọc Y Tế - CLB Hiến Máu Trường ĐH Vinh thông báo: Bạn ĐỦ ĐIỀU KIỆN HIẾN MÁU tại chiến dịch {campaignName}!");
            sb.AppendLine();
            sb.AppendLine("🩺 CÁC CHỈ SỐ SINH HIỆU LÂM SÀNG VÀ XÉT NGHIỆM CỦA BẠN:");
            sb.AppendLine($"• Huyết áp: {bloodPressure} mmHg (Bình thường: 100/60 - 140/90)");
            sb.AppendLine($"• Nhịp mạch: {heartRate} lần/phút (Bình thường: 60 - 90 lần/phút)");
            sb.AppendLine($"• Cân nặng đo tại chỗ: {weight} kg (Tiêu chuẩn >= 45kg)");
            sb.AppendLine($"• Định lượng Huyết sắc tố (Hb): {hemoglobin} g/L (Đạt chuẩn >= 120 g/L)");
            sb.AppendLine($"• Test nhanh Viêm gan B (HBsAg): {hbsAg}");
            sb.AppendLine($"• Thể tích máu chỉ định lấy: {volumeMl} ml");
            if (!string.IsNullOrWhiteSpace(doctorNotes))
            {
                sb.AppendLine($"• Dặn dò của bác sĩ: {doctorNotes}");
            }
            sb.AppendLine();
            sb.AppendLine("👉 Mời bạn vui lòng di chuyển sang Bàn Lấy Máu để các bác sĩ tiếp nhận và trao quà bồi dưỡng nhé!");
            return sb.ToString().TrimEnd();
        }

        public string BuildScreeningPostponedMessage(
            string donorName,
            string campaignName,
            string postponeReason,
            string bloodPressure,
            int heartRate,
            double weight,
            int hemoglobin,
            string? doctorNotes)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Xin chào bạn {donorName},");
            sb.AppendLine($"Ban Chỉ đạo Vận động Hiến máu Trường ĐH Vinh trân trọng cảm ơn tấm lòng thiện nguyện và sự có mặt của bạn tại chiến dịch {campaignName}.");
            sb.AppendLine();
            sb.AppendLine("⚠️ THÔNG BÁO TẠM HOÃN HIẾN MÁU:");
            sb.AppendLine("Qua quá trình thăm khám sàng lọc thể lực và xét nghiệm tại chỗ, bác sĩ kết luận hiện tại sức khỏe của bạn chưa đạt tiêu chuẩn để hiến máu trong hôm nay:");
            sb.AppendLine($"• Lý do tạm hoãn: {postponeReason}");
            sb.AppendLine($"• Các chỉ số sinh hiệu ghi nhận: Huyết áp {bloodPressure} mmHg | Mạch {heartRate} lần/phút | Cân nặng {weight} kg | Hb {hemoglobin} g/L");
            sb.AppendLine($"• Lời khuyên của bác sĩ: {(string.IsNullOrWhiteSpace(doctorNotes) ? "Bạn hãy ăn uống đầy đủ dưỡng chất, bổ sung thực phẩm giàu sắt, ngủ đủ giấc và giữ gìn sức khỏe để tiếp tục tham gia ở đợt hiến máu tiếp theo nhé!" : doctorNotes)}");
            sb.AppendLine();
            sb.AppendLine("❤️ Sức khỏe của bạn là ưu tiên hàng đầu. Chúc bạn luôn mạnh khỏe và hẹn sớm gặp lại bạn tại ngày hội hiến máu sắp tới của VinhBlood!");
            return sb.ToString().TrimEnd();
        }

        public string BuildDonationThankYouMessage(
            string donorName,
            string campaignName,
            int volumeMl,
            string bloodGroup,
            string certificateCode,
            string certUrl)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Xin chào bạn {donorName},");
            sb.AppendLine($"Ban Chỉ đạo Vận động Hiến máu Trường Đại học Vinh xin gửi lời cảm ơn và tri ân chân thành nhất tới nghĩa cử cao đẹp của bạn!");
            sb.AppendLine();
            sb.AppendLine("🩸 THÔNG TIN LẦN TIẾP NHẬN MÁU THÀNH CÔNG:");
            sb.AppendLine($"• Chiến dịch: {campaignName}");
            sb.AppendLine($"• Thể tích máu hiến: {volumeMl} ml");
            sb.AppendLine($"• Nhóm máu xác định: {bloodGroup}");
            sb.AppendLine($"• Số Giấy chứng nhận điện tử: {certificateCode}");
            sb.AppendLine($"• Tra cứu & tải chứng nhận: {certUrl}");
            sb.AppendLine();
            sb.AppendLine("💡 LỜI KHUYÊN CHĂM SÓC SỨC KHỎE:");
            sb.AppendLine("• Uống nhiều nước (1.5 - 2 lít), giữ miếng băng ép tay từ 4 - 6 giờ.");
            sb.AppendLine("• Tránh mang vác nặng bằng tay lấy máu, không uống rượu bia trong 24 giờ.");
            sb.AppendLine();
            sb.AppendLine("Mỗi giọt máu cho đi - Một cuộc đời ở lại. Chúc bạn luôn nhiều niềm vui và sức khỏe!");
            return sb.ToString().TrimEnd();
        }
    }
}
