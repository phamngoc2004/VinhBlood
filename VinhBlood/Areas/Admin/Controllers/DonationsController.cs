using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DonationsController : Controller
    {
        private readonly VinhBloodContext _context;
        private readonly IEmailService _emailService;
        private readonly IZaloService _zaloService;

        public DonationsController(VinhBloodContext context, IEmailService emailService, IZaloService zaloService)
        {
            _context = context;
            _emailService = emailService;
            _zaloService = zaloService;
        }

        // GET: /Admin/Donations
        public async Task<IActionResult> Index(int? campaignId, string? tab, string? search)
        {
            var campaigns = await _context.TbCampaigns
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            ViewBag.Campaigns = campaigns;

            int activeCampaignId = campaignId 
                ?? campaigns.FirstOrDefault(c => _context.TbRegisters.Any(r => r.CampaignId == c.CampaignId && r.Status == "Eligible"))?.CampaignId
                ?? campaigns.FirstOrDefault(c => c.Status == "Open")?.CampaignId 
                ?? campaigns.FirstOrDefault()?.CampaignId 
                ?? 0;
            ViewBag.SelectedCampaignId = activeCampaignId;
            ViewBag.CurrentTab = tab ?? "waiting";

            // Danh sách chờ lấy máu (Status == "Eligible" và chưa từng được lấy máu)
            var waitingQuery = _context.TbRegisters
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .Include(r => r.Donor)
                .ThenInclude(d => d.Class)
                .ThenInclude(c => c.Department)
                .Include(r => r.Campaign)
                .Where(r => r.CampaignId == activeCampaignId && r.Status == "Eligible" && !_context.TbDonations.Any(d => d.RegisterId == r.RegisterId))
                .AsQueryable();

            // Danh sách đã hoàn thành hiến máu
            var completedQuery = _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.TbDonationGifts)
                .ThenInclude(g => g.Gift)
                .Include(d => d.Register)
                .ThenInclude(r => r.Donor)
                .ThenInclude(dn => dn.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .Where(d => d.Register.CampaignId == activeCampaignId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                waitingQuery = waitingQuery.Where(r => r.Code.Contains(term) || r.Donor.FullName.Contains(term) || (r.Donor.StudentCode != null && r.Donor.StudentCode.Contains(term)) || r.Donor.Phone.Contains(term));
                completedQuery = completedQuery.Where(d => d.Register.Code.Contains(term) || d.Register.Donor.FullName.Contains(term) || (d.Register.Donor.StudentCode != null && d.Register.Donor.StudentCode.Contains(term)) || d.Register.Donor.Phone.Contains(term));
            }

            ViewBag.WaitingDonors = await waitingQuery.OrderBy(r => r.AppointmentDate).ToListAsync();
            var completedList = await completedQuery.OrderByDescending(d => d.DonationDate).ToListAsync();

            ViewBag.CompletedDonations = completedList;
            ViewBag.WaitingCount = await _context.TbRegisters.CountAsync(r => r.CampaignId == activeCampaignId && r.Status == "Eligible" && !_context.TbDonations.Any(d => d.RegisterId == r.RegisterId));
            ViewBag.CompletedCount = completedList.Count;
            ViewBag.TotalVolumeMl = completedList.Sum(d => d.VolumeMl);

            ViewBag.Search = search;

            return View();
        }

        // GET: /Admin/Donations/Collect/5
        public async Task<IActionResult> Collect(int registerId)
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

            // Kiểm tra: Nếu hồ sơ này đã có bản ghi hiến máu trong tb_Donation thì chuyển thẳng tới trang chi tiết
            var existingDonation = await _context.TbDonations.FirstOrDefaultAsync(d => d.RegisterId == registerId);
            if (existingDonation != null)
            {
                TempData["SuccessMessage"] = $"Hồ sơ {register.Code} ({register.Donor?.FullName}) đã được ghi nhận lấy máu thành công trước đó!";
                return RedirectToAction(nameof(Details), new { id = existingDonation.DonationId });
            }

            ViewBag.BloodTypes = await _context.TbBloodTypes.ToListAsync();
            ViewBag.Gifts = await _context.TbGifts.Where(g => g.IsActive).ToListAsync();

            return View(register);
        }

        // POST: /Admin/Donations/Collect
        [HttpPost]
        public async Task<IActionResult> Collect(
            int registerId,
            int bloodTypeId,
            int volumeMl,
            int giftId,
            string? healthNote)
        {
            var register = await _context.TbRegisters
                .Include(r => r.Donor)
                .Include(r => r.Campaign)
                .FirstOrDefaultAsync(r => r.RegisterId == registerId);

            if (register == null)
            {
                return NotFound();
            }

            // Kiểm tra tránh trùng lặp bản ghi hiến máu (ràng buộc duy nhất UQ_tb_Donation_Register)
            var existingDonation = await _context.TbDonations.FirstOrDefaultAsync(d => d.RegisterId == registerId);
            if (existingDonation != null)
            {
                // Nếu đã tồn tại bản ghi hiến máu, cập nhật thông tin thay vì thêm mới để tránh lỗi khóa duy nhất
                existingDonation.BloodTypeId = bloodTypeId;
                existingDonation.VolumeMl = volumeMl;
                existingDonation.HealthNote = healthNote;
                register.Status = "Completed";
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Hồ sơ của {register.Donor.FullName} đã được ghi nhận lấy máu từ trước (Cập nhật thành công)!";
                return RedirectToAction(nameof(Details), new { id = existingDonation.DonationId });
            }

            int? currentAccountId = HttpContext.Session.GetInt32("AccountId");

            // 1. Tạo bản ghi hiến máu chính thức (tb_Donation)
            var donation = new TbDonation
            {
                RegisterId = registerId,
                DonationDate = DateTime.Now,
                BloodTypeId = bloodTypeId,
                VolumeMl = volumeMl,
                Result = "Accepted",
                HealthNote = healthNote,
                CreatedBy = currentAccountId
            };

            _context.TbDonations.Add(donation);
            await _context.SaveChangesAsync();

            // 2. Tạo bản ghi quà tặng bồi dưỡng (tb_DonationGift)
            if (giftId > 0)
            {
                var donationGift = new TbDonationGift
                {
                    DonationId = donation.DonationId,
                    GiftId = giftId,
                    Quantity = 1,
                    ReceivedDate = DateTime.Now
                };
                _context.TbDonationGifts.Add(donationGift);
            }

            // 3. Cập nhật nhóm máu cho người hiến (tb_Donor)
            register.Donor.BloodTypeId = bloodTypeId;

            // 4. Cập nhật trạng thái đăng ký thành Completed
            register.Status = "Completed";
            register.Note = (register.Note ?? "") + $" [Lấy máu: {volumeMl}ml | Nhóm: {bloodTypeId} | Lúc {DateTime.Now:HH:mm dd/MM}]";

            // 5. Cập nhật kho máu dự trữ (tb_Stock)
            var stock = await _context.TbStocks.FirstOrDefaultAsync(s => s.BloodTypeId == bloodTypeId);
            if (stock != null)
            {
                stock.Quantity += 1;
                stock.UpdatedDate = DateTime.Now;
            }
            else
            {
                _context.TbStocks.Add(new TbStock
                {
                    BloodTypeId = bloodTypeId,
                    Quantity = 1,
                    MinimumQuantity = 10,
                    UpdatedDate = DateTime.Now
                });
            }

            // 6. Gửi thông báo chúc mừng & phát hành chứng nhận (tb_Notify)
            string certCode = $"VBD-{donation.DonationDate:yyyy}-{donation.DonationId:D5}";
            var bloodType = await _context.TbBloodTypes.FindAsync(bloodTypeId);
            string bloodTypeName = bloodType?.Name ?? "Chưa rõ";
            string certUrl = $"{Request.Scheme}://{Request.Host}/Certificate/Verify?code={certCode}";

            // 6.1. Tạo thông báo qua kênh Zalo (nếu người hiến có SĐT)
            if (!string.IsNullOrWhiteSpace(register.Donor.Phone))
            {
                string zaloThankYouContent = _zaloService.BuildDonationThankYouMessage(
                    register.Donor.FullName,
                    register.Campaign?.Name ?? "Chiến dịch VinhBlood",
                    volumeMl,
                    bloodTypeName,
                    certCode,
                    certUrl
                );

                var notifyZalo = new TbNotify
                {
                    DonorId = register.DonorId,
                    DonationId = donation.DonationId,
                    Channel = "Zalo",
                    Title = "[VinhBlood] Lời tri ân và Cấp giấy chứng nhận hiến máu",
                    Content = zaloThankYouContent,
                    Receiver = register.Donor.Phone.Trim(),
                    SendDate = DateTime.Now,
                    Status = "Sent",
                    CreatedDate = DateTime.Now
                };
                _context.TbNotifies.Add(notifyZalo);

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _zaloService.SendZaloMessageAsync(notifyZalo.Receiver, notifyZalo.Title, notifyZalo.Content);
                    }
                    catch { /* safe */ }
                });
            }

            // 6.2. Tạo thông báo qua Email hoặc SMS
            var notify = new TbNotify
            {
                DonorId = register.DonorId,
                DonationId = donation.DonationId,
                Channel = !string.IsNullOrWhiteSpace(register.Donor.Email) ? "Email" : "SMS",
                Title = "Cảm ơn bạn đã hiến máu tình nguyện tại VinhBlood!",
                Content = $"CLB Hiến máu ĐH Vinh trân trọng cảm ơn bạn {register.Donor.FullName} đã hiến {volumeMl}ml máu tại chiến dịch {register.Campaign.Name}. Giấy chứng nhận điện tử của bạn đã được khởi tạo thành công (Mã: {certCode}).",
                Receiver = register.Donor.Email ?? register.Donor.Phone,
                SendDate = DateTime.Now,
                Status = "Sent",
                CreatedDate = DateTime.Now
            };
            _context.TbNotifies.Add(notify);
            await _context.SaveChangesAsync();

            // 7. Gửi Email thật về hòm thư Gmail của người hiến (nếu có email)
            if (!string.IsNullOrWhiteSpace(register.Donor.Email))
            {
                string toEmail = register.Donor.Email.Trim();
                string donorFullName = register.Donor.FullName;
                string campaignName = register.Campaign.Name;

                // Gửi email ngầm an toàn để không làm nghẽn luồng xử lý
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendDonationThankYouEmailAsync(
                            toEmail,
                            donorFullName,
                            campaignName,
                            volumeMl,
                            bloodTypeName,
                            certCode,
                            certUrl
                        );
                    }
                    catch
                    {
                        // Safe background execution
                    }
                });
            }

            TempData["SuccessMessage"] = $"Ghi nhận thành công lần hiến máu của {register.Donor.FullName}: {volumeMl}ml máu! Giấy chứng nhận ({certCode}) và thông báo Zalo/Email đã được gửi.";

            return RedirectToAction(nameof(Details), new { id = donation.DonationId });
        }

        // GET: /Admin/Donations/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var donation = await _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.CreatedByNavigation)
                .Include(d => d.TbDonationGifts)
                .ThenInclude(dg => dg.Gift)
                .Include(d => d.Register)
                .ThenInclude(r => r.Donor)
                .ThenInclude(dn => dn.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .FirstOrDefaultAsync(d => d.DonationId == id);

            if (donation == null)
            {
                return NotFound("Không tìm thấy thông tin lượt hiến máu!");
            }

            return View(donation);
        }
    }
}

