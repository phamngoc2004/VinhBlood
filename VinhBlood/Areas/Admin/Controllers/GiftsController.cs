using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GiftsController : Controller
    {
        private readonly VinhBloodContext _context;

        public GiftsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Gifts
        public async Task<IActionResult> Index()
        {
            var gifts = await _context.TbGifts.OrderBy(g => g.GiftId).ToListAsync();
            return View(gifts);
        }

        // GET: Admin/Gifts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Gifts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbGift gift)
        {
            if (ModelState.IsValid)
            {
                _context.TbGifts.Add(gift);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm phần quà mới thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(gift);
        }

        // GET: Admin/Gifts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var gift = await _context.TbGifts.FindAsync(id);
            if (gift == null) return NotFound();

            return View(gift);
        }

        // POST: Admin/Gifts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbGift gift)
        {
            if (id != gift.GiftId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gift);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật quà tặng thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TbGifts.Any(e => e.GiftId == gift.GiftId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gift);
        }

        // GET: Admin/Gifts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var gift = await _context.TbGifts.FirstOrDefaultAsync(m => m.GiftId == id);
            if (gift == null) return NotFound();

            return View(gift);
        }

        // POST: Admin/Gifts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gift = await _context.TbGifts.FindAsync(id);
            if (gift != null)
            {
                _context.TbGifts.Remove(gift);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa phần quà thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

