using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Controllers;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountsController : Controller
    {
        private readonly VinhBloodContext _context;

        public AccountsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Accounts
        public async Task<IActionResult> Index(int? roleId, string? search)
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào mục Quản lý tài khoản!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var query = _context.TbAccounts
                .Include(a => a.Role)
                .AsQueryable();

            if (roleId.HasValue && roleId.Value > 0)
            {
                query = query.Where(a => a.RoleId == roleId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(a => a.FullName.ToLower().Contains(s)
                                      || a.Username.ToLower().Contains(s)
                                      || (a.Email != null && a.Email.ToLower().Contains(s))
                                      || (a.Phone != null && a.Phone.Contains(s)));
            }

            var accounts = await query.OrderByDescending(a => a.CreatedDate).ToListAsync();
            ViewBag.Roles = new SelectList(await _context.TbRoles.ToListAsync(), "RoleId", "RoleName", roleId);
            ViewBag.Search = search;
            ViewBag.SelectedRoleId = roleId;

            return View(accounts);
        }

        // GET: Admin/Accounts/Create
        public async Task<IActionResult> Create()
        {
            if (!Function.IsAdmin(HttpContext.Session)) return RedirectToAction("Index", "Home", new { area = "" });
            ViewBag.RoleId = new SelectList(await _context.TbRoles.ToListAsync(), "RoleId", "RoleName");
            return View();
        }

        // POST: Admin/Accounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbAccount account, string password)
        {
            if (!Function.IsAdmin(HttpContext.Session)) return RedirectToAction("Index", "Home", new { area = "" });
            if (string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("PasswordHash", "Vui lòng nhập mật khẩu cho tài khoản!");
            }

            if (await _context.TbAccounts.AnyAsync(a => a.Username == account.Username.Trim()))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
            }

            ModelState.Remove("Role");
            ModelState.Remove("PasswordHash");

            if (ModelState.IsValid)
            {
                account.Username = account.Username.Trim();
                account.PasswordHash = AccountController.ComputeSha256Hash(password);
                account.CreatedDate = DateTime.Now;
                _context.TbAccounts.Add(account);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Tạo mới tài khoản thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoleId = new SelectList(await _context.TbRoles.ToListAsync(), "RoleId", "RoleName", account.RoleId);
            return View(account);
        }

        // GET: Admin/Accounts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!Function.IsAdmin(HttpContext.Session)) return RedirectToAction("Index", "Home", new { area = "" });
            if (id == null) return NotFound();

            var account = await _context.TbAccounts.FindAsync(id);
            if (account == null) return NotFound();

            ViewBag.RoleId = new SelectList(await _context.TbRoles.ToListAsync(), "RoleId", "RoleName", account.RoleId);
            return View(account);
        }

        // POST: Admin/Accounts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbAccount account, string? newPassword)
        {
            if (!Function.IsAdmin(HttpContext.Session)) return RedirectToAction("Index", "Home", new { area = "" });
            if (id != account.AccountId) return NotFound();

            var existing = await _context.TbAccounts.FindAsync(id);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(account.FullName))
            {
                ModelState.AddModelError("FullName", "Vui lòng nhập họ và tên!");
            }

            // Gỡ bỏ kiểm tra các thuộc tính điều hướng hoặc thuộc tính không đổi
            ModelState.Remove("Role");
            ModelState.Remove("PasswordHash");
            ModelState.Remove("Username");

            // Kiểm tra trùng lặp email nếu người dùng nhập email
            string? cleanEmail = string.IsNullOrWhiteSpace(account.Email) ? null : account.Email.Trim();
            if (!string.IsNullOrEmpty(cleanEmail) && await _context.TbAccounts.AnyAsync(a => a.AccountId != id && a.Email == cleanEmail))
            {
                ModelState.AddModelError("Email", "Địa chỉ Email này đã được sử dụng bởi một tài khoản khác!");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existing.FullName = account.FullName.Trim();
                    existing.Email = cleanEmail;
                    existing.Phone = string.IsNullOrWhiteSpace(account.Phone) ? null : account.Phone.Trim();
                    existing.RoleId = account.RoleId;
                    existing.IsActive = account.IsActive;

                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        existing.PasswordHash = AccountController.ComputeSha256Hash(newPassword);
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Cập nhật tài khoản '{existing.Username}' thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Không thể lưu thay đổi do xung đột dữ liệu: " + ex.Message);
                }
            }

            ViewBag.RoleId = new SelectList(await _context.TbRoles.ToListAsync(), "RoleId", "RoleName", account.RoleId);
            return View(account);
        }

        // POST: Admin/Accounts/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            if (!Function.IsAdmin(HttpContext.Session)) return RedirectToAction("Index", "Home", new { area = "" });
            var account = await _context.TbAccounts.FindAsync(id);
            if (account != null)
            {
                account.IsActive = !account.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = account.IsActive ? "Đã kích hoạt tài khoản!" : "Đã khóa tài khoản!";
            }
            return RedirectToAction(nameof(Index));
        }

        // Hỗ trợ gỡ bỏ hoặc chuyển giao các liên kết khóa ngoại trước khi xóa tài khoản
        private async Task ReassignOrNullifyReferences(int accountId)
        {
            // Tìm tài khoản Admin dự phòng (ưu tiên AccountId = 1) để gán lại nếu cột không cho phép NULL
            var fallbackAdmin = await _context.TbAccounts
                .Where(a => a.RoleId == 1 && a.AccountId != accountId)
                .OrderBy(a => a.AccountId)
                .Select(a => (int?)a.AccountId)
                .FirstOrDefaultAsync();

            int fallbackId = fallbackAdmin ?? 1;

            // 1. tb_Donation: Cột CreatedBy (gây ra lỗi FK_tb_Donation_Account)
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Donation SET CreatedBy = NULL WHERE CreatedBy = {accountId}");
            }
            catch
            {
                try
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Donation SET CreatedBy = {fallbackId} WHERE CreatedBy = {accountId}");
                }
                catch { }
            }

            // 2. tb_Campaign: Cột CreatedBy (FK_tb_Campaign_Account)
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Campaign SET CreatedBy = NULL WHERE CreatedBy = {accountId}");
            }
            catch
            {
                try
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Campaign SET CreatedBy = {fallbackId} WHERE CreatedBy = {accountId}");
                }
                catch { }
            }

            // 3. tb_Blog: Cột AuthorId
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Blog SET AuthorId = NULL WHERE AuthorId = {accountId}");
            }
            catch
            {
                try
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Blog SET AuthorId = {fallbackId} WHERE AuthorId = {accountId}");
                }
                catch { }
            }

            // 4. tb_Contact: Cột AccountId và RepliedBy
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Contact SET AccountId = NULL WHERE AccountId = {accountId}");
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Contact SET RepliedBy = NULL WHERE RepliedBy = {accountId}");
            }
            catch
            {
                try
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Contact SET RepliedBy = {fallbackId} WHERE RepliedBy = {accountId}");
                }
                catch { }
            }

            // 5. tb_BlogComment: Cột AccountId
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_BlogComment SET AccountId = NULL WHERE AccountId = {accountId}");
            }
            catch { }

            // 6. tb_Register: Cột CheckedInBy, ScreenedBy (nếu có liên kết)
            try
            {
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Register SET CheckedInBy = NULL WHERE CheckedInBy = {accountId}");
                await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE tb_Register SET ScreenedBy = NULL WHERE ScreenedBy = {accountId}");
            }
            catch { }
        }

        // GET: Admin/Accounts/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));
            return await DeleteConfirmed(id.Value);
        }

        // POST: Admin/Accounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!Function.IsAdmin(HttpContext.Session)) return RedirectToAction("Index", "Home", new { area = "" });
            int? currentId = HttpContext.Session.GetInt32("AccountId");
            if (currentId == id)
            {
                TempData["ErrorMessage"] = "Bạn không thể tự xóa tài khoản đang đăng nhập của chính mình!";
                return RedirectToAction(nameof(Index));
            }

            var account = await _context.TbAccounts.FindAsync(id);
            if (account == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản cần xóa!";
                return RedirectToAction(nameof(Index));
            }

            string username = account.Username;
            string fullName = account.FullName;

            // 1. Gỡ bỏ hoặc chuyển giao toàn bộ ràng buộc khóa ngoại trước khi xóa
            await ReassignOrNullifyReferences(id);

            // 2. Thực hiện xóa tài khoản
            try
            {
                // Detach entity ra khỏi ChangeTracker trước khi thực hiện xóa trực tiếp
                _context.Entry(account).State = EntityState.Detached;

                int affected = await _context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM tb_Account WHERE AccountId = {id}");
                if (affected > 0)
                {
                    TempData["SuccessMessage"] = $"Đã xóa vĩnh viễn tài khoản '{username}' ({fullName}) khỏi hệ thống!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception)
            {
                // 3. Fallback: Nếu vẫn còn dữ liệu đặc thù không thể xóa cứng, tự động chuyển sang Khóa tài khoản vĩnh viễn
                _context.ChangeTracker.Clear();
                var fallbackAcc = await _context.TbAccounts.FindAsync(id);
                if (fallbackAcc != null)
                {
                    fallbackAcc.IsActive = false;
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Tài khoản '{username}' có dữ liệu lịch sử quan trọng, hệ thống đã chuyển sang trạng thái KHÓA VĨNH VIỄN để bảo toàn tính toàn vẹn dữ liệu.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

