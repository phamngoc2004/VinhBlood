using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CheckInController : Controller
    {
        private readonly VinhBloodContext _context;

        public CheckInController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Admin/CheckIn
        public async Task<IActionResult> Index(string? search, int? campaignId, string? status)
        {
            // Danh sách chiến dịch để chọn
            var campaigns = await _context.TbCampaigns
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            ViewBag.Campaigns = campaigns;

            // Nếu không chọn chiến dịch, mặc định chọn chiến dịch Open gần nhất
            int activeCampaignId = campaignId 
                ?? campaigns.FirstOrDefault(c => _context.TbRegisters.Any(r => r.CampaignId == c.CampaignId && (r.Status == "Pending" || r.Status == "Declared" || r.Status == "CheckedIn")))?.CampaignId
                ?? campaigns.FirstOrDefault(c => c.Status == "Open")?.CampaignId 
                ?? campaigns.FirstOrDefault()?.CampaignId 
                ?? 0;
            ViewBag.SelectedCampaignId = activeCampaignId;

            var query = _context.TbRegisters
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .Include(r => r.Donor)
                .ThenInclude(d => d.Class)
                .ThenInclude(c => c.Department)
                .Include(r => r.Campaign)
                .Where(r => r.CampaignId == activeCampaignId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(r => r.Code.Contains(term)
                    || r.Donor.FullName.Contains(term)
                    || (r.Donor.StudentCode != null && r.Donor.StudentCode.Contains(term))
                    || r.Donor.Phone.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.Status == status);
            }

            var list = await query
                .OrderByDescending(r => r.RegisterDate)
                .ToListAsync();

            // Thống kê nhanh trong ngày
            var allInCampaign = await _context.TbRegisters.Where(r => r.CampaignId == activeCampaignId).ToListAsync();
            ViewBag.TotalRegistered = allInCampaign.Count;
            ViewBag.TotalDeclared = allInCampaign.Count(r => r.Status == "Declared");
            ViewBag.TotalCheckedIn = allInCampaign.Count(r => r.Status == "CheckedIn");
            ViewBag.TotalEligible = allInCampaign.Count(r => r.Status == "Eligible");
            ViewBag.TotalCompleted = allInCampaign.Count(r => r.Status == "Completed");

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(list);
        }

        // POST: /Admin/CheckIn/Confirm
        [HttpPost]
        public async Task<IActionResult> Confirm(int registerId)
        {
            var reg = await _context.TbRegisters
                .Include(r => r.Donor)
                .FirstOrDefaultAsync(r => r.RegisterId == registerId);

            if (reg == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy hồ sơ đăng ký!";
                return RedirectToAction(nameof(Index));
            }

            reg.Status = "CheckedIn";
            reg.AppointmentDate = DateTime.Now;
            reg.Note = (reg.Note ?? "") + $" [Điểm danh: {DateTime.Now:HH:mm dd/MM}]";

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã điểm danh đón tiếp thành công: {reg.Donor.FullName} ({reg.Code})! Hồ sơ đã được chuyển sang Bàn Khám Sàng Lọc Y Tế.";
            return RedirectToAction(nameof(Index), new { campaignId = reg.CampaignId });
        }

        // POST: /Admin/CheckIn/QuickScan (AJAX Citizen ID / QR Code Scanner)
        [HttpPost]
        public async Task<IActionResult> QuickScan([FromBody] ScanRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Code))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã định danh hoặc quét mã QR!" });
            }

            string cleanCode = request.Code.Trim();

            // 1. Hỗ trợ quét mã QR trên Căn cước công dân gắn chip (CCCD) dạng: Số CCCD 12 số|...|Họ tên|...
            if (cleanCode.Contains("|"))
            {
                var segments = cleanCode.Split('|');
                if (segments.Length > 0 && !string.IsNullOrWhiteSpace(segments[0]))
                {
                    cleanCode = segments[0].Trim();
                }
            }

            // 2. Nếu mã dạng văn bản nhiều dòng chứa "Mã định danh:", "CCCD:", "Mã SV:", "Mã hồ sơ:"
            if (cleanCode.Contains("Mã định danh:") || cleanCode.Contains("CCCD:") || cleanCode.Contains("Mã hồ sơ:") || cleanCode.Contains("Mã SV:") || cleanCode.Contains("Số điện thoại:"))
            {
                var lines = cleanCode.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (line.Contains("Mã định danh:") || line.Contains("CCCD:") || line.Contains("Mã hồ sơ:") || line.Contains("Mã SV:") || line.Contains("Số điện thoại:"))
                    {
                        var parts = line.Split(':');
                        if (parts.Length >= 2)
                        {
                            var extracted = parts[1].Trim();
                            if (!string.IsNullOrEmpty(extracted))
                            {
                                cleanCode = extracted;
                                break;
                            }
                        }
                    }
                }
            }
            else if (cleanCode.StartsWith("VB-CHECKIN:"))
            {
                var parts = cleanCode.Split(':');
                if (parts.Length >= 2)
                {
                    cleanCode = parts[1].Trim();
                }
            }

            // 3. Tra cứu hồ sơ đăng ký theo mọi loại mã định danh:
            // - CitizenId (Mã định danh cá nhân / CCCD)
            // - Code của Donor (Mã người hiến máu, ví dụ DN...)
            // - StudentCode (Mã sinh viên ĐH Vinh)
            // - Code của Register (Mã hồ sơ, ví dụ HS-...)
            // - Phone (Số điện thoại)
            var reg = await _context.TbRegisters
                .Include(r => r.Donor)
                    .ThenInclude(d => d.BloodType)
                .Include(r => r.Donor)
                    .ThenInclude(d => d.Class)
                        .ThenInclude(c => c.Department)
                .Include(r => r.Campaign)
                .OrderByDescending(r => r.RegisterDate)
                .FirstOrDefaultAsync(r => r.Code == cleanCode 
                    || (r.Donor != null && r.Donor.CitizenId != null && r.Donor.CitizenId == cleanCode)
                    || (r.Donor != null && r.Donor.Code == cleanCode)
                    || (r.Donor != null && r.Donor.StudentCode != null && r.Donor.StudentCode == cleanCode)
                    || (r.Donor != null && r.Donor.Phone == cleanCode));

            if (reg == null)
            {
                return Json(new { success = false, message = $"Không tìm thấy hồ sơ với mã định danh: {cleanCode}" });
            }

            if (reg.Status == "CheckedIn")
            {
                return Json(new
                {
                    success = true,
                    already = true,
                    message = $"Tình nguyện viên {reg.Donor?.FullName} đã được điểm danh từ trước (Đang chờ khám y tế)!",
                    registerId = reg.RegisterId,
                    donorName = reg.Donor?.FullName ?? "N/A",
                    gender = reg.Donor?.Gender ?? "N/A",
                    birthDate = reg.Donor?.DateOfBirth?.ToString("dd/MM/yyyy") ?? "---",
                    studentCode = reg.Donor?.StudentCode ?? "Khách ngoài / Tự do",
                    citizenId = reg.Donor?.CitizenId ?? "Chưa có",
                    phone = reg.Donor?.Phone ?? "---",
                    email = reg.Donor?.Email ?? "---",
                    className = reg.Donor?.Class?.Name ?? "Tự do",
                    departmentName = reg.Donor?.Class?.Department?.Name ?? "Trường Đại học Vinh",
                    bloodType = reg.Donor?.BloodType?.Name ?? "Chưa rõ",
                    donationCount = reg.Donor?.TotalDonationCount ?? 0,
                    code = reg.Code,
                    campaign = reg.Campaign?.Name ?? "N/A",
                    checkInTime = reg.AppointmentDate?.ToString("HH:mm dd/MM/yyyy") ?? DateTime.Now.ToString("HH:mm dd/MM/yyyy"),
                    note = reg.Note ?? ""
                });
            }

            if (reg.Status == "Completed")
            {
                return Json(new
                {
                    success = true,
                    already = true,
                    message = $"Tình nguyện viên {reg.Donor?.FullName} đã hoàn thành hiến máu xong trong chiến dịch này!",
                    registerId = reg.RegisterId,
                    donorName = reg.Donor?.FullName ?? "N/A",
                    gender = reg.Donor?.Gender ?? "N/A",
                    birthDate = reg.Donor?.DateOfBirth?.ToString("dd/MM/yyyy") ?? "---",
                    studentCode = reg.Donor?.StudentCode ?? "Khách ngoài / Tự do",
                    citizenId = reg.Donor?.CitizenId ?? "Chưa có",
                    phone = reg.Donor?.Phone ?? "---",
                    email = reg.Donor?.Email ?? "---",
                    className = reg.Donor?.Class?.Name ?? "Tự do",
                    departmentName = reg.Donor?.Class?.Department?.Name ?? "Trường Đại học Vinh",
                    bloodType = reg.Donor?.BloodType?.Name ?? "Chưa rõ",
                    donationCount = reg.Donor?.TotalDonationCount ?? 0,
                    code = reg.Code,
                    campaign = reg.Campaign?.Name ?? "N/A",
                    checkInTime = reg.AppointmentDate?.ToString("HH:mm dd/MM/yyyy") ?? DateTime.Now.ToString("HH:mm dd/MM/yyyy"),
                    note = reg.Note ?? ""
                });
            }

            reg.Status = "CheckedIn";
            reg.AppointmentDate = DateTime.Now;
            reg.Note = (reg.Note ?? "") + $" [Điểm danh định danh: {DateTime.Now:HH:mm dd/MM}]";
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                already = false,
                message = $"Điểm danh thành công: {reg.Donor?.FullName}!",
                registerId = reg.RegisterId,
                donorName = reg.Donor?.FullName ?? "N/A",
                gender = reg.Donor?.Gender ?? "N/A",
                birthDate = reg.Donor?.DateOfBirth?.ToString("dd/MM/yyyy") ?? "---",
                studentCode = reg.Donor?.StudentCode ?? "Khách ngoài / Tự do",
                citizenId = reg.Donor?.CitizenId ?? "Chưa có",
                phone = reg.Donor?.Phone ?? "---",
                email = reg.Donor?.Email ?? "---",
                className = reg.Donor?.Class?.Name ?? "Tự do",
                departmentName = reg.Donor?.Class?.Department?.Name ?? "Trường Đại học Vinh",
                bloodType = reg.Donor?.BloodType?.Name ?? "Chưa rõ",
                donationCount = reg.Donor?.TotalDonationCount ?? 0,
                code = reg.Code,
                campaign = reg.Campaign?.Name ?? "N/A",
                checkInTime = DateTime.Now.ToString("HH:mm dd/MM/yyyy"),
                note = reg.Note ?? ""
            });
        }
    }

    public class ScanRequest
    {
        public string Code { get; set; } = string.Empty;
    }
}

