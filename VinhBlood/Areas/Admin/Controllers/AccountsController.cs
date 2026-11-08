using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Controllers;
using VinhBlood.Models;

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
            ViewBag.RoleId = new SelectList(await _context.TbRoles.ToListAsync(), "RoleId", "RoleName");
            return View();
        }

        // POST: Admin/Accounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbAccount account, string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("PasswordHash", "Vui lòng nhập mật khẩu cho tài khoản!");
            }

            if (await _context.TbAccounts.AnyAsync(a => a.Username == account.Username.Trim()))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
            }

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
            if (id != account.AccountId) return NotFound();

            var existing = await _context.TbAccounts.FindAsync(id);
            if (existing == null) return NotFound();

            if (ModelState.IsValid)
            {
                existing.FullName = account.FullName;
                existing.Email = account.Email;
                existing.Phone = account.Phone;
                existing.RoleId = account.RoleId;
                existing.IsActive = account.IsActive;

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    existing.PasswordHash = AccountController.ComputeSha256Hash(newPassword);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cập nhật tài khoản thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoleId = new SelectList(await _context.TbRoles.ToListAsync(), "RoleId", "RoleName", account.RoleId);
            return View(account);
        }

        // POST: Admin/Accounts/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var account = await _context.TbAccounts.FindAsync(id);
            if (account != null)
            {
                account.IsActive = !account.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = account.IsActive ? "Đã kích hoạt tài khoản!" : "Đã khóa tài khoản!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Accounts/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var account = await _context.TbAccounts.FindAsync(id);
            if (account != null)
            {
                _context.TbAccounts.Remove(account);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa tài khoản khỏi hệ thống!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

