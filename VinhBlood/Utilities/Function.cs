using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using VinhBlood.Models;

namespace VinhBlood.Utilities
{
    public class Function
    {
        public static string TitleSlugGenerationAlias(string title)
        {
            return SlugGenerator.SlugGenerator.GenerateSlug(title);
        }

        public static string GetFullName(ISession session)
        {
            return session.GetString("FullName") ?? "Quản trị viên";
        }

        public static string GetRoleName(ISession session)
        {
            return session.GetString("RoleName") ?? "Admin";
        }

        public static string GetAvatarLetter(ISession session)
        {
            var name = GetFullName(session);
            return name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "AD";
        }

        public static bool IsAdmin(ISession session)
        {
            var roleId = session.GetInt32("RoleId") ?? 0;
            var rLower = (session.GetString("RoleName") ?? "").ToLower();
            var uLower = (session.GetString("Username") ?? "").ToLower();
            return roleId == 1 || rLower.Contains("admin") || uLower == "admin";
        }

        public static bool IsMedical(ISession session)
        {
            if (IsAdmin(session)) return true;
            var roleId = session.GetInt32("RoleId") ?? 0;
            var rLower = (session.GetString("RoleName") ?? "").ToLower();
            var uLower = (session.GetString("Username") ?? "").ToLower();
            var fLower = (session.GetString("FullName") ?? "").ToLower();
            return roleId == 4 || rLower.Contains("medical") || rLower.Contains("doctor") || 
                   rLower.Contains("y tế") || rLower.Contains("bác sĩ") || rLower.Contains("bac") || 
                   uLower.StartsWith("bs") || fLower.Contains("bs.") || fLower.Contains("bác sĩ");
        }

        public static bool IsOrganizer(ISession session)
        {
            if (IsAdmin(session)) return true;
            var roleId = session.GetInt32("RoleId") ?? 0;
            var rLower = (session.GetString("RoleName") ?? "").ToLower();
            return roleId == 2 || rLower.Contains("organizer") || rLower.Contains("btc") || 
                   rLower.Contains("tổ chức") || rLower.Contains("staff") || rLower.Contains("nhân viên");
        }

