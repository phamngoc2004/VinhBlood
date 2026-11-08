using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NotifiesController : Controller
    {
        private readonly VinhBloodContext _context;

        public NotifiesController(VinhBloodContext context)
        {
            _context = context;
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
                TempData["SuccessMessage"] = "Đã xóa bản ghi thông báo!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

