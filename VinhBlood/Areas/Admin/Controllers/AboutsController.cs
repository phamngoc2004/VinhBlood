using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutsController : Controller
    {
        private readonly VinhBloodContext _context;

        public AboutsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: Admin/Abouts
        public async Task<IActionResult> Index()
        {
            var about = await _context.TbAbouts
                .Include(a => a.TbAboutFeatures.OrderBy(f => f.SortOrder))
                .FirstOrDefaultAsync();

            if (about == null)
            {
                // Create default if none exists
                about = new TbAbout
                {
                    Subtitle = "VỀ CHÚNG TÔI",
                    Title = "Phong Trào Hiến Máu Tình Nguyện Trường Đại Học Vinh",
                    Description = "Trường Đại học Vinh là một trong những đơn vị dẫn đầu phong trào hiến máu nhân đạo tại khu vực Bắc Miền Trung. Hệ thống VinhBlood ra đời nhằm số hóa quy trình đăng ký, điều phối nguồn máu và chăm sóc người hiến máu nhanh chóng, minh bạch.",
                    PartnerTitle = "Đơn vị phối hợp chuyên môn",
                    PartnerDescription = "Trung tâm Huyết học - Truyền máu Nghệ An & Đoàn TN - Hội Sinh viên ĐH Vinh.",
                    ImageUrl = "/assets/img/about-doctor.jpg",
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                _context.TbAbouts.Add(about);
                await _context.SaveChangesAsync();

                // Add 4 default features
                var features = new List<TbAboutFeature>
                {
                    new TbAboutFeature { AboutId = about.AboutId, Title = "Kết Nối Yêu Thương", Description = "Thu hút đông đảo cán bộ, giảng viên và sinh viên các khoa tham gia sôi nổi.", Icon = "bi-heart-pulse-fill", SortOrder = 1, IsActive = true, CreatedDate = DateTime.Now },
                    new TbAboutFeature { AboutId = about.AboutId, Title = "Kiểm Tra Sức Khỏe", Description = "Được xét nghiệm máu, đo huyết áp và tư vấn sức khỏe hoàn toàn miễn phí.", Icon = "bi-activity", SortOrder = 2, IsActive = true, CreatedDate = DateTime.Now },
                    new TbAboutFeature { AboutId = about.AboutId, Title = "Quà Tặng & Bồi Dưỡng", Description = "Nhận quà lưu niệm độc quyền VinhBlood, suất ăn bồi dưỡng và hỗ trợ đi lại.", Icon = "bi-gift-fill", SortOrder = 3, IsActive = true, CreatedDate = DateTime.Now },
                    new TbAboutFeature { AboutId = about.AboutId, Title = "Bồi Hoàn Máu Miễn Phí", Description = "Được bồi hoàn lượng máu đã hiến tại các bệnh viện công lập trên toàn quốc.", Icon = "bi-clock-history", SortOrder = 4, IsActive = true, CreatedDate = DateTime.Now }
                };
                _context.TbAboutFeatures.AddRange(features);
                await _context.SaveChangesAsync();

                about = await _context.TbAbouts
                    .Include(a => a.TbAboutFeatures.OrderBy(f => f.SortOrder))
                    .FirstOrDefaultAsync();
            }

            return View(about);
        }

        // GET: Admin/Abouts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var about = await _context.TbAbouts
                .Include(a => a.TbAboutFeatures.OrderBy(f => f.SortOrder))
                .FirstOrDefaultAsync(m => m.AboutId == id);

            if (about == null) return NotFound();

            ViewBag.Features = about.TbAboutFeatures.OrderBy(f => f.SortOrder).ToList();
            return View(about);
        }

        // POST: Admin/Abouts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TbAbout model, List<TbAboutFeature>? features)
        {
            if (id != model.AboutId) return NotFound();

            var existingAbout = await _context.TbAbouts
                .Include(a => a.TbAboutFeatures)
                .FirstOrDefaultAsync(a => a.AboutId == id);

            if (existingAbout == null) return NotFound();

            existingAbout.Subtitle = model.Subtitle;
            existingAbout.Title = model.Title;
            existingAbout.Description = model.Description;
            existingAbout.ImageUrl = model.ImageUrl;
            existingAbout.PartnerTitle = model.PartnerTitle;
            existingAbout.PartnerDescription = model.PartnerDescription;
            existingAbout.IsActive = model.IsActive;
            existingAbout.UpdatedDate = DateTime.Now;

            // Update feature items if provided
            if (features != null && features.Count > 0)
            {
                foreach (var f in features)
                {
                    var existingF = existingAbout.TbAboutFeatures.FirstOrDefault(x => x.FeatureId == f.FeatureId);
                    if (existingF != null)
                    {
                        existingF.Title = f.Title;
                        existingF.Description = f.Description;
                        existingF.Icon = f.Icon;
                        existingF.SortOrder = f.SortOrder;
                        existingF.IsActive = f.IsActive;
                    }
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật thông tin Về chúng tôi thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}

