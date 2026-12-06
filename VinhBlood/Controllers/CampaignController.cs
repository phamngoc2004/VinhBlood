using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Controllers
{
    public class CampaignController : Controller
    {
        private readonly VinhBloodContext _context;

        public CampaignController(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var campaigns = await _context.TbCampaigns
                .OrderBy(c => c.StartDate)
                .ToListAsync();

            return View(campaigns);
        }

        // BÀI THỰC HÀNH 7: Route hiển thị chi tiết chiến dịch theo cấu trúc /campaign/{alias}-{id}.html
        [Route("/campaign/{alias}-{id}.html")]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || _context.TbCampaigns == null)
            {
                return NotFound();
            }

            var campaign = await _context.TbCampaigns
                .Include(c => c.CreatedByNavigation)
                .FirstOrDefaultAsync(m => m.CampaignId == id);

            if (campaign == null)
            {
                return NotFound();
            }

            // Danh sách các nhóm máu cho form đăng ký
            ViewBag.BloodTypes = await _context.TbBloodTypes.ToListAsync();

            // Danh sách quà tặng lưu niệm (tb_Gift)
            ViewBag.Gifts = await _context.TbGifts.Where(g => g.IsActive).ToListAsync();

            // Danh sách đăng ký tham gia chiến dịch gần đây
            ViewBag.campaignRegisters = await _context.TbRegisters
                .Include(r => r.Donor)
                .Where(r => r.CampaignId == id)
                .OrderByDescending(r => r.RegisterDate)
                .Take(5)
                .ToListAsync();

            // Các chiến dịch khác liên quan
            ViewBag.campaignRelated = await _context.TbCampaigns
                .Where(c => c.CampaignId != id)
                .OrderBy(c => c.StartDate)
                .Take(3)
                .ToListAsync();

            // Tính toán trước toàn bộ thông số hiển thị để truyền sang View qua ViewBag
            var isOpen = string.Equals(campaign.Status, "Open", StringComparison.OrdinalIgnoreCase);
            var isDraft = string.Equals(campaign.Status, "Draft", StringComparison.OrdinalIgnoreCase);
            var target = campaign.TargetNumber ?? 0;
            var received = campaign.ReceivedNumber ?? 0;
            var percent = target > 0 ? (int)Math.Min(100, Math.Round((double)received / target * 100)) : 0;
            var statusClass = isOpen ? "status-open" : (isDraft ? "status-draft" : "status-closed");
            var statusText = isOpen ? "ĐANG MỞ ĐĂNG KÝ" : (isDraft ? "SẮP DIỄN RA" : "ĐÃ KẾT THÚC");
            var imgSrc = campaign.ImageUrl;

            ViewBag.IsOpen = isOpen;
            ViewBag.IsDraft = isDraft;
            ViewBag.Target = target;
            ViewBag.Received = received;
            ViewBag.Percent = percent;
            ViewBag.StatusClass = statusClass;
            ViewBag.StatusText = statusText;
            ViewBag.ImgSrc = imgSrc;

            return View(campaign);
        }

        // Xử lý gửi phiếu đăng ký hiến máu riêng cho từng chiến dịch
        [HttpPost]
        public async Task<IActionResult> Register(
            int campaignId,
            string fullName,
            string phone,
            string? citizenId,
            string? email,
            string donorType,
            string? studentCode,
            string? department,
            string? className,
            string? dateOfBirth,
            string? gender,
            int? bloodTypeId,
            string? appointmentTime,
            string? giftPreference,
            string? healthNote)
        {
            var campaign = await _context.TbCampaigns.FindAsync(campaignId);
            if (campaign == null)
            {
                return NotFound();
            }

            var slug = Function.TitleSlugGenerationAlias(campaign.Name);

            // Kiểm tra trạng thái chiến dịch
            if (!string.Equals(campaign.Status, "Open", StringComparison.OrdinalIgnoreCase))
            {
                TempData["RegisterError"] = "Chiến dịch hiện tại chưa mở cổng đăng ký hoặc đã kết thúc.";
                return Redirect($"/campaign/{slug}-{campaignId}.html#registerResult");
            }

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
            {
                TempData["RegisterError"] = "Vui lòng điền đầy đủ Họ và tên và Số điện thoại liên hệ.";
                return Redirect($"/campaign/{slug}-{campaignId}.html#registerResult");
            }

            // 1. Tìm hoặc tạo mới thông tin Người hiến máu (tb_Donor)
            var cleanPhone = phone.Trim();
            var donor = await _context.TbDonors.FirstOrDefaultAsync(d => d.Phone == cleanPhone 
                || (!string.IsNullOrEmpty(citizenId) && d.CitizenId == citizenId.Trim()));

            if (donor == null)
            {
                donor = new TbDonor
                {
                    Code = "DN" + DateTime.Now.ToString("yyMMddHHmmss"),
                    FullName = fullName.Trim(),
                    Phone = cleanPhone,
                    CitizenId = string.IsNullOrWhiteSpace(citizenId) ? null : citizenId.Trim(),
                    Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
                    DonorType = string.IsNullOrWhiteSpace(donorType) ? "Student" : donorType.Trim(),
                    StudentCode = string.IsNullOrWhiteSpace(studentCode) ? null : studentCode.Trim(),
                    Gender = string.IsNullOrWhiteSpace(gender) ? "Other" : gender.Trim(),
                    BloodTypeId = bloodTypeId,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };

                if (DateOnly.TryParse(dateOfBirth, out var parsedDob))
                {
                    donor.DateOfBirth = parsedDob;
                }

                _context.TbDonors.Add(donor);
                await _context.SaveChangesAsync();
            }
            else
            {
                // Cập nhật thông tin nếu có bổ sung
                donor.FullName = fullName.Trim();
                if (!string.IsNullOrWhiteSpace(studentCode)) donor.StudentCode = studentCode.Trim();
                if (!string.IsNullOrWhiteSpace(citizenId)) donor.CitizenId = citizenId.Trim();
                if (!string.IsNullOrWhiteSpace(email)) donor.Email = email.Trim();
                if (bloodTypeId.HasValue) donor.BloodTypeId = bloodTypeId.Value;
                await _context.SaveChangesAsync();
            }

            // 2. Kiểm tra xem người này đã đăng ký chiến dịch này chưa
            var existingRegister = await _context.TbRegisters
                .FirstOrDefaultAsync(r => r.DonorId == donor.DonorId && r.CampaignId == campaignId);

            if (existingRegister != null)
            {
                TempData["RegisterError"] = $"Số điện thoại {cleanPhone} ({donor.FullName}) đã đăng ký chiến dịch này với mã hồ sơ: {existingRegister.Code}.";
                return Redirect($"/campaign/{slug}-{campaignId}.html#registerResult");
            }

            // 3. Tạo mới bản ghi đăng ký tham gia (tb_Register)
            var regCode = "REG-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            var noteBuilder = $"Giờ hẹn: {appointmentTime ?? "Tự do"}. Quà tặng: {giftPreference ?? "Tùy chọn"}. Khoa/Lớp: {department} - {className}. Ghi chú: {healthNote}";

            var register = new TbRegister
            {
                Code = regCode,
                DonorId = donor.DonorId,
                CampaignId = campaignId,
                RegisterDate = DateTime.Now,
                Status = "Pending",
                Note = noteBuilder
            };

            _context.TbRegisters.Add(register);

            // Tăng số lượng đã tiếp nhận hồ sơ
            campaign.ReceivedNumber = (campaign.ReceivedNumber ?? 0) + 1;
            campaign.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            // Lưu thông báo thành công vào TempData
            TempData["RegisterSuccess"] = true;
            TempData["RegisterCode"] = regCode;
            TempData["RegisterId"] = register.RegisterId;
            TempData["RegisterName"] = donor.FullName;
            TempData["RegisterTime"] = appointmentTime ?? "08:30 - 09:30";
            var qrText = $"Hồ sơ: {regCode}\nHọ tên: {donor.FullName}\nChiến dịch: {campaign.Name}\nĐịa điểm: {campaign.Location}";
            TempData["RegisterQrUrl"] = $"https://api.qrserver.com/v1/create-qr-code/?size=180x180&data={Uri.EscapeDataString(qrText)}";

            return Redirect($"/campaign/{slug}-{campaignId}.html#registerResult");
        }

        // GET: /Campaign/HealthDeclaration?registerId=1 hoặc ?code=REG-xxx
        public async Task<IActionResult> HealthDeclaration(int? registerId, string? code)
        {
            // BẮT BUỘC: Phải đăng nhập mới được truy cập Phiếu khảo sát sức khỏe
            int? accountId = HttpContext.Session.GetInt32("AccountId");
            if (!accountId.HasValue)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập tài khoản cá nhân / sinh viên để thực hiện Khảo sát sức khỏe!";
                return RedirectToAction("Login", "Account", new { returnUrl = "/Campaign/HealthDeclaration" });
            }

            // Lấy thông tin tài khoản đang đăng nhập
            var account = await _context.TbAccounts
                .Include(a => a.Donor)
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.AccountId == accountId.Value);

            if (account == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account", new { returnUrl = "/Campaign/HealthDeclaration" });
            }

            // Tìm hoặc gắn liên kết hồ sơ TbDonor cho tài khoản này nếu chưa có
            TbDonor? donor = account.Donor;
            if (donor == null && account.DonorId.HasValue)
            {
                donor = await _context.TbDonors.FindAsync(account.DonorId.Value);
            }

            if (donor == null)
            {
                // Thử tìm theo Phone, StudentCode/Username, Email
                string cleanPhone = (account.Phone ?? "").Trim();
                string cleanUser = (account.Username ?? "").Trim();
                string cleanEmail = (account.Email ?? "").Trim();

                donor = await _context.TbDonors.FirstOrDefaultAsync(d =>
                    (!string.IsNullOrEmpty(cleanPhone) && d.Phone == cleanPhone) ||
                    (!string.IsNullOrEmpty(cleanUser) && (d.StudentCode == cleanUser || d.Code == cleanUser)) ||
                    (!string.IsNullOrEmpty(cleanEmail) && d.Email == cleanEmail));

                if (donor != null)
                {
                    account.DonorId = donor.DonorId;
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // Tự động tạo hồ sơ Donor cơ bản cho tài khoản
                    donor = new TbDonor
                    {
                        Code = "DN" + DateTime.Now.ToString("yyMMddHHmmss"),
                        FullName = account.FullName ?? account.Username,
                        Phone = !string.IsNullOrEmpty(cleanPhone) ? cleanPhone : "0900000000",
                        Email = account.Email,
                        StudentCode = account.Username,
                        DonorType = "Student",
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };
                    _context.TbDonors.Add(donor);
                    await _context.SaveChangesAsync();
                    account.DonorId = donor.DonorId;
                    await _context.SaveChangesAsync();
                }
            }

            TbRegister? register = null;

            if (registerId.HasValue)
            {
                register = await _context.TbRegisters
                    .Include(r => r.Donor)
                    .Include(r => r.Campaign)
                    .FirstOrDefaultAsync(r => r.RegisterId == registerId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(code))
            {
                var trimmed = code.Trim();
                register = await _context.TbRegisters
                    .Include(r => r.Donor)
                    .Include(r => r.Campaign)
                    .OrderByDescending(r => r.RegisterDate)
                    .FirstOrDefaultAsync(r => r.Code == trimmed ||
                        (r.Donor != null && (
                            r.Donor.StudentCode == trimmed ||
                            r.Donor.Phone == trimmed ||
                            r.Donor.CitizenId == trimmed ||
                            r.Donor.Code == trimmed ||
                            r.Donor.FullName == trimmed
                        )));
            }
            else
            {
                // Tự động lấy đăng ký hiến máu gần nhất của tài khoản này
                register = await _context.TbRegisters
                    .Include(r => r.Donor)
                    .Include(r => r.Campaign)
                    .Where(r => r.DonorId == donor.DonorId)
                    .OrderByDescending(r => r.RegisterDate)
                    .FirstOrDefaultAsync();
            }

            // Nếu người dùng chưa đăng ký chiến dịch nào
            if (register == null)
            {
                ViewBag.UserAccount = account;
                ViewBag.UserDonor = donor;
                ViewBag.OpenCampaigns = await _context.TbCampaigns
                    .Where(c => c.Status == "Open" || c.Status == "Draft")
                    .OrderByDescending(c => c.StartDate)
                    .ToListAsync();

                return View(null);
            }

            // Tính toán và chuẩn bị trước dữ liệu hiển thị (theo chuẩn các bài thực hành MVC)
            var regDonor = register.Donor ?? donor;
            var campaign = register.Campaign;
            bool isDeclared = register.Status == "Declared" || register.Status == "CheckedIn" || register.Status == "Eligible" || register.Status == "Completed";
            
            string qrData = $"🩸 PHIẾU CHECK-IN HIẾN MÁU - ĐH VINH\n" +
                            $"Mã hồ sơ: {register.Code}\n" +
                            $"Họ và tên: {regDonor?.FullName}\n" +
                            (!string.IsNullOrWhiteSpace(regDonor?.StudentCode) ? $"Mã SV: {regDonor.StudentCode}\n" : "") +
                            $"Số điện thoại: {regDonor?.Phone}\n" +
                            $"Chiến dịch: {campaign?.Name}\n" +
                            $"Trạng thái: Đã khai báo sức khỏe\n" +
                            $"Xuất trình tại Bàn đón tiếp để điểm danh";

            ViewBag.IsDeclared = isDeclared;
            ViewBag.QrData = qrData;
            ViewBag.UserAccount = account;

            return View(register);
        }

        // POST: /Campaign/SubmitHealthDeclaration
        [HttpPost]
        public async Task<IActionResult> SubmitHealthDeclaration(
            int registerId,
            double weight,
            double height,
            bool chronicDisease,
            bool recentTattoo,
            bool recentAntibiotics,
            bool recentAlcohol,
            bool feelsHealthy,
            bool femaleIssues,
            string? medicalNote)
        {
            // Kiểm tra trạng thái đăng nhập
            int? accountId = HttpContext.Session.GetInt32("AccountId");
            if (!accountId.HasValue)
            {
                TempData["ErrorMessage"] = "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại!";
                return RedirectToAction("Login", "Account", new { returnUrl = "/Campaign/HealthDeclaration" });
            }

            var register = await _context.TbRegisters
                .Include(r => r.Donor)
                .Include(r => r.Campaign)
                .FirstOrDefaultAsync(r => r.RegisterId == registerId);

            if (register == null)
            {
                return NotFound("Không tìm thấy hồ sơ đăng ký!");
            }

            bool passedInitialScreening = (weight >= 45) && !chronicDisease && !recentTattoo && !recentAntibiotics && !recentAlcohol && feelsHealthy && !femaleIssues;
            string screeningVerdict = passedInitialScreening ? "DU_DIEU_KIEN_BAN_DAU" : "BAC_SI_CAN_LUU_Y";

            // Định dạng chi tiết TOÀN BỘ thông tin người đó đã chọn ở phiếu khảo sát sức khỏe
            string declarationRecord = 
                $"\n\n📋 [CHI TIẾT PHIẾU KHẢO SÁT SỨC KHỎE]:\n" +
                $"• Cân nặng: {weight} kg | Chiều cao: {height} cm\n" +
                $"• Cảm giác sức khỏe hôm nay: {(feelsHealthy ? "Khỏe mạnh, không sốt/mệt mỏi" : "⚠️ Đang mệt mỏi / có triệu chứng ốm sốt")}\n" +
                $"• Tiền sử bệnh (Tim mạch, Viêm gan B/C, HIV, Lao, Ung thư...): {(chronicDisease ? "⚠️ CÓ tiền sử bệnh" : "Không có")}\n" +
                $"• Xăm mình, xỏ khuyên, phẫu thuật (< 6 tháng): {(recentTattoo ? "⚠️ CÓ (dưới 6 tháng)" : "Không")}\n" +
                $"• Uống thuốc kháng sinh, giảm đau (< 7 ngày): {(recentAntibiotics ? "⚠️ CÓ dùng thuốc" : "Không")}\n" +
                $"• Uống rượu, bia, chất kích thích (< 24 giờ): {(recentAlcohol ? "⚠️ CÓ uống rượu bia" : "Không")}\n" +
                $"• Dành cho nữ (Kinh nguyệt / Thai / Con nhỏ < 12 tháng): {(femaleIssues ? "⚠️ CÓ" : "Không")}\n" +
                $"• Ghi chú thêm cho Bác sĩ: {(string.IsNullOrWhiteSpace(medicalNote) ? "Không có" : medicalNote.Trim())}\n" +
                $"• Kết quả sơ bộ: {(passedInitialScreening ? "✅ ĐỦ ĐIỀU KIỆN BAN ĐẦU" : "⚠️ CẦN BÁC SĨ LƯU Ý KHI SÀNG LỌC")}";

            // Dọn dẹp bản ghi khảo sát cũ nếu nộp lại
            string cleanNote = register.Note ?? "";
            int kbIdx = cleanNote.IndexOf(" [KB Sức khỏe:");
            if (kbIdx >= 0) cleanNote = cleanNote.Substring(0, kbIdx).TrimEnd();
            int surveyIdx = cleanNote.IndexOf("\n\n📋 [CHI TIẾT PHIẾU KHẢO SÁT");
            if (surveyIdx >= 0) cleanNote = cleanNote.Substring(0, surveyIdx).TrimEnd();
            int oldSurveyIdx = cleanNote.IndexOf("\n\n📋 [PHIẾU KHẢO SÁT");
            if (oldSurveyIdx >= 0) cleanNote = cleanNote.Substring(0, oldSurveyIdx).TrimEnd();

            register.Note = cleanNote + declarationRecord;

            // Cập nhật các cột sức khỏe mới
            register.Weight = (decimal)weight;
            register.Height = (decimal)height;
            register.HasChronicDisease = chronicDisease;
            register.HasRecentTattoo = recentTattoo;
            register.HasRecentAntibiotics = recentAntibiotics;
            register.HasRecentAlcohol = recentAlcohol;
            register.IsHealthyFeeling = feelsHealthy;
            register.IsFemaleSpecific = femaleIssues;

            // Thử gán trạng thái Declared
            register.Status = "Declared";

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                try
                {
                    _context.Entry(register).State = EntityState.Detached;
                    var fallbackReg = await _context.TbRegisters.FindAsync(registerId);
                    if (fallbackReg != null)
                    {
                        fallbackReg.Note = register.Note;
                        fallbackReg.Status = "Pending";
                        await _context.SaveChangesAsync();
                    }
                }
                catch
                {
                    // Tránh lỗi văng 500 cho người dùng
                }
            }

            TempData["DeclarationSuccess"] = true;
            TempData["DeclarationPassed"] = passedInitialScreening;
            TempData["DeclaredRegisterId"] = register.RegisterId;

            return RedirectToAction(nameof(HealthDeclaration), new { registerId = register.RegisterId });
        }
    }
}
