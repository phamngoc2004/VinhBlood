using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;
using VinhBlood.Utilities;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NotifiesController : Controller
    {
        private readonly VinhBloodContext _context;
        private readonly IEmailService _emailService;
        private readonly IZaloService _zaloService;

        public NotifiesController(VinhBloodContext context, IEmailService emailService, IZaloService zaloService)
        {
            _context = context;
            _emailService = emailService;
            _zaloService = zaloService;
        }

        // GET: Admin/Notifies
        public async Task<IActionResult> Index(string? channel, string? status, string? search)
        {
            var query = _context.TbNotifies
                .Include(n => n.Donor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(channel))
            {
                query = query.Where(n => n.Channel == channel);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(n => n.Status == status);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(n => n.Title.ToLower().Contains(s)
                                      || n.Receiver.Contains(s)
                                      || n.Donor.FullName.ToLower().Contains(s));
            }

            var list = await query.OrderByDescending(n => n.CreatedDate).ToListAsync();
            ViewBag.SelectedChannel = channel;
            ViewBag.SelectedStatus = status;
            ViewBag.Search = search;

            return View(list);
        }

        // GET: Admin/Notifies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var notify = await _context.TbNotifies
                .Include(n => n.Donor)
                .FirstOrDefaultAsync(m => m.NotifyId == id);

            if (notify == null) return NotFound();

            return View(notify);
        }

        // GET: Admin/Notifies/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Donors = new SelectList(await _context.TbDonors.OrderBy(d => d.FullName).ToListAsync(), "DonorId", "FullName");
            return View();
        }

        // POST: Admin/Notifies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TbNotify notify)
        {
            if (ModelState.IsValid)
            {
                notify.CreatedDate = DateTime.Now;
                notify.SendDate = DateTime.Now;
                notify.Status = "Sent";

                // Auto-fill receiver if empty
                if (string.IsNullOrWhiteSpace(notify.Receiver))
                {
                    var donor = await _context.TbDonors.FindAsync(notify.DonorId);
                    if (donor != null)
                    {
                        notify.Receiver = notify.Channel == "Email" ? (donor.Email ?? donor.Phone) : donor.Phone;
                    }
                }

                _context.TbNotifies.Add(notify);
                await _context.SaveChangesAsync();

                // Nếu gửi qua kênh Zalo
                if (notify.Channel == "Zalo" && !string.IsNullOrWhiteSpace(notify.Receiver))
                {
                    string toPhone = notify.Receiver.Trim();
                    string title = notify.Title;
                    string content = notify.Content;

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _zaloService.SendZaloMessageAsync(toPhone, title, content);
                        }
                        catch { /* background safe */ }
                    });
                }

                // Nếu gửi qua kênh Email và có địa chỉ người nhận hợp lệ, gửi email thật
                if (notify.Channel == "Email" && !string.IsNullOrWhiteSpace(notify.Receiver) && notify.Receiver.Contains("@"))
                {
                    string toEmail = notify.Receiver.Trim();
                    string title = notify.Title;
                    string content = notify.Content;

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _emailService.SendEmailAsync(toEmail, title, content);
                        }
                        catch { /* background safe */ }
                    });
                }

                TempData["SuccessMessage"] = "Đã gửi thông báo thành công đến người hiến máu!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Donors = new SelectList(await _context.TbDonors.OrderBy(d => d.FullName).ToListAsync(), "DonorId", "FullName", notify.DonorId);
            return View(notify);
        }

        // POST: Admin/Notifies/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var notify = await _context.TbNotifies.FindAsync(id);
            if (notify != null)
            {
                _context.TbNotifies.Remove(notify);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa bản ghi thông báo";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

