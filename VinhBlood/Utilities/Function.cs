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
    }
}
