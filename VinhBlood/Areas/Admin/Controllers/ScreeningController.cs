using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ScreeningController : Controller
    {
        private readonly VinhBloodContext _context;
        private readonly IZaloService _zaloService;

        public ScreeningController(VinhBloodContext context, IZaloService zaloService)
        {
            _context = context;
            _zaloService = zaloService;
        }

        // GET: /Admin/Screening
        public async Task<IActionResult> Index(int? campaignId, string? status, string? search)
        {
            var campaigns = await _context.TbCampaigns
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            ViewBag.Campaigns = campaigns;

            int activeCampaignId = campaignId 
                ?? campaigns.FirstOrDefault(c => _context.TbRegisters.Any(r => r.CampaignId == c.CampaignId && r.Status == "CheckedIn"))?.CampaignId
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

            // Mặc định hiện những người đã Check-in hoặc đã sàng lọc (Eligible, Postponed)
            if (string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.Status == "CheckedIn" || r.Status == "Eligible" || r.Status == "Postponed");
            }
            else
            {
                query = query.Where(r => r.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(r => r.Code.Contains(term)
                    || r.Donor.FullName.Contains(term)
                    || (r.Donor.StudentCode != null && r.Donor.StudentCode.Contains(term))
                    || r.Donor.Phone.Contains(term));
            }

            var list = await query
                .OrderBy(r => r.Status == "CheckedIn" ? 0 : 1)
                .ThenBy(r => r.AppointmentDate)
                .ToListAsync();

            var allInCamp = await _context.TbRegisters.Where(r => r.CampaignId == activeCampaignId).ToListAsync();
            ViewBag.WaitingCount = allInCamp.Count(r => r.Status == "CheckedIn");
            ViewBag.EligibleCount = allInCamp.Count(r => r.Status == "Eligible");
            ViewBag.PostponedCount = allInCamp.Count(r => r.Status == "Postponed");

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(list);
        }

        // GET: /Admin/Screening/Examine/5 or ?registerId=5
        public async Task<IActionResult> Examine(int? registerId, int? id)
        {
            int regId = registerId ?? id ?? 0;
            if (regId == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var register = await _context.TbRegisters
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .Include(r => r.Donor)
                .ThenInclude(d => d.Class)
                .ThenInclude(c => c.Department)
                .Include(r => r.Campaign)
                .FirstOrDefaultAsync(r => r.RegisterId == regId);

            if (register == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy hồ sơ đăng ký!";
                return RedirectToAction(nameof(Index));
            }

            // Lịch sử hiến máu trước đây của người này
            ViewBag.PastDonations = await _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .Where(d => d.Register.DonorId == register.DonorId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            return View(register);
        }

        // POST: /Admin/Screening/Examine
        [HttpPost]
        public async Task<IActionResult> Examine(
            int? registerId,
            int? id,
            string bloodPressure,
            int heartRate,
            double actualWeight,
            int hemoglobin,
            string hbsAgTest,
            int recommendedVolume,
            string result,
            string? postponeReason,
            string? doctorNotes)
        {
            int regId = registerId ?? id ?? 0;
            var register = await _context.TbRegisters
                .Include(r => r.Donor)
                .Include(r => r.Campaign)
                .FirstOrDefaultAsync(r => r.RegisterId == regId);

            if (register == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy hồ sơ đăng ký!";
                return RedirectToAction(nameof(Index));
            }

            string screeningData = $" [Khám: HA: {bloodPressure}mmHg | Mạch: {heartRate}l/p | Nặng: {actualWeight}kg | Hb: {hemoglobin}g/l | HBsAg: {hbsAgTest} | KL: {result} - {recommendedVolume}ml | {(result == "Postponed" ? "Hoãn: " + postponeReason : "Bác sĩ duyệt: " + doctorNotes)}]";

            register.Note = (register.Note ?? "") + screeningData;
            register.Status = (result == "Eligible") ? "Eligible" : "Postponed";

            await _context.SaveChangesAsync();

            // 1. Tự động khởi tạo thông báo gửi về Zalo của người nhận
            if (!string.IsNullOrWhiteSpace(register.Donor?.Phone))
            {
                string zaloTitle;
                string zaloContent;
                string campaignName = register.Campaign?.Name ?? "Chiến dịch Hiến máu VinhBlood";

                if (result == "Eligible")
                {
                    zaloTitle = "[VinhBlood] Kết quả khám sàng lọc y tế: ĐỦ ĐIỀU KIỆN HIẾN MÁU";
                    zaloContent = _zaloService.BuildScreeningEligibleMessage(
                        register.Donor.FullName,
                        campaignName,
                        bloodPressure,
                        heartRate,
                        actualWeight,
                        hemoglobin,
                        hbsAgTest,
                        recommendedVolume,
                        doctorNotes);
                }
                else
                {
                    zaloTitle = "[VinhBlood] Kết quả khám sàng lọc y tế: TẠM HOÃN HIẾN MÁU";
                    zaloContent = _zaloService.BuildScreeningPostponedMessage(
                        register.Donor.FullName,
                        campaignName,
                        postponeReason ?? "Chỉ số thể lực chưa đạt tiêu chuẩn",
                        bloodPressure,
                        heartRate,
                        actualWeight,
                        hemoglobin,
                        doctorNotes);
                }

                var notify = new TbNotify
                {
                    DonorId = register.DonorId,
                    DonationId = null,
                    Channel = "Zalo",
                    Title = zaloTitle,
                    Content = zaloContent,
                    Receiver = register.Donor.Phone.Trim(),
                    SendDate = DateTime.Now,
                    Status = "Sent",
                    CreatedDate = DateTime.Now
                };

                _context.TbNotifies.Add(notify);
                await _context.SaveChangesAsync();

                // Gửi ngầm qua API Zalo nếu có tài khoản
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _zaloService.SendZaloMessageAsync(notify.Receiver, notify.Title, notify.Content);
                    }
                    catch { /* safe */ }
                });
            }

            TempData["SuccessMessage"] = $"Đã lưu kết quả khám sàng lọc cho {register.Donor.FullName}: {(result == "Eligible" ? "ĐỦ ĐIỀU KIỆN HIẾN MÁU (" + recommendedVolume + "ml)" : "TẠM HOÃN DO: " + postponeReason)}. Thông báo chi tiết đã được gửi đến Zalo ({register.Donor?.Phone})!";

            return RedirectToAction(nameof(Index), new { campaignId = register.CampaignId });
        }
    }
}

