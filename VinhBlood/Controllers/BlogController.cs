using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class BlogController : Controller
    {
        private readonly VinhBloodContext _context;

        public BlogController(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search)
        {
            var query = _context.TbBlogs
                .Include(b => b.Category)
                .Where(b => b.Status == "Published");

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b => b.Title.Contains(search) || (b.Summary != null && b.Summary.Contains(search)));
            }

            var blogs = await query
                .OrderByDescending(b => b.PublishedDate ?? b.CreatedDate)
                .ToListAsync();

            ViewBag.Categories = await _context.TbBlogCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchKeyword = search;

            return View(blogs);
        }

        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var blog = await _context.TbBlogs
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Include(b => b.TbBlogComments.Where(c => c.IsActive))
                .FirstOrDefaultAsync(b => b.Slug == id || b.BlogId.ToString() == id);

            if (blog == null) return NotFound();

            // Tăng lượt xem
            blog.ViewCount += 1;
            await _context.SaveChangesAsync();

            // Tin liên quan
            ViewBag.RelatedBlogs = await _context.TbBlogs
                .Where(b => b.Status == "Published" && b.BlogId != blog.BlogId && b.CategoryId == blog.CategoryId)
                .Take(3)
                .ToListAsync();

            return View(blog);
        }
    }
}

