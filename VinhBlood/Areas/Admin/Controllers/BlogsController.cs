using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogsController : Controller
    {
        private readonly VinhBloodContext _context;

        public BlogsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Blogs
        public async Task<IActionResult> Index()
        {
            var blogs = await _context.TbBlogs
                .Include(b => b.Category)
                .Include(b => b.Author)
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();

            return View(blogs);
        }

        // GET: Admin/Blogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var blog = await _context.TbBlogs
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Include(b => b.TbBlogComments)
                .FirstOrDefaultAsync(m => m.BlogId == id);

            if (blog == null) return NotFound();

            return View(blog);
        }

        // GET: Admin/Blogs/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.TbBlogCategories.Where(c => c.IsActive), "CategoryId", "Name");
            return View();
        }

        // POST: Admin/Blogs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbBlog blog)
        {
            if (ModelState.IsValid)
            {
                blog.CreatedDate = DateTime.Now;
                blog.PublishedDate = DateTime.Now;
                if (string.IsNullOrWhiteSpace(blog.Slug))
                {
                    blog.Slug = Function.TitleSlugGenerationAlias(blog.Title);
                }
                _context.TbBlogs.Add(blog);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm bài viết mới thành công!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.TbBlogCategories.Where(c => c.IsActive), "CategoryId", "Name", blog.CategoryId);
            return View(blog);
        }

        // GET: Admin/Blogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var blog = await _context.TbBlogs.FindAsync(id);
            if (blog == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.TbBlogCategories.Where(c => c.IsActive), "CategoryId", "Name", blog.CategoryId);
            return View(blog);
        }

        // POST: Admin/Blogs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbBlog blog)
        {
            if (id != blog.BlogId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    blog.UpdatedDate = DateTime.Now;
                    if (string.IsNullOrWhiteSpace(blog.Slug))
                    {
                        blog.Slug = Function.TitleSlugGenerationAlias(blog.Title);
                    }
                    _context.Update(blog);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật bài viết thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TbBlogs.Any(e => e.BlogId == blog.BlogId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.TbBlogCategories.Where(c => c.IsActive), "CategoryId", "Name", blog.CategoryId);
            return View(blog);
        }

        // GET: Admin/Blogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var blog = await _context.TbBlogs
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.BlogId == id);

            if (blog == null) return NotFound();

            return View(blog);
        }

        // POST: Admin/Blogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var blog = await _context.TbBlogs.FindAsync(id);
            if (blog != null)
            {
                _context.TbBlogs.Remove(blog);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa bài viết thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

