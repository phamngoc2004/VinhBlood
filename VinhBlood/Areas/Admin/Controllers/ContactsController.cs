using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactsController : Controller
    {
        private readonly VinhBloodContext _context;

        public ContactsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Contacts
        public async Task<IActionResult> Index(string? status, string? search)
        {
            var query = _context.TbContacts.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "Unread")
                    query = query.Where(c => !c.IsRead);
                else if (status == "Read")
                    query = query.Where(c => c.IsRead);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c => c.FullName.ToLower().Contains(s)
                                      || (c.Email != null && c.Email.ToLower().Contains(s))
                                      || (c.Phone != null && c.Phone.Contains(s))
                                      || (c.Subject != null && c.Subject.ToLower().Contains(s)));
            }

            var contacts = await query.OrderByDescending(c => c.CreatedDate).ToListAsync();
            ViewBag.SelectedStatus = status;
            ViewBag.Search = search;

            return View(contacts);
        }

        // GET: Admin/Contacts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var contact = await _context.TbContacts.FindAsync(id);
            if (contact == null) return NotFound();

            // Mark as read automatically when opened
            if (!contact.IsRead)
            {
                contact.IsRead = true;
                if (contact.Status == "Unread") contact.Status = "Read";
                await _context.SaveChangesAsync();
            }

            return View(contact);
        }

        // POST: Admin/Contacts/Reply/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int id, string replyContent)
        {
            var contact = await _context.TbContacts.FindAsync(id);
            if (contact != null)
            {
                contact.ReplyContent = replyContent;
                contact.RepliedDate = DateTime.Now;
                contact.Status = "Replied";
                contact.IsRead = true;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã lưu phản hồi liên hệ thành công!";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Admin/Contacts/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _context.TbContacts.FindAsync(id);
            if (contact != null)
            {
                _context.TbContacts.Remove(contact);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa tin nhắn liên hệ!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

