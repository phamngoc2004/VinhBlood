using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class CertificateController : Controller
    {
        private readonly VinhBloodContext _context;

        public CertificateController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Certificate hoặc /Certificate/Index
        [HttpGet]
        [Route("Certificate")]
        [Route("Certificate/Index")]
        public async Task<IActionResult> Index(string? code)
        {
            return await Verify(code);
        }

        // GET: /Certificate/Verify?code=VBD-2026-00001 hoặc mã SV, SĐT, CCCD, REG-...
        [HttpGet]
        [Route("Certificate/Verify")]
        public async Task<IActionResult> Verify(string? code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return View("Verify", null);
            }

            var trimmed = code.Trim();
            ViewBag.SearchCode = trimmed;

            // 1. Thử bóc tách ID số nếu là mã định dạng VBD-... hoặc số nguyên trực tiếp
            int donationId = 0;
            if (int.TryParse(trimmed, out int directId))
            {
                donationId = directId;
            }
            else
            {
                var parts = trimmed.Split('-');
                if (parts.Length >= 2 && int.TryParse(parts[parts.Length - 1], out int parsedId))
                {
                    donationId = parsedId;
                }
            }

            // 2. Tìm kiếm trong bảng Lượt hiến máu (tb_Donation)
            var donationQuery = _context.TbDonations
                .Include(d => d.BloodType)
                .Include(d => d.Register)
                .ThenInclude(r => r.Donor)
                .ThenInclude(dn => dn.Class)
                .ThenInclude(c => c.Department)
                .Include(d => d.Register)
                .ThenInclude(r => r.Campaign)
                .AsQueryable();

            TbDonation? donation = null;

            if (donationId > 0)
            {
                donation = await donationQuery.FirstOrDefaultAsync(d => d.DonationId == donationId);
            }

            if (donation == null)
            {
                donation = await donationQuery
                    .OrderByDescending(d => d.DonationDate)
                    .FirstOrDefaultAsync(d => 
                        (d.Register != null && d.Register.Code == trimmed) ||
                        (d.Register != null && d.Register.Donor != null && (
                            d.Register.Donor.StudentCode == trimmed ||
                            d.Register.Donor.Phone == trimmed ||
                            d.Register.Donor.CitizenId == trimmed ||
                            d.Register.Donor.Code == trimmed ||
                            d.Register.Donor.FullName == trimmed
                        ))
                    );
            }

            if (donation != null)
            {
                ViewBag.CertCode = $"VBD-{donation.DonationDate.Year}-{donation.DonationId:D5}";
                return View("Verify", donation);
            }

            // 3. Nếu chưa có lượt hiến máu chính thức, tìm kiếm trong Hồ sơ đăng ký (tb_Register)
            var register = await _context.TbRegisters
                .Include(r => r.Donor)
                .ThenInclude(d => d.BloodType)
                .Include(r => r.Donor)
                .ThenInclude(d => d.Class)
                .ThenInclude(c => c.Department)
                .Include(r => r.Campaign)
                .OrderByDescending(r => r.RegisterDate)
                .FirstOrDefaultAsync(r => 
                    r.Code == trimmed ||
                    (r.Donor != null && (
                        r.Donor.StudentCode == trimmed ||
                        r.Donor.Phone == trimmed ||
                        r.Donor.CitizenId == trimmed ||
                        r.Donor.Code == trimmed ||
                        r.Donor.FullName == trimmed
                    ))
                );

            ViewBag.Register = register;
            return View("Verify", null);
        }
    }
}

