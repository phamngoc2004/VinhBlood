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

        // POST: /Admin/CheckIn/QuickScan (AJAX QR Scanner)
        [HttpPost]
        public async Task<IActionResult> QuickScan([FromBody] ScanRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Code))
            {
                return Json(new { success = false, message = "Mã QR không hợp lệ!" });
            }

            string cleanCode = request.Code.Trim();

            // Nếu mã dạng văn bản nhiều dòng chứa "Mã hồ sơ:" hoặc "Mã định danh:"
            if (cleanCode.Contains("Mã hồ sơ:") || cleanCode.Contains("Mã định danh:") || cleanCode.Contains("Mã SV:") || cleanCode.Contains("Số điện thoại:"))
            {
                var lines = cleanCode.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (line.Contains("Mã hồ sơ:") || line.Contains("Mã định danh:") || line.Contains("Mã SV:") || line.Contains("Số điện thoại:"))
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

            var reg = await _context.TbRegisters
                .Include(r => r.Donor)
                .Include(r => r.Campaign)
                .FirstOrDefaultAsync(r => r.Code == cleanCode 
                    || (r.Donor != null && r.Donor.Code == cleanCode)
                    || (r.Donor != null && r.Donor.Phone == cleanCode) 
                    || (r.Donor != null && r.Donor.StudentCode != null && r.Donor.StudentCode == cleanCode));

            if (reg == null)
            {
                return Json(new { success = false, message = $"Không tìm thấy hồ sơ với mã: {cleanCode}" });
            }

            reg.Status = "CheckedIn";
            reg.AppointmentDate = DateTime.Now;
            reg.Note = (reg.Note ?? "") + $" [QR Scan: {DateTime.Now:HH:mm dd/MM}]";
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = $"Điểm danh thành công: {reg.Donor.FullName} ({reg.Donor.StudentCode ?? reg.Code})",
                donorName = reg.Donor.FullName,
                studentCode = reg.Donor.StudentCode ?? "N/A",
                phone = reg.Donor.Phone,
                code = reg.Code,
                campaign = reg.Campaign.Name
            });
        }
    }

    public class ScanRequest
    {
        public string Code { get; set; } = string.Empty;
    }
}

