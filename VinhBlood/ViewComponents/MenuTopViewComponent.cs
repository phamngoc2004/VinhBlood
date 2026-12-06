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

            // Đảm bảo mục "Phiếu khảo sát sức khỏe" luôn tồn tại trong menu con của "Hiến máu"
            var bloodMenu = items.FirstOrDefault(m => m.ParentId == null && (m.Title.Contains("Hiến máu") || m.Title.Contains("Hien mau")));
            if (bloodMenu != null)
            {
                var surveyMenu = items.FirstOrDefault(m => m.ParentId == bloodMenu.MenuId && (m.Url.Contains("HealthDeclaration") || m.Title.Contains("khảo sát")));
                if (surveyMenu == null)
                {
                    try
                    {
                        var newMenu = new TbMenu
                        {
                            Title = "Phiếu khảo sát sức khỏe",
                            Url = "/Campaign/HealthDeclaration",
                            Icon = "bi-clipboard2-pulse",
                            ParentId = bloodMenu.MenuId,
                            SortOrder = 2,
                            Target = "_self",
                            IsActive = true,
                            CreatedDate = DateTime.Now
                        };
                        _context.TbMenus.Add(newMenu);
                        _context.SaveChanges();
                        items.Add(newMenu);
                    }
                    catch { }
                }
            }

            return await Task.FromResult<IViewComponentResult>(View(items));
        }
    }
}

