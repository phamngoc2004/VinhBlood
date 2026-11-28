using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Controllers;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProfileController : Controller
    {
        private readonly VinhBloodContext _context;

        public ProfileController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Admin/Profile
        public async Task<IActionResult> Index()
        {
            int? accountId = HttpContext.Session.GetInt32("AccountId");
            if (accountId == null)
            {
                return RedirectToAction("Login", "Account", new { area = "", returnUrl = "/Admin/Profile" });
            }

            var account = await _context.TbAccounts
                .Include(a => a.Role)
                .Include(a => a.Donor)
                .FirstOrDefaultAsync(a => a.AccountId == accountId.Value);

            if (account == null)
            {
                return RedirectToAction("Logout", "Account", new { area = "" });
            }

            return View(account);
        }

        // POST: /Admin/Profile/UpdateInfo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInfo(string fullName, string email, string phone)
        {
            int? accountId = HttpContext.Session.GetInt32("AccountId");
            if (accountId == null) return RedirectToAction("Login", "Account", new { area = "" });

            var account = await _context.TbAccounts
                .Include(a => a.Donor)
                .FirstOrDefaultAsync(a => a.AccountId == accountId.Value);

            if (account == null) return NotFound();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                TempData["ErrorMessage"] = "Họ và tên không được để trống!";
                return RedirectToAction(nameof(Index));
            }

            account.FullName = fullName.Trim();
            account.Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            account.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();

            // Đồng bộ sang TbDonor nếu có liên kết
            if (account.Donor != null)
            {
                account.Donor.FullName = account.FullName;
                if (!string.IsNullOrEmpty(account.Email)) account.Donor.Email = account.Email;
                if (!string.IsNullOrEmpty(account.Phone)) account.Donor.Phone = account.Phone;
            }

            // Cập nhật lại session
            HttpContext.Session.SetString("FullName", account.FullName);

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật thông tin tài khoản thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Profile/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            int? accountId = HttpContext.Session.GetInt32("AccountId");
            if (accountId == null) return RedirectToAction("Login", "Account", new { area = "" });

            var account = await _context.TbAccounts.FindAsync(accountId.Value);
            if (account == null) return NotFound();

            if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới!";
                return RedirectToAction(nameof(Index));
            }

            if (newPassword.Length < 6)
            {
                TempData["ErrorMessage"] = "Mật khẩu mới phải có tối thiểu 6 ký tự!";
                return RedirectToAction(nameof(Index));
            }

            if (newPassword != confirmPassword)
            {
                TempData["ErrorMessage"] = "Xác nhận mật khẩu mới không khớp!";
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra mật khẩu hiện tại
            var currentHash = AccountController.ComputeSha256Hash(currentPassword);
            if (account.PasswordHash != currentHash && account.PasswordHash != currentPassword)
            {
                TempData["ErrorMessage"] = "Mật khẩu hiện tại không chính xác! Vui lòng thử lại.";
                return RedirectToAction(nameof(Index));
            }

            // Lưu mật khẩu mới đã hash
            account.PasswordHash = AccountController.ComputeSha256Hash(newPassword);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Mật khẩu mới đã được cập nhật.";
            return RedirectToAction(nameof(Index));
        }
    }
}
