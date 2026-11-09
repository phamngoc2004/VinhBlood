using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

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

        // BÀI THỰC HÀNH 8: Route chi tiết bài viết chuẩn /blog/{alias}-{id}.html
        [Route("/blog/{alias}-{id}.html")]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || _context.TbBlogs == null)
            {
                return NotFound();
            }

            var blog = await _context.TbBlogs
                .Include(b => b.Category)
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.BlogId == id);

            if (blog == null)
            {
                return NotFound();
            }

            // Tăng lượt xem
            blog.ViewCount += 1;
            await _context.SaveChangesAsync();

            // Danh sách bình luận của bài viết (tb_BlogComment)
            ViewBag.blogComment = await _context.TbBlogComments
                .Where(i => i.BlogId == id && i.IsActive)
                .OrderByDescending(i => i.CreatedDate)
                .ToListAsync();

            // Danh sách bài viết liên quan (cùng danh mục)
            ViewBag.blogRelated = await _context.TbBlogs
                .Where(b => b.Status == "Published" && b.BlogId != id && b.CategoryId == blog.CategoryId)
                .Take(3)
                .OrderByDescending(b => b.BlogId)
                .ToListAsync();

            ViewBag.ImgSrc = !string.IsNullOrEmpty(blog.ImageUrl) ? blog.ImageUrl : "/assets/img/departments-4.jpg";
            ViewBag.PubDate = blog.PublishedDate?.ToString("dd/MM/yyyy") ?? blog.CreatedDate.ToString("dd/MM/yyyy");

            return View(blog);
        }

        // Xử lý gửi bình luận cho bài viết
        [HttpPost]
        public async Task<IActionResult> AddComment(int blogId, string name, string email, string content)
        {
            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(content))
            {
                var comment = new TbBlogComment
                {
                    BlogId = blogId,
                    Name = name.Trim(),
                    Email = string.IsNullOrWhiteSpace(email) ? "reader@vinhblood.vn" : email.Trim(),
                    Content = content.Trim(),
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                _context.TbBlogComments.Add(comment);
                await _context.SaveChangesAsync();
            }

            var blog = await _context.TbBlogs.FindAsync(blogId);
            var slug = blog != null ? Function.TitleSlugGenerationAlias(blog.Title) : "bai-viet";
            return Redirect($"/blog/{slug}-{blogId}.html#comments");
        }
    }
}
