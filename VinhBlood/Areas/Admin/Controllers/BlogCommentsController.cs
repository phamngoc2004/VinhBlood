using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogCommentsController : Controller
    {
        private readonly VinhBloodContext _context;

        public BlogCommentsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/BlogComments
        public async Task<IActionResult> Index(int? blogId, string? status, string? search)
        {
            var query = _context.TbBlogComments
                .Include(c => c.Blog)
                .AsQueryable();

            if (blogId.HasValue && blogId.Value > 0)
            {
                query = query.Where(c => c.BlogId == blogId.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Approved")
                    query = query.Where(c => c.IsApproved);
                else if (status == "Pending")
                    query = query.Where(c => !c.IsApproved);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c => c.Name.ToLower().Contains(s)
                                      || (c.Email != null && c.Email.ToLower().Contains(s))
                                      || c.Content.ToLower().Contains(s));
            }

            var comments = await query.OrderByDescending(c => c.CreatedDate).ToListAsync();

            ViewBag.Blogs = new SelectList(await _context.TbBlogs.OrderByDescending(b => b.CreatedDate).ToListAsync(), "BlogId", "Title", blogId);
            ViewBag.SelectedBlogId = blogId;
            ViewBag.SelectedStatus = status;
            ViewBag.Search = search;

            return View(comments);
        }

        // GET: Admin/BlogComments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var comment = await _context.TbBlogComments
                .Include(c => c.Blog)
                .Include(c => c.Account)
                .FirstOrDefaultAsync(m => m.CommentId == id);

            if (comment == null) return NotFound();

            return View(comment);
        }

        // POST: Admin/BlogComments/ToggleApproval/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleApproval(int id)
        {
            var comment = await _context.TbBlogComments.FindAsync(id);
            if (comment != null)
            {
                comment.IsApproved = !comment.IsApproved;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = comment.IsApproved ? "Đã duyệt hiển thị bình luận!" : "Đã hủy duyệt bình luận!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/BlogComments/ToggleActive/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var comment = await _context.TbBlogComments.FindAsync(id);
            if (comment != null)
            {
                comment.IsActive = !comment.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = comment.IsActive ? "Đã kích hoạt bình luận!" : "Đã khóa bình luận!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/BlogComments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.TbBlogComments.FindAsync(id);
            if (comment != null)
            {
                _context.TbBlogComments.Remove(comment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa bình luận thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

