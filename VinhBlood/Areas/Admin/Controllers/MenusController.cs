using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MenusController : Controller
    {
        private readonly VinhBloodContext _context;

        public MenusController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Menus
        public async Task<IActionResult> Index()
        {
            var menus = await _context.TbMenus
                .Include(m => m.Parent)
                .OrderBy(m => m.ParentId)
                .ThenBy(m => m.SortOrder)
                .ToListAsync();

            return View(menus);
        }

        // GET: Admin/Menus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var menu = await _context.TbMenus
                .Include(m => m.Parent)
                .Include(m => m.InverseParent)
                .FirstOrDefaultAsync(m => m.MenuId == id);

            if (menu == null) return NotFound();

            return View(menu);
        }

        // GET: Admin/Menus/Create
        public IActionResult Create()
        {
            ViewData["ParentId"] = new SelectList(_context.TbMenus.Where(m => m.ParentId == null), "MenuId", "Title");
            return View();
        }

        // POST: Admin/Menus/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbMenu menu)
        {
            ModelState.Remove("Parent");
            ModelState.Remove("InverseParent");

            if (ModelState.IsValid)
            {
                menu.CreatedDate = DateTime.Now;
                _context.TbMenus.Add(menu);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm menu mới thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ParentId"] = new SelectList(_context.TbMenus.Where(m => m.ParentId == null), "MenuId", "Title", menu.ParentId);
            return View(menu);
        }

        // GET: Admin/Menus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var menu = await _context.TbMenus.FindAsync(id);
            if (menu == null) return NotFound();

            ViewData["ParentId"] = new SelectList(_context.TbMenus.Where(m => m.ParentId == null && m.MenuId != id), "MenuId", "Title", menu.ParentId);
            return View(menu);
        }

        // POST: Admin/Menus/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbMenu menu)
        {
            if (id != menu.MenuId) return NotFound();

            var existing = await _context.TbMenus.FindAsync(id);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(menu.Title))
            {
                ModelState.AddModelError("Title", "Vui lòng nhập tiêu đề menu!");
            }

            ModelState.Remove("Parent");
            ModelState.Remove("InverseParent");

            if (ModelState.IsValid)
            {
                existing.Title = menu.Title.Trim();
                existing.Url = string.IsNullOrWhiteSpace(menu.Url) ? "#" : menu.Url.Trim();
                existing.Icon = menu.Icon;
                existing.SortOrder = menu.SortOrder;
                existing.Target = string.IsNullOrWhiteSpace(menu.Target) ? "_self" : menu.Target;
                existing.ParentId = menu.ParentId;
                existing.IsActive = menu.IsActive;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Cập nhật menu '{existing.Title}' thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ParentId"] = new SelectList(_context.TbMenus.Where(m => m.ParentId == null && m.MenuId != id), "MenuId", "Title", menu.ParentId);
            return View(menu);
        }

        // GET: Admin/Menus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var menu = await _context.TbMenus
                .Include(m => m.Parent)
                .FirstOrDefaultAsync(m => m.MenuId == id);

            if (menu == null) return NotFound();

            return View(menu);
        }

        // POST: Admin/Menus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var menu = await _context.TbMenus.FindAsync(id);
            if (menu != null)
            {
                try
                {
                    await _context.Database.ExecuteSqlRawAsync("UPDATE tb_Menu SET ParentId = NULL WHERE ParentId = {0}", id);
                    _context.TbMenus.Remove(menu);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Đã xóa menu '{menu.Title}' thành công!";
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "Không thể xóa menu do có liên kết dữ liệu!";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

