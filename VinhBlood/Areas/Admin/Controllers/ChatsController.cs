using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Areas.Admin.Models;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChatsController : Controller
    {
        private readonly VinhBloodContext _context;

        public ChatsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Admin/Chats
        public async Task<IActionResult> Index(string? conversationCode)
        {
            var allChats = await _context.TbChats
                .Include(c => c.Donor)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            var conversations = allChats
                .GroupBy(c => c.ConversationCode)
                .Select(g => new ChatConversationViewModel
                {
                    Code = g.Key,
                    LastMessage = g.FirstOrDefault(),
                    Donor = g.FirstOrDefault()?.Donor,
                    UnreadCount = g.Count(c => !c.IsRead && c.SenderType != "Admin"),
                    TotalMessages = g.Count()
                })
                .ToList();

            ViewBag.Conversations = conversations;

            string activeCode = conversationCode ?? conversations.FirstOrDefault()?.Code ?? "";
            ViewBag.ActiveCode = activeCode;

            List<TbChat> messages = new List<TbChat>();
            if (!string.IsNullOrEmpty(activeCode))
            {
                messages = await _context.TbChats
                    .Include(c => c.Donor)
                    .Where(c => c.ConversationCode == activeCode)
                    .OrderBy(c => c.CreatedDate)
                    .ToListAsync();

                // Đánh dấu đã đọc
                foreach (var m in messages.Where(m => !m.IsRead && m.SenderType != "Admin"))
                {
                    m.IsRead = true;
                }
                await _context.SaveChangesAsync();
            }

            return View(messages);
        }

        // POST: /Admin/Chats/Reply
        [HttpPost]
        public async Task<IActionResult> Reply(string conversationCode, string message)
        {
            if (!string.IsNullOrWhiteSpace(conversationCode) && !string.IsNullOrWhiteSpace(message))
            {
                var chat = new TbChat
                {
                    ConversationCode = conversationCode.Trim(),
                    SenderType = "Admin",
                    SenderName = "Ban Tổ Chức VinhBlood",
                    Message = message.Trim(),
                    ChatType = "Support",
                    IsRead = true,
                    Status = "Answered",
                    CreatedDate = DateTime.Now
                };

                _context.TbChats.Add(chat);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { conversationCode = conversationCode });
        }
    }
}

