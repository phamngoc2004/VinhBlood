using Microsoft.AspNetCore.Mvc;
using VinhBlood.Models;

namespace VinhBlood.ViewComponents
{
    public class MenuTopViewComponent : ViewComponent
    {
        private readonly VinhBloodContext _context;

        public MenuTopViewComponent(VinhBloodContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = _context.TbMenus
                .Where(m => m.IsActive)
                .OrderBy(m => m.SortOrder)
                .ToList();

            return await Task.FromResult<IViewComponentResult>(View(items));
        }
    }
}

