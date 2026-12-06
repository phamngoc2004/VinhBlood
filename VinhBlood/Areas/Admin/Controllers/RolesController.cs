using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RolesController : Controller
    {
        private readonly VinhBloodContext _context;

        public RolesController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Roles
        public async Task<IActionResult> Index()
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào mục Quản lý phân quyền!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var roles = await _context.TbRoles
                .Include(r => r.TbAccounts)
                .OrderBy(r => r.RoleId)
                .ToListAsync();

            ViewBag.TotalAccounts = await _context.TbAccounts.CountAsync();
            return View(roles);
        }

        // GET: Admin/Roles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào mục Quản lý phân quyền!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (id == null) return NotFound();

            var role = await _context.TbRoles
                .Include(r => r.TbAccounts)
                .FirstOrDefaultAsync(m => m.RoleId == id);

            if (role == null) return NotFound();

            return View(role);
        }

        // GET: Admin/Roles/Create
        public IActionResult Create()
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            return View();
        }

        // POST: Admin/Roles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoleName,Description")] TbRole role)
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                ModelState.AddModelError("RoleName", "Vui lòng nhập tên vai trò!");
            }
            else
            {
                var roleName = role.RoleName.Trim();
                if (await _context.TbRoles.AnyAsync(r => r.RoleName.ToLower() == roleName.ToLower()))
                {
                    ModelState.AddModelError("RoleName", "Tên vai trò này đã tồn tại trong hệ thống!");
                }
            }

            if (ModelState.IsValid)
            {
                role.RoleName = role.RoleName.Trim();
                if (!string.IsNullOrWhiteSpace(role.Description))
                {
                    role.Description = role.Description.Trim();
                }
                _context.TbRoles.Add(role);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã tạo mới vai trò '{role.RoleName}' thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(role);
        }

        // GET: Admin/Roles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (id == null) return NotFound();

            var role = await _context.TbRoles.FindAsync(id);
            if (role == null) return NotFound();

            return View(role);
        }

        // POST: Admin/Roles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RoleId,RoleName,Description")] TbRole role)
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (id != role.RoleId) return NotFound();

            var existing = await _context.TbRoles.FindAsync(id);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(role.RoleName))
            {
                ModelState.AddModelError("RoleName", "Vui lòng nhập tên vai trò!");
            }
            else
            {
                var roleName = role.RoleName.Trim();
                if (await _context.TbRoles.AnyAsync(r => r.RoleId != id && r.RoleName.ToLower() == roleName.ToLower()))
                {
                    ModelState.AddModelError("RoleName", "Tên vai trò này đã trùng với một vai trò khác!");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existing.RoleName = role.RoleName.Trim();
                    existing.Description = string.IsNullOrWhiteSpace(role.Description) ? null : role.Description.Trim();

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Cập nhật vai trò '{existing.RoleName}' thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Không thể lưu thay đổi: " + ex.Message);
                }
            }

            return View(role);
        }

        // POST: Admin/Roles/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!Function.IsAdmin(HttpContext.Session))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện!";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Bảo vệ vai trò cốt lõi hệ thống
            if (id == 1)
            {
                TempData["ErrorMessage"] = "Không thể xóa vai trò 'Quản trị viên' cốt lõi của hệ thống!";
                return RedirectToAction(nameof(Index));
            }
            if (id == 6)
            {
                TempData["ErrorMessage"] = "Không thể xóa vai trò 'Bác sĩ / Y tế' cốt lõi của hệ thống!";
                return RedirectToAction(nameof(Index));
            }

            var role = await _context.TbRoles.Include(r => r.TbAccounts).FirstOrDefaultAsync(r => r.RoleId == id);
            if (role == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy vai trò cần xóa!";
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra có tài khoản nào đang được phân quyền vai trò này không
            int accountCount = role.TbAccounts.Count;
            if (accountCount > 0)
            {
                TempData["ErrorMessage"] = $"Không thể xóa vai trò '{role.RoleName}' vì hiện đang có {accountCount} tài khoản được gán vai trò này. Vui lòng chuyển các tài khoản sang vai trò khác trước khi xóa!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.TbRoles.Remove(role);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa vai trò '{role.RoleName}' khỏi hệ thống thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa vai trò: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
