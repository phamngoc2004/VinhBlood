using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.ViewComponents
{
    public class StockViewComponent : ViewComponent
    {
        private readonly VinhBloodContext _context;

        public StockViewComponent(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var stocks = await _context.TbStocks
                .Include(s => s.BloodType)
                .OrderBy(s => s.BloodTypeId)
                .ToListAsync();

            ViewBag.LowStockBloodNames = stocks
                .Where(s => s.Quantity < s.MinimumQuantity)
                .Select(s => s.BloodType?.Code ?? s.BloodType?.Name ?? "")
                .Where(n => !string.IsNullOrEmpty(n))
                .ToList();

            return View(stocks);
        }
    }
}
