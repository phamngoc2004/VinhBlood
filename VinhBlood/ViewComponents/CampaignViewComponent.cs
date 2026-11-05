using Microsoft.AspNetCore.Mvc;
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

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = _context.TbCampaigns
                .OrderBy(m => m.StartDate)
                .ToList();

            return await Task.FromResult<IViewComponentResult>(View(items));
        }
    }
}

