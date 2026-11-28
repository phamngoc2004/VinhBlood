using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ScreeningController : Controller
    {
        private readonly VinhBloodContext _context;

        public ScreeningController(VinhBloodContext context)
        {
            _context = context;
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

        // GET: /Admin/Screening/Examine/5
        public async Task<IActionResult> Examine(int registerId)
        {
            var register = await _context.TbRegisters
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .Include(r => r.Donor)
                .ThenInclude(d => d.Class)
                .ThenInclude(c => c.Department)
                .Include(r => r.Campaign)
                .FirstOrDefaultAsync(r => r.RegisterId == registerId);

            if (register == null)
            {
                return NotFound("Không tìm thấy hồ sơ đăng ký!");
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
            int registerId,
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
            var register = await _context.TbRegisters
                .Include(r => r.Donor)
                .FirstOrDefaultAsync(r => r.RegisterId == registerId);

            if (register == null)
            {
                return NotFound();
            }

            string screeningData = $" [Khám: HA: {bloodPressure}mmHg | Mạch: {heartRate}l/p | Nặng: {actualWeight}kg | Hb: {hemoglobin}g/l | HBsAg: {hbsAgTest} | KL: {result} - {recommendedVolume}ml | {(result == "Postponed" ? "Hoãn: " + postponeReason : "Bác sĩ duyệt: " + doctorNotes)}]";

            register.Note = (register.Note ?? "") + screeningData;
            register.Status = (result == "Eligible") ? "Eligible" : "Postponed";

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã lưu kết quả khám sàng lọc cho {register.Donor.FullName}: {(result == "Eligible" ? "ĐỦ ĐIỀU KIỆN HIẾN MÁU (" + recommendedVolume + "ml)" : "TẠM HOÃN DO: " + postponeReason)}";

            return RedirectToAction(nameof(Index), new { campaignId = register.CampaignId });
        }
    }
}

