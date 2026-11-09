using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.ViewComponents
{
    public class AboutViewComponent : ViewComponent
    {
        private readonly VinhBloodContext _context;

        public AboutViewComponent(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var item = await _context.TbAbouts
                .Include(a => a.TbAboutFeatures.Where(f => f.IsActive).OrderBy(f => f.SortOrder))
                .FirstOrDefaultAsync(a => a.IsActive);

            return View(item);
        }
    }
}
