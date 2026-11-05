using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Controllers
{
    public class CampaignController : Controller
    {
        private readonly VinhBloodContext _context;

        public CampaignController(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var campaigns = await _context.TbCampaigns
                .OrderBy(c => c.StartDate)
                .ToListAsync();

            return View(campaigns);
        }
    }
}

