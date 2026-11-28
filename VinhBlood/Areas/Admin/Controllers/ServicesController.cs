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

            ModelState.Remove("TbCampaigns");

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

            var existing = await _context.TbServices.FindAsync(id);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(service.Name))
            {
                ModelState.AddModelError("Name", "Vui lòng nhập tên dịch vụ!");
            }

            ModelState.Remove("TbCampaigns");

            if (ModelState.IsValid)
            {
                existing.Name = service.Name.Trim();
                existing.Description = service.Description;
                existing.Icon = service.Icon;
                existing.ImageUrl = service.ImageUrl;
                existing.Order = service.Order;
                existing.IsActive = service.IsActive;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Cập nhật dịch vụ '{existing.Name}' thành công!";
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
                try
                {
                    await _context.Database.ExecuteSqlRawAsync("UPDATE tb_Campaign SET ServiceId = NULL WHERE ServiceId = {0}", id);
                    _context.TbServices.Remove(service);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Đã xóa dịch vụ '{service.Name}' thành công!";
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "Không thể xóa dịch vụ này do đang có liên kết dữ liệu!";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

