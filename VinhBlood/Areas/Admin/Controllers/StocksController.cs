using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class StocksController : Controller
    {
        private readonly VinhBloodContext _context;

        public StocksController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Admin/Stocks
        public async Task<IActionResult> Index()
        {
            // Đảm bảo đủ các nhóm máu trong bảng stock
            var bloodTypes = await _context.TbBloodTypes.ToListAsync();
            foreach (var bt in bloodTypes)
            {
                var existing = await _context.TbStocks.FirstOrDefaultAsync(s => s.BloodTypeId == bt.BloodTypeId);
                if (existing == null)
                {
                    _context.TbStocks.Add(new TbStock
                    {
                        BloodTypeId = bt.BloodTypeId,
                        Quantity = 0,
                        MinimumQuantity = 10,
                        UpdatedDate = DateTime.Now
                    });
                }
            }
            await _context.SaveChangesAsync();

            var stocks = await _context.TbStocks
                .Include(s => s.BloodType)
                .OrderBy(s => s.BloodTypeId)
                .ToListAsync();

            ViewBag.TotalBags = stocks.Sum(s => s.Quantity);
            ViewBag.ShortageCount = stocks.Count(s => s.Quantity < s.MinimumQuantity);

            return View(stocks);
        }

        // POST: /Admin/Stocks/Update
        [HttpPost]
        public async Task<IActionResult> Update(int stockId, int quantity, int minimumQuantity, string? reason)
        {
            var stock = await _context.TbStocks
                .Include(s => s.BloodType)
                .FirstOrDefaultAsync(s => s.StockId == stockId);

            if (stock == null)
            {
                return NotFound();
            }

            stock.Quantity = Math.Max(0, quantity);
            stock.MinimumQuantity = Math.Max(1, minimumQuantity);
            stock.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã cập nhật số lượng tồn kho nhóm máu {stock.BloodType.Name}: {stock.Quantity} túi (Tối thiểu: {stock.MinimumQuantity}). Lý do: {reason ?? "Điều chỉnh định kỳ"}";

            return RedirectToAction(nameof(Index));
        }
    }
}

