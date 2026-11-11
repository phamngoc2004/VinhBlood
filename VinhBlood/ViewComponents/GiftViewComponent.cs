using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.ViewComponents
{
    public class GiftViewComponent : ViewComponent
    {
        private readonly VinhBloodContext _context;

        public GiftViewComponent(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var gifts = await _context.TbGifts
                .Where(g => g.IsActive)
                .OrderBy(g => g.GiftId)
                .ToListAsync();

            return View(gifts);
        }
    }
}