        public static string ActiveClass(ViewContext viewContext, string controllerName)
        {
            var ctrl = viewContext.RouteData.Values["controller"]?.ToString();
            return string.Equals(ctrl, controllerName, System.StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }

        public static int GetProgressPercent(int? target, int? received)
        {
            var t = target ?? 0;
            var r = received ?? 0;
            return t > 0 ? (int)Math.Min(100, Math.Round((double)r / t * 100)) : 0;
        }

        public static string GetBlogUrl(TbBlog blog)
        {
            var slug = !string.IsNullOrEmpty(blog.Slug) ? blog.Slug : TitleSlugGenerationAlias(blog.Title ?? "");
            return $"/blog/{slug}-{blog.BlogId}.html";
        }

        public static string GetCampaignUrl(TbCampaign campaign)
        {
            var slug = !string.IsNullOrEmpty(campaign.Name) ? TitleSlugGenerationAlias(campaign.Name) : "chien-dich";
            return $"/campaign/{slug}-{campaign.CampaignId}.html";
        }

        public static string GetCampaignStatusText(string? status)
        {
            if (string.Equals(status, "Open", System.StringComparison.OrdinalIgnoreCase)) return "ĐANG MỞ ĐĂNG KÝ";
            if (string.Equals(status, "Draft", System.StringComparison.OrdinalIgnoreCase)) return "SẮP DIỄN RA";
            return "ĐÃ KẾT THÚC";
        }

        public static string GetCampaignStatusClass(string? status)
        {
            if (string.Equals(status, "Open", System.StringComparison.OrdinalIgnoreCase)) return "status-open";
            if (string.Equals(status, "Draft", System.StringComparison.OrdinalIgnoreCase)) return "status-draft";
            return "status-closed";
        }

        public static string GetRegisterBadgeClass(string? status) => status switch
        {
            "Confirmed" => "status-confirmed",
            "Completed" => "status-completed",
            "Cancelled" => "status-cancelled",
            _ => "status-pending"
        };

        public static string GetRegisterBadgeSubtleClass(string? status) => status switch
        {
            "Confirmed" => "bg-primary-subtle text-primary",
            "Completed" => "bg-success-subtle text-success",
            "Cancelled" => "bg-danger-subtle text-danger",
            _ => "bg-warning-subtle text-warning"
        };

        public static string GetRegisterStatusText(string? status) => status switch
        {
            "Confirmed" => "Đã xác nhận",
            "Completed" => "Đã hoàn thành",
            "Cancelled" => "Đã hủy",
            _ => "Chờ duyệt"
        };

        public static string GetGiftIconClass(string? code, string? name)
        {
            var c = (code ?? "").ToUpper();
            var n = (name ?? "").ToLower();
            if (c.Contains("01") || n.Contains("áo")) return "bi-person-badge";
            if (c.Contains("02") || n.Contains("bình") || n.Contains("ly") || n.Contains("cốc")) return "bi-cup-hot";
            if (c.Contains("03") || n.Contains("ô") || n.Contains("dù")) return "bi-umbrella";
            if (c.Contains("04") || n.Contains("túi") || n.Contains("sức khỏe") || n.Contains("thuốc")) return "bi-bag-heart";
            return "bi-gift";
        }

        public static string GetGiftUnitText(string? code, string? name)
        {
            var c = (code ?? "").ToUpper();
            var n = (name ?? "").ToLower();
            return (c.Contains("04") || n.Contains("suất") || n.Contains("gói") || n.Contains("túi")) ? "suất" : "cái";
        }

        public static string GetStockStatusText(int quantity, int minimumQuantity)
        {
            if (quantity < minimumQuantity) return "Cần gấp";
            return quantity >= 200 ? "Đầy đủ" : "Ổn định";
        }

        public static string GetDonorAvatarLetters(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "SV";
            var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var lastName = parts[^1];
            return lastName.Length >= 2 ? lastName.Substring(0, 2).ToUpper() : lastName.ToUpper();
        }

        public static int GetDonorDonationCount(TbDonor? donor)
        {
            if (donor == null) return 0;
            int fromDonations = donor.TbRegisters?.Count(r => r.TbDonation != null) ?? 0;
            return Math.Max(donor.TotalDonationCount, fromDonations);
        }

        public static string GetDonorAvatarBgClass(int index) => (index % 3) switch
        {
            1 => "bg-primary",
            2 => "bg-success",
            _ => "bg-danger"
        };

        public static string GetDonorBadgeClass(int index) => (index % 3) switch
        {
            1 => "bg-primary-subtle text-primary",
            2 => "bg-success-subtle text-success",
            _ => "bg-danger-subtle text-danger"
        };

        public static string GetDonorQuote(int donationCount, int index)
        {
            if (donationCount >= 3)
            {
                return "\"Quy trình hiến máu tại Đại học Vinh rất an toàn, êm ái và chu đáo. Cảm giác giọt máu của mình giúp được người khác thật sự rất hạnh phúc!\"";
            }
            if (donationCount == 2)
            {
                return "\"Tham gia hiến máu không những được kiểm tra sức khỏe, nhận quà lưu niệm siêu xinh của VinhBlood mà còn được cộng điểm rèn luyện. Mình sẽ tiếp tục rủ các bạn cùng lớp tham gia các đợt tới.\"";
            }
            if (donationCount == 1)
            {
                return "\"Lần đầu đi hiến máu mình cũng hồi hộp, nhưng các bác sĩ tại Trường Đại học Vinh hướng dẫn rất tận tình, quy trình êm ái và không hề đau. Rất tự hào được đóng góp cho cộng đồng!\"";
            }
            return index switch
            {
                0 => "\"Mỗi giọt máu cho đi là một cuộc đời ở lại. Tự hào là sinh viên Đại học Vinh luôn sẵn sàng cống hiến vì cộng đồng và người bệnh!\"",
                1 => "\"Quy trình đăng ký online trên VinhBlood rất nhanh và tiện lợi, giúp mình chủ động khung giờ không ảnh hưởng đến lịch học.\"",
                _ => "\"Là một sinh viên Đại học Vinh, việc hiến máu là trách nhiệm và niềm tự hào của tuổi trẻ. Mình mong phong trào ngày càng lan tỏa rộng hơn nữa!\""
            };
        }

        public static string FormatCampaignOptionText(TbCampaign? c)
        {
            if (c == null) return "";
            var loc = !string.IsNullOrWhiteSpace(c.Location) ? $" - {c.Location}" : "";
            return $"{c.Code}: {c.Name} ({c.StartDate:dd/MM/yyyy}{loc})";
        }

        public static string FormatBloodTypeOptionText(TbBloodType? bt)
        {
            if (bt == null) return "";
            if (string.IsNullOrWhiteSpace(bt.Name)) return bt.Code ?? "";
            if (string.IsNullOrWhiteSpace(bt.Code) || bt.Name.Contains(bt.Code)) return bt.Name;
            return $"{bt.Name} ({bt.Code})";
        }

        public static string GetBloodTypeCode(TbBloodType? bt)
        {
            if (bt == null) return "";
            var code = (bt.Code ?? "").Trim();
            if (!string.IsNullOrEmpty(code) && code.Length <= 4 && !code.Contains(" "))
            {
                return code;
            }

            var name = (bt.Name ?? "").Trim();
            var isNeg = name.Contains("âm", System.StringComparison.OrdinalIgnoreCase) || 
                        name.Contains("-") || 
                        string.Equals(bt.RhType, "-", System.StringComparison.OrdinalIgnoreCase);
            var sign = isNeg ? "-" : "+";

            if (name.StartsWith("AB", System.StringComparison.OrdinalIgnoreCase) || name.Contains("AB", System.StringComparison.OrdinalIgnoreCase)) return $"AB{sign}";
            if (name.StartsWith("A", System.StringComparison.OrdinalIgnoreCase) || name.Contains("A ", System.StringComparison.OrdinalIgnoreCase)) return $"A{sign}";
            if (name.StartsWith("B", System.StringComparison.OrdinalIgnoreCase) || name.Contains("B ", System.StringComparison.OrdinalIgnoreCase)) return $"B{sign}";
            if (name.StartsWith("O", System.StringComparison.OrdinalIgnoreCase) || name.Contains("O ", System.StringComparison.OrdinalIgnoreCase)) return $"O{sign}";

            return !string.IsNullOrEmpty(code) ? code : name;
        }
    }
}
