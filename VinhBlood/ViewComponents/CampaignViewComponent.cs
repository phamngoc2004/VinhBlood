using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.ViewComponents
{
    public class CampaignViewComponent : ViewComponent
    {
        private readonly VinhBloodContext _context;

        public CampaignViewComponent(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int take = 3)
        {
            var query = _context.TbCampaigns
                .OrderBy(m => m.StartDate)
                .AsQueryable();

            if (take > 0)
            {
                query = query.Take(take);
            }

            var items = await query.ToListAsync();

            return View(items);
        }
    }
}
