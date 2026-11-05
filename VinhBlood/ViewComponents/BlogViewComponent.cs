using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.ViewComponents
{
    public class BlogViewComponent : ViewComponent
    {
        private readonly VinhBloodContext _context;

        public BlogViewComponent(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = await _context.TbBlogs
                .Include(b => b.Category)
                .Where(b => b.Status == "Published")
                .OrderByDescending(b => b.PublishedDate ?? b.CreatedDate)
                .Take(6)
                .ToListAsync();

            return View(items);
        }
    }
}

