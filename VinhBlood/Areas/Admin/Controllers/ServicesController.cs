using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ServicesController : Controller
    {
        private readonly VinhBloodContext _context;

        public ServicesController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Services
        public async Task<IActionResult> Index()
        {
            var services = await _context.TbServices
                .OrderBy(s => s.Order)
                .ThenBy(s => s.ServiceId)
                .ToListAsync();
            return View(services);
        }

        // GET: Admin/Services/Create
        public IActionResult Create()
        {
            var model = new TbService
            {
                IsActive = true,
                Order = 1,
                Icon = "bi-heart-pulse-fill",
                CreatedDate = DateTime.Now
            };
            return View(model);
        }

        // POST: Admin/Services/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbService service)
        {
            if (string.IsNullOrWhiteSpace(service.Name))
            {
                ModelState.AddModelError("Name", "Vui lòng nhập tên dịch vụ!");
            }

            if (ModelState.IsValid)
            {
                service.CreatedDate = DateTime.Now;
                _context.TbServices.Add(service);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm dịch vụ mới thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        // GET: Admin/Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var service = await _context.TbServices.FindAsync(id);
            if (service == null) return NotFound();

            return View(service);
        }

        // POST: Admin/Services/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbService service)
        {
            if (id != service.ServiceId) return NotFound();

            if (string.IsNullOrWhiteSpace(service.Name))
            {
                ModelState.AddModelError("Name", "Vui lòng nhập tên dịch vụ!");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(service);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật dịch vụ thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TbServices.Any(e => e.ServiceId == service.ServiceId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        // GET: Admin/Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var service = await _context.TbServices.FirstOrDefaultAsync(m => m.ServiceId == id);
            if (service == null) return NotFound();

            return View(service);
        }

        // POST: Admin/Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _context.TbServices.FindAsync(id);
            if (service != null)
            {
                _context.TbServices.Remove(service);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa dịch vụ thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

