using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class AccountController : Controller
    {
        private readonly VinhBloodContext _context;

        public AccountController(VinhBloodContext context)
        {
            _context = context;
        }

        public static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                var builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!";
                return View();
            }

            var hash = ComputeSha256Hash(password);

            // Check matching username and either hashed or direct password
            var account = await _context.TbAccounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == username.Trim() 
                                       && (a.PasswordHash == hash || a.PasswordHash == password));

            if (account == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không chính xác!";
                return View();
            }

            if (!account.IsActive)
            {
                ViewBag.Error = "Tài khoản của bạn hiện đang bị tạm khóa. Vui lòng liên hệ quản trị viên!";
                return View();
            }

            var rName = account.Role?.RoleName?.ToLower() ?? "";
            var uName = account.Username.ToLower();
            var fName = account.FullName.ToLower();

            // Nhận diện phân quyền chuẩn xác theo bảng tb_Role:
            // 1: Admin, 2: Staff, 3: Donor, 4: Student, 5: Organizer, 6: Medical
            bool isAdmin = account.RoleId == 1 || rName.Contains("admin") || uName == "admin";
            bool isDoctor = !isAdmin && (account.RoleId == 6 || rName == "medical" || rName.Contains("doctor") || rName.Contains("y tế") || rName.Contains("bác sĩ"));
            bool isOrganizer = !isAdmin && !isDoctor && (account.RoleId == 5 || account.RoleId == 2 || rName.Contains("organizer") || rName.Contains("btc") || rName.Contains("tổ chức") || rName.Contains("staff") || rName.Contains("nhân viên"));

            // Chuẩn hóa tên quyền hiển thị
            string displayRoleName = account.Role?.RoleName ?? "Sinh viên";
            if (isAdmin)
            {
                displayRoleName = "Quản trị viên";
            }
            else if (isDoctor)
            {
                displayRoleName = "Bác sĩ / Cán bộ y tế";
            }
            else if (isOrganizer)
            {
                displayRoleName = "Ban tổ chức / Tiếp đón";
            }
            else if (account.RoleId == 4 || rName.Contains("student"))
            {
                displayRoleName = "Sinh viên";
            }
            else if (account.RoleId == 3 || rName.Contains("donor"))
            {
                displayRoleName = "Người hiến máu";
            }

            // Save session
            HttpContext.Session.SetInt32("AccountId", account.AccountId);
            HttpContext.Session.SetString("Username", account.Username);
            HttpContext.Session.SetString("FullName", account.FullName);
            HttpContext.Session.SetInt32("RoleId", account.RoleId);
            HttpContext.Session.SetString("RoleName", displayRoleName);

            account.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                // Nếu là tài khoản sinh viên/người hiến máu nhưng returnUrl dẫn vào Admin thì chuyển về trang chủ
                if (!isAdmin && !isDoctor && !isOrganizer && returnUrl.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Home");
                }
                return Redirect(returnUrl);
            }

            // 1. Phân quyền Admin -> Vào Bảng điều khiển quản trị
            if (isAdmin)
            {
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            // 2. Phân quyền Y tế / Bác sĩ (Medical) -> Vào thẳng Bàn khám sàng lọc
            if (isDoctor)
            {
                return RedirectToAction("Index", "Screening", new { area = "Admin" });
            }

            // 3. Phân quyền Ban tổ chức (Organizer) -> Vào thẳng Bàn đón tiếp điểm danh QR
            if (isOrganizer)
            {
                return RedirectToAction("Index", "CheckIn", new { area = "Admin" });
            }

            // 4. Sinh viên hoặc Người ngoài trường -> Về trang chủ
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string fullName, string username, string email, string phone, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng điền các trường thông tin bắt buộc!";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }

            // Check if username exists
            var exists = await _context.TbAccounts.AnyAsync(a => a.Username == username.Trim());
            if (exists)
            {
                ViewBag.Error = "Tên đăng nhập này đã có người sử dụng. Vui lòng chọn tên khác!";
                return View();
            }

            // Gán vai trò mặc định: Sinh viên (Student, RoleId = 4) hoặc Donor (RoleId = 3)
            var userRole = await _context.TbRoles.FirstOrDefaultAsync(r => r.RoleName == "Student")
                           ?? await _context.TbRoles.FirstOrDefaultAsync(r => r.RoleName == "Donor")
                           ?? await _context.TbRoles.FirstOrDefaultAsync(r => r.RoleId == 4)
                           ?? await _context.TbRoles.FirstOrDefaultAsync(r => r.RoleId == 3);

            int roleId = userRole?.RoleId ?? 4;

            // 1. Tìm hoặc tạo mới hồ sơ người hiến máu TbDonor cho tài khoản này
            var cleanPhone = string.IsNullOrWhiteSpace(phone) ? ("09" + new Random().Next(10000000, 99999999).ToString()) : phone.Trim();
            var existingDonor = await _context.TbDonors
                .FirstOrDefaultAsync(d => (!string.IsNullOrEmpty(phone) && d.Phone == cleanPhone)
                                       || (!string.IsNullOrEmpty(email) && d.Email == email.Trim())
                                       || d.FullName == fullName.Trim());

            int donorId;
            if (existingDonor != null)
            {
                donorId = existingDonor.DonorId;
            }
            else
            {
                var newDonor = new TbDonor
                {
                    Code = "DN" + DateTime.Now.ToString("yyMMddHHmmss"),
                    FullName = fullName.Trim(),
                    Phone = cleanPhone,
                    Email = email?.Trim(),
                    DonorType = "Student",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                _context.TbDonors.Add(newDonor);
                await _context.SaveChangesAsync();
                donorId = newDonor.DonorId;
            }

            var newAccount = new TbAccount
            {
                FullName = fullName.Trim(),
                Username = username.Trim(),
                Email = email?.Trim(),
                Phone = cleanPhone,
                PasswordHash = ComputeSha256Hash(password),
                RoleId = roleId,
                DonorId = donorId,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.TbAccounts.Add(newAccount);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Bạn có thể đăng nhập ngay bây giờ.";
            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}

