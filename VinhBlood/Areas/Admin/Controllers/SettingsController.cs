using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VinhBlood.Models;

namespace VinhBlood.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SettingsController : Controller
    {
        private readonly VinhBloodContext _context;

        public SettingsController(VinhBloodContext context)
        {
            _context = context;
        }

        // GET: /Admin/Settings
        public async Task<IActionResult> Index()
        {
            var settings = await _context.TbSettings.OrderBy(s => s.SettingGroup).ThenBy(s => s.SettingKey).ToListAsync();

            if (!settings.Any())
            {
                // Khởi tạo các cài đặt mặc định của hệ thống
                var defaultSettings = new List<TbSetting>
                {
                    new TbSetting { SettingKey = "SchoolName", SettingValue = "Trường Đại học Vinh", SettingGroup = "General", Description = "Tên trường đại học tổ chức", IsActive = true, CreatedDate = DateTime.Now },
                    new TbSetting { SettingKey = "HospitalPartner", SettingValue = "Trung tâm Huyết học - Truyền máu, Bệnh viện Hữu nghị Đa khoa Nghệ An", SettingGroup = "Medical", Description = "Đơn vị tiếp nhận và xử lý máu", IsActive = true, CreatedDate = DateTime.Now },
                    new TbSetting { SettingKey = "Hotline", SettingValue = "0238 123 4567", SettingGroup = "General", Description = "Đường dây nóng hỗ trợ tình nguyện viên", IsActive = true, CreatedDate = DateTime.Now },
                    new TbSetting { SettingKey = "SupportEmail", SettingValue = "hienmau@vinhuni.edu.vn", SettingGroup = "General", Description = "Email tiếp nhận liên hệ", IsActive = true, CreatedDate = DateTime.Now },
                    new TbSetting { SettingKey = "TrainingPoints", SettingValue = "10", SettingGroup = "Academic", Description = "Điểm rèn luyện cộng thêm cho sinh viên ĐH Vinh (Tiêu chí 3)", IsActive = true, CreatedDate = DateTime.Now },
                    new TbSetting { SettingKey = "MinimumSafeStock", SettingValue = "10", SettingGroup = "Medical", Description = "Ngưỡng túi máu cảnh báo thiếu hụt an toàn", IsActive = true, CreatedDate = DateTime.Now },
                    new TbSetting { SettingKey = "Address", SettingValue = "182 Lê Duẩn, Bến Thủy, Thành phố Vinh, Nghệ An", SettingGroup = "General", Description = "Địa chỉ trụ sở Ban chỉ đạo", IsActive = true, CreatedDate = DateTime.Now }
                };

                _context.TbSettings.AddRange(defaultSettings);
                await _context.SaveChangesAsync();
                settings = defaultSettings;
            }

            return View(settings);
        }

        // POST: /Admin/Settings/Save
        [HttpPost]
        public async Task<IActionResult> Save(Dictionary<string, string> settings)
        {
            if (settings != null)
            {
                foreach (var item in settings)
                {
                    var record = await _context.TbSettings.FirstOrDefaultAsync(s => s.SettingKey == item.Key);
                    if (record != null)
                    {
                        record.SettingValue = item.Value;
                        record.UpdatedDate = DateTime.Now;
                    }
                }
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã cập nhật toàn bộ cấu hình hệ thống thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

