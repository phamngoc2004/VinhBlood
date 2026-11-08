using Microsoft.AspNetCore.Mvc;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class ContactController : Controller
    {
        private readonly VinhBloodContext _context;

        public ContactController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Contact
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Contact/Create
        [HttpPost]
        public async Task<IActionResult> Create(string name, string phone, string email, string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { status = false, message = "Vui lòng nhập họ tên và nội dung liên hệ!" });
                }

                var contact = new TbContact
                {
                    FullName = name.Trim(),
                    Phone = phone?.Trim(),
                    Email = email?.Trim(),
                    Message = message.Trim(),
                    Status = "Unread",
                    IsRead = false,
                    CreatedDate = DateTime.Now
                };

                _context.TbContacts.Add(contact);
                await _context.SaveChangesAsync();

                return Json(new { status = true, message = "Gửi thông tin liên hệ thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }
    }
}

