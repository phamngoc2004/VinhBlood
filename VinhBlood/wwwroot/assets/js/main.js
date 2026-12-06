/**
 * VinhBlood - Cổng thông tin Hiến máu tình nguyện Trường Đại học Vinh
 * JavaScript tương tác chính
 */

document.addEventListener('DOMContentLoaded', function () {
    'use strict';

    // 1. Mobile Navigation Toggle
    const mobileNavToggleBtn = document.querySelector('.mobile-nav-toggle');
    function mobileNavToggle() {
        document.querySelector('body').classList.toggle('mobile-nav-active');
        mobileNavToggleBtn.classList.toggle('bi-list');
        mobileNavToggleBtn.classList.toggle('bi-x');
    }
    if (mobileNavToggleBtn) {
        mobileNavToggleBtn.addEventListener('click', mobileNavToggle);
    }

    // Đóng mobile nav & đóng dropdown khi click vào menu item con
    document.querySelectorAll('.vb-navmenu a:not(.dropdown-toggle), .vb-navmenu .dropdown-item').forEach(navmenu => {
        navmenu.addEventListener('click', () => {
            if (document.querySelector('.mobile-nav-active')) {
                mobileNavToggle();
            }
            // Đóng dropdown Hiến máu sau khi chọn
            document.querySelectorAll('.vb-navmenu .dropdown-toggle').forEach(toggle => {
                if (typeof bootstrap !== 'undefined') {
                    const bsDropdown = bootstrap.Dropdown.getInstance(toggle);
                    if (bsDropdown) {
                        bsDropdown.hide();
                    }
                }
            });
        });
    });

    // 2. Click Menu chuyển màu đỏ & Tự động active khi cuộn trang
    const navLinks = document.querySelectorAll('.vb-navmenu a');
    const sections = document.querySelectorAll('section[id]');

    const sectionRouteMap = {
        'about': ['/home/about', '#about'],
        'campaigns': ['/campaign', '#campaigns'],
        'blood-stock': ['/bloodstock', '#blood-stock'],
        'process': ['/blooddonation/process', '#process'],
        'gifts': ['/blooddonation/gifts', '#gifts'],
        'blog': ['/blog', '#blog'],
        'contact': ['/home/contact', '#contact']
    };

    // Khi CLICK trực tiếp vào bất kỳ mục menu nào:
    navLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            const href = (this.getAttribute('href') || '').toLowerCase();
            
            // Xóa active khỏi tất cả
            navLinks.forEach(l => l.classList.remove('active'));
            document.querySelectorAll('.vb-navmenu .dropdown').forEach(d => d.classList.remove('active'));
            
            // Kích hoạt màu đỏ cho mục vừa nhấn
            this.classList.add('active');

            // Nếu là mục con trong dropdown:
            const parentDropdown = this.closest('.dropdown');
            if (parentDropdown) {
                parentDropdown.classList.add('active');
                const toggle = parentDropdown.querySelector('.dropdown-toggle');
                if (toggle) toggle.classList.add('active');
            }

            // Nếu ở trang chủ, hỗ trợ cuộn êm đến section tương ứng
            if (window.location.pathname === '/' || window.location.pathname === '/Home/Index' || window.location.pathname === '') {
                for (const [secId, routes] of Object.entries(sectionRouteMap)) {
                    if (routes.includes(href)) {
                        const targetSection = document.getElementById(secId);
                        if (targetSection) {
                            e.preventDefault();
                            targetSection.scrollIntoView({ behavior: 'smooth', block: 'start' });
                            break;
                        }
                    }
                }
            }
        });
    });

    // Tự động chuyển màu đỏ khi cuộn tới các phần trên trang
    function scrollActive() {
        const scrollY = window.scrollY;
        let foundActive = false;

        sections.forEach(current => {
            const sectionHeight = current.offsetHeight;
            const sectionTop = current.offsetTop - 140;
            const sectionId = current.getAttribute('id');
            
            if (scrollY > sectionTop && scrollY <= sectionTop + sectionHeight) {
                foundActive = true;
                const routes = sectionRouteMap[sectionId] || ['#' + sectionId];

                navLinks.forEach(link => {
                    const href = (link.getAttribute('href') || '').toLowerCase();
                    if (routes.includes(href)) {
                        navLinks.forEach(l => l.classList.remove('active'));
                        link.classList.add('active');

                        const parentDropdown = link.closest('.dropdown');
                        if (parentDropdown) {
                            const toggle = parentDropdown.querySelector('.dropdown-toggle');
                            if (toggle) toggle.classList.add('active');
                        }
                    }
                });
            }
        });

        // Nếu ở đỉnh trang (scrollY < 100), active mục Trang chủ
        if (scrollY < 100 && !foundActive) {
            navLinks.forEach(link => {
                const href = (link.getAttribute('href') || '').toLowerCase();
                if (href === '/' || href === '/home' || href === '#') {
                    link.classList.add('active');
                } else {
                    link.classList.remove('active');
                }
            });
        }
    }
    window.addEventListener('scroll', scrollActive);

    // 3. Scroll Top Button
    const scrollTop = document.querySelector('#scroll-top');
    if (scrollTop) {
        const toggleScrollTop = () => {
            window.scrollY > 300 ? scrollTop.classList.add('active') : scrollTop.classList.remove('active');
        };
        window.addEventListener('load', toggleScrollTop);
        document.addEventListener('scroll', toggleScrollTop);
        scrollTop.addEventListener('click', (e) => {
            e.preventDefault();
            window.scrollTo({
                top: 0,
                behavior: 'smooth'
            });
        });
    }

    // 4. Preloader
    const preloader = document.querySelector('#preloader');
    if (preloader) {
        window.addEventListener('load', () => {
            preloader.remove();
        });
    }

    // 5. Chatbot AI Simulator (VinhBlood AI Assistant - Chuyên gia Tư vấn Hiến máu)
    const chatInput = document.getElementById('chatInput');
    const chatSendBtn = document.getElementById('chatSendBtn');
    const chatMessagesContainer = document.getElementById('chatMessages');

    // Hàm chuẩn hóa chuỗi tiếng Việt (chuyển chữ thường, bỏ dấu và sửa lỗi chính tả phổ biến)
    function normalizeQuery(str) {
        if (!str) return '';
        let s = str.toLowerCase();
        // Sửa các lỗi chính tả phổ biến của sinh viên
        s = s.replace(/viên gan/g, 'viêm gan')
             .replace(/vieng gan/g, 'viêm gan')
             .replace(/vien gan/g, 'viem gan')
             .replace(/drl/g, 'điểm rèn luyện')
             .replace(/gcn/g, 'giấy chứng nhận')
             .replace(/kbm/g, 'khám sàng lọc');

        // Bỏ dấu tiếng Việt để so khớp linh hoạt cả có dấu lẫn không dấu
        const noAccent = s.normalize('NFD')
                          .replace(/[\u0300-\u036f]/g, '')
                          .replace(/[đĐ]/g, 'd')
                          .replace(/[^a-z0-9\s]/g, ' ')
                          .replace(/\s+/g, ' ')
                          .trim();

        return { original: s, noAccent: noAccent };
    }

    // Hàm gửi câu hỏi nhanh từ các nút gợi ý
    window.quickAsk = function(question) {
        if (!chatInput) return;
        chatInput.value = question;
        sendChatMessage();
    };

    // Kho tri thức y tế và giải đáp hiến máu thông minh VinhBlood AI
    const botKnowledge = [
        // 1. VIÊM GAN (Viêm gan B, C, A, HBsAg, HCV, men gan, "viên gan")
        {
            keywords: ['viem gan', 'vien gan', 'hbsag', 'hcv', 'men gan', 'gan b', 'gan c', 'gan a', 'nhiem viem gan'],
            reply: `❌ <strong>Người đang nhiễm Viêm gan B hoặc Viêm gan C KHÔNG ĐƯỢC PHÉP hiến máu</strong> (tạm hoãn vĩnh viễn), vì virus viêm gan B và C lây truyền trực tiếp qua đường máu, gây nguy hiểm cho người nhận máu.<br><br>
💡 <strong>Các trường hợp lưu ý khác:</strong><br>
• <strong>Đã tiêm phòng vắc-xin Viêm gan B:</strong> Bạn vẫn được hiến máu bình thường sau <strong>14 ngày</strong> (khi cơ thể khỏe mạnh, không có phản ứng sốt).<br>
• <strong>Từng mắc Viêm gan A:</strong> Nếu đã điều trị khỏi hoàn toàn sau <strong>6 - 12 tháng</strong> và men gan ổn định, bạn có thể được Bác sĩ xem xét cho hiến máu.<br>
• Tại bàn khám sàng lọc VinhBlood, Bác sĩ sẽ <strong>xét nghiệm test nhanh HBsAg miễn phí</strong> cho bạn trước khi lấy máu.`,
            suggestions: ['Điều kiện hiến máu là gì?', 'Xăm hình có được hiến máu không?', 'Hiến máu được xét nghiệm những gì?']
        },
        // 2. XĂM HÌNH, XỎ KHUYÊN
        {
            keywords: ['xam', 'hinh xam', 'xo khuyen', 'khuyen tai', 'bam lo', 'xo mui'],
            reply: `🎨 Người có <strong>hình xăm hoặc xỏ khuyên tai/mũi</strong> vẫn được hiến máu bình thường nếu thời gian xăm/xỏ khuyên đã <strong>qua ít nhất 6 tháng</strong> tính đến ngày hiến máu.<br><br>
Vết xăm hoặc xỏ khuyên cần đã lành lặn hoàn toàn, không có biểu hiện viêm nhiễm sưng tấy bạn nhé!`,
            suggestions: ['Bị viêm gan có hiến máu được không?', 'Uống kháng sinh có hiến được không?', 'Khoảng cách giữa 2 lần hiến máu?']
        },
        // 3. THUỐC KHÁNG SINH, CẢM CÚM, SỐT, ĐAU HỌNG
        {
            keywords: ['khang sinh', 'cam cum', 'sot', 'uong thuoc', 'dau hong', 'viem hong', 'ho', 'dau dau', 'om'],
            reply: `💊 <strong>Nếu bạn đang bị cảm sốt hoặc đang uống thuốc kháng sinh:</strong> Bạn cần <strong>tạm hoãn hiến máu ít nhất 7 ngày</strong> sau khi ngừng thuốc hoàn toàn và sức khỏe đã bình phục 100%.<br><br>
Tuyệt đối không nên hiến máu khi cơ thể đang mệt mỏi hoặc chưa dứt bệnh để đảm bảo an toàn cho bạn.`,
            suggestions: ['Nên ăn uống gì trước khi hiến?', 'Cân nặng bao nhiêu thì được hiến?', 'Quyền lợi sinh viên ĐH Vinh?']
        },
        // 4. KINH NGUYỆT, MANG THAI, CHO CON BÚ
        {
            keywords: ['kinh nguyet', 'den thang', 'mang thai', 'co bau', 'cho con bu', 'nuoi con', 'sinh de'],
            reply: `🌸 <strong>Lưu ý dành cho các bạn nữ:</strong><br>
• <strong>Chu kỳ kinh nguyệt:</strong> Bạn nên đi hiến máu sau khi đã sạch kinh ít nhất <strong>3 - 5 ngày</strong> để đảm bảo lượng huyết sắc tố và thể lực tốt nhất.<br>
• <strong>Phụ nữ mang thai hoặc đang nuôi con bú (< 12 tháng):</strong> Không được hiến máu để bảo vệ sức khỏe cho cả mẹ và bé.`,
            suggestions: ['Điều kiện hiến máu là gì?', 'Hiến máu có bị giảm cân không?', 'Đăng ký hiến máu ở đâu?']
        },
        // 5. CẬN THỊ, ĐEO KÍNH
        {
            keywords: ['can thi', 'can nang', 'deo kinh', 'mat can', 'can'],
            reply: `👓 <strong>Người bị cận thị hoàn toàn CÓ THỂ hiến máu bình thường</strong> nếu độ cận dưới 6 đi-ốp (6 độ).<br><br>
Trường hợp bạn cận nặng trên 6 độ kèm theo các bệnh lý thoái hóa võng mạc thì nên hỏi ý kiến Bác sĩ tại bàn khám sàng lọc trước khi tham gia nhé!`,
            suggestions: ['Huyết áp bao nhiêu thì được hiến?', 'Người có hình xăm có được hiến không?', 'Đăng ký hiến máu trực tuyến']
        },
        // 6. CÂN NẶNG, HUYẾT ÁP, CHIỀU CAO, NHỊP TIM
        {
            keywords: ['can nang', 'bao nhieu kg', 'huyet ap', 'nhip tim', 'chieu cao', 'the luc'],
            reply: `⚖️ <strong>Tiêu chuẩn thể lực khi tham gia hiến máu:</strong><br>
• <strong>Cân nặng:</strong> Nữ từ <strong>45 kg</strong> trở lên, Nam từ <strong>45 kg</strong> trở lên (khuyến nghị từ 48 kg).<br>
• <strong>Huyết áp:</strong> Huyết áp tâm thu từ 100 - 140 mmHg, tâm trương từ 60 - 90 mmHg.<br>
• <strong>Nhịp tim:</strong> Đều, từ 60 - 90 lần/phút.<br>
• Tại buổi hiến máu, Bác sĩ VinhBlood sẽ trực tiếp đo huyết áp, nghe tim phổi và kiểm tra thể lực cho bạn.`,
            suggestions: ['Nên ăn gì trước khi hiến máu?', 'Hiến máu có đau không?', 'Khoảng cách giữa 2 lần hiến máu?']
        },
        // 7. RƯỢU BIA, THỨC KHUYA, CHẤT KÍCH THÍCH
        {
            keywords: ['ruou', 'bia', 'thuc khuya', 'say', 'ca phe', 'thuoc la', 'ngu it'],
            reply: `🍺 <strong>Lưu ý về sinh hoạt trước khi hiến máu:</strong><br>
• <strong>TUYỆT ĐỐI KHÔNG</strong> uống rượu, bia, đồ uống có cồn trước và trong ngày hiến máu.<br>
• <strong>Đêm trước ngày hiến:</strong> Cần ngủ đủ giấc (ít nhất 6 tiếng), <strong>KHÔNG thức khuya</strong>.<br>
• Hạn chế uống cà phê đậm đặc hoặc hút thuốc lá sát giờ lấy máu bạn nhé!`,
            suggestions: ['Ăn sáng gì trước khi hiến máu?', 'Quyền lợi sinh viên ĐH Vinh?', 'Đăng ký tham gia ngay']
        },
        // 8. ĂN UỐNG TRƯỚC VÀ SAU KHI HIẾN
        {
            keywords: ['an gi', 'uong gi', 'an sang', 'nhin an', 'kieng an', 'uong sua', 'an uong'],
            reply: `🍞 <strong>Chế độ ăn uống khoa học khi đi hiến máu:</strong><br>
• <strong>TRƯỚC KHI HIẾN:</strong> <strong>BẮT BUỘC ĂN NHẸ</strong> (bánh mì, xôi nhẹ, cháo, bánh bao...), <strong>UỐNG NHIỀU NƯỚC</strong> (khoảng 300 - 500ml nước lọc hoặc trà đường). <strong>KHÔNG</strong> uống sữa, nước ngọt có ga và KHÔNG ăn đồ nhiều dầu mỡ.<br>
• <strong>SAU KHI HIẾN:</strong> Uống ngay nước đường ấm/trà đường, ngồi nghỉ tại chỗ 10 - 15 phút, ăn nhẹ đồ bồi dưỡng của BTC và giữ ấm cơ thể.`,
            suggestions: ['Hiến máu xong nhận quà gì?', 'Điểm rèn luyện sinh viên?', 'Chiến dịch sắp tới ở đâu?']
        },
        // 9. KHOẢNG CÁCH GIỮA 2 LẦN HIẾN MÁU
        {
            keywords: ['khoang cach', 'bao lau', 'may thang', 'lien tiep', 'lan 2', 'may tuan'],
            reply: `⏱️ <strong>Khoảng cách tối thiểu giữa 2 lần hiến máu toàn phần là 12 tuần (84 ngày)</strong> đối với cả nam và nữ.<br><br>
Khoảng thời gian này giúp tủy xương tái tạo đầy đủ lượng hồng cầu và phục hồi lượng sắt dự trữ trong cơ thể bạn.`,
            suggestions: ['Người bị viêm gan có hiến được không?', 'Hiến máu có mập lên không?', 'Đăng ký hiến máu']
        },
        // 10. XÉT NGHIỆM MÁU & BIẾT NHÓM MÁU
        {
            keywords: ['nhom mau', 'xet nghiem', 'co biet nhom mau', 'test mau', 'hiv', 'giang mai', 'sot ret'],
            reply: `🩸 <strong>Khi tham gia hiến máu, bạn được XÉT NGHIỆM MIỄN PHÍ:</strong><br>
1. Định danh chính xác <strong>Nhóm máu hệ ABO và Rh</strong>.<br>
2. Sàng lọc 5 bệnh truyền nhiễm: <strong>HIV, Viêm gan B (HBsAg), Viêm gan C (HCV), Giang mai, Sốt rét</strong>.<br>
3. Đo chỉ số lượng huyết sắc tố (Hb). Kết quả nhóm máu và chứng nhận điện tử sẽ được cập nhật bảo mật trên hệ thống VinhBlood cho bạn tra cứu!`,
            suggestions: ['Bị viêm gan có hiến máu được không?', 'Quyền lợi sinh viên ĐH Vinh?', 'Điều kiện hiến máu là gì?']
        },
        // 11. ĐIỂM RÈN LUYỆN & QUYỀN LỢI SINH VIÊN
        {
            keywords: ['diem ren luyen', 'drl', 'cong diem', 'quyen loi', 'chung nhan', 'qua', 'boi duong', 'tien', 'gcn'],
            reply: `🎓 <strong>Quyền lợi của Sinh viên Trường Đại học Vinh khi hiến máu:</strong><br>
• Được <strong>cộng +10 điểm rèn luyện</strong> học kỳ (Tiêu chí 3: Ý thức tham gia hoạt động tình nguyện, vì cộng đồng).<br>
• Nhận <strong>Giấy chứng nhận hiến máu tình nguyện</strong> cấp bởi Hội Chữ thập đỏ / Bệnh viện.<br>
• Nhận suất quà lưu niệm độc quyền (Áo thun VinhBlood, bình nước giữ nhiệt hoặc túi quà dinh dưỡng) + tiền hỗ trợ đi lại theo quy định.<br>
• Được bồi hoàn lại lượng máu tương đương miễn phí nếu chẳng may cần truyền máu tại các bệnh viện công lập trên toàn quốc.`,
            suggestions: ['Đăng ký hiến máu ở đâu?', 'Chiến dịch sắp tới ở đâu?', 'Điều kiện hiến máu?']
        },
        // 12. ĐĂNG KÝ HIẾN MÁU & ĐỊA ĐIỂM
        {
            keywords: ['dang ky', 'o dau', 'dia diem', 'form', 'link', 'chien dich', 'lich', 'ngay nao', 'hoi truong'],
            reply: `📍 <strong>Cách đăng ký tham gia hiến máu tại ĐH Vinh:</strong><br>
Bạn có thể cuộn xuống mục <strong>"Đăng Ký Hiến Máu Trực Tuyến"</strong> ngay trên trang chủ VinhBlood, điền thông tin và chọn khung giờ mong muốn.<br><br>
Sau khi đăng ký, hệ thống sẽ gửi mã xác nhận đến bạn. Ngày hội hiến máu thường diễn ra tại <strong>Hội trường A / Trạm Y tế - Trường Đại học Vinh</strong>.`,
            suggestions: ['Điều kiện hiến máu là gì?', 'Ăn gì trước khi đi hiến?', 'Quyền lợi sinh viên ĐH Vinh?']
        },
        // 13. HIẾN MÁU CÓ HẠI SỨC KHỎE / MẬP LÊN / ĐAU KHÔNG
        {
            keywords: ['anh huong', 'hai suc khoe', 'map len', 'tang can', 'giam can', 'dau khong', 'so dau'],
            reply: `💖 <strong>Hiến máu hoàn toàn KHÔNG gây hại cho sức khỏe:</strong><br>
Lượng máu hiến (khoảng 350ml) chỉ chiếm khoảng 1/10 tổng lượng máu trong cơ thể. Sau khi hiến, tủy xương được kích thích sản sinh dòng hồng cầu mới tươi trẻ hơn, thúc đẩy quá trình lưu thông khí huyết.<br><br>
Kim lấy máu chuyên dụng rất êm và đội ngũ y bác sĩ tay nghề cao nên chỉ hơi nhói nhẹ như kiến cắn trong vài giây thôi bạn nhé!`,
            suggestions: ['Khoảng cách giữa 2 lần hiến máu?', 'Nên ăn gì sau khi hiến máu?', 'Đăng ký hiến máu ngay']
        },
        // 14. TIÊU CHUẨN / ĐIỀU KIỆN CHUNG
        {
            keywords: ['dieu kien', 'tieu chuan', 'ai duoc', 'can nhung gi', 'mang theo gi'],
            reply: `📋 <strong>Điều kiện cơ bản để tham gia hiến máu:</strong><br>
• Độ tuổi: Từ <strong>18 - 60 tuổi</strong>.<br>
• Cân nặng: Nữ từ 45kg, Nam từ 45kg trở lên.<br>
• Không mắc các bệnh lây truyền qua đường máu (HIV, Viêm gan B, Viêm gan C, Giang mai...).<br>
• Mang theo <strong>CCCD gắn chip</strong> hoặc thẻ Sinh viên Đại học Vinh khi đến tham gia.`,
            suggestions: ['Bị viêm gan có hiến được không?', 'Xăm hình có hiến được không?', 'Quyền lợi sinh viên?']
        },
        // 15. LỜI CHÀO HỎI
        {
            keywords: ['xin chao', 'chao', 'hi', 'hello', 'alo', 'ad oi', 'bot oi', 'chao ban'],
            reply: `👋 Xin chào bạn! Mình là <strong>VinhBlood AI Assistant</strong> - Trợ lý y tế hiến máu của Trường Đại học Vinh.<br><br>
Bạn đang cần hỗ trợ thông tin gì về điều kiện sức khỏe, nhóm máu hay quyền lợi sinh viên cứ nhắn cho mình nhé!`,
            suggestions: ['Người bị viêm gan có hiến được không?', 'Điều kiện hiến máu là gì?', 'Sinh viên được cộng điểm rèn luyện không?']
        }
    ];

    function sendChatMessage() {
        if (!chatInput) return;
        const msg = chatInput.value.trim();
        if (msg === '') return;

        // Render tin nhắn của User
        const userHtml = `
            <div class="d-flex justify-content-end mb-3">
                <div class="bg-danger text-white p-3 rounded-3 shadow-sm" style="max-width: 80%;">
                    <p class="mb-0 small">${escapeHtml(msg)}</p>
                </div>
            </div>
        `;
        chatMessagesContainer.insertAdjacentHTML('beforeend', userHtml);
        chatInput.value = '';
        chatMessagesContainer.scrollTop = chatMessagesContainer.scrollHeight;

        // Hiển thị hiệu ứng "AI đang soạn tin..."
        const typingId = 'typing-' + Date.now();
        const typingHtml = `
            <div class="d-flex gap-2 mb-3" id="${typingId}">
                <div class="bg-danger text-white rounded-circle p-1 d-flex align-items-center justify-content-center flex-shrink-0" style="width:30px; height:30px; font-size:12px;">AI</div>
                <div class="bg-white p-3 rounded-3 shadow-sm border" style="max-width: 80%;">
                    <small class="text-muted"><i class="bi bi-three-dots"></i> VinhBlood AI đang suy nghĩ...</small>
                </div>
            </div>
        `;
        chatMessagesContainer.insertAdjacentHTML('beforeend', typingHtml);
        chatMessagesContainer.scrollTop = chatMessagesContainer.scrollHeight;

        // Xử lý phản hồi AI sau 400ms
        setTimeout(() => {
            const typingEl = document.getElementById(typingId);
            if (typingEl) typingEl.remove();

            let matchedKnowledge = null;
            const norm = normalizeQuery(msg);

            for (const item of botKnowledge) {
                // Kiểm tra cả chuỗi gốc và chuỗi không dấu
                const isMatch = item.keywords.some(k => {
                    const normK = normalizeQuery(k).noAccent;
                    return norm.original.includes(k) || norm.noAccent.includes(normK);
                });
                if (isMatch) {
                    matchedKnowledge = item;
                    break;
                }
            }

            let botReply = '';
            let pillsHtml = '';

            if (matchedKnowledge) {
                botReply = matchedKnowledge.reply;
                if (matchedKnowledge.suggestions && matchedKnowledge.suggestions.length > 0) {
                    pillsHtml = '<div class="d-flex flex-wrap gap-1 mt-2 pt-2 border-top">' +
                        matchedKnowledge.suggestions.map(s => 
                            `<span class="badge bg-light text-danger border cursor-pointer" onclick="quickAsk('${escapeHtml(s)}')">${escapeHtml(s)}</span>`
                        ).join('') +
                    '</div>';
                }
            } else {
                botReply = `Cảm ơn bạn đã nhắn tin cho VinhBlood AI! Câu hỏi của bạn rất hữu ích. Hiện tại mình chuyên hỗ trợ tư vấn về <strong>điều kiện hiến máu, bệnh lý (viêm gan, xăm hình, kháng sinh...), nhóm máu, chế độ ăn uống và điểm rèn luyện sinh viên</strong>.<br><br>
Nếu bạn cần hỗ trợ trường hợp y tế đặc biệt, vui lòng để lại số điện thoại hoặc chọn "Đăng ký hiến máu" để Bác sĩ VinhBlood tư vấn trực tiếp cho bạn nhé!`;
                pillsHtml = `<div class="d-flex flex-wrap gap-1 mt-2 pt-2 border-top">
                    <span class="badge bg-light text-danger border cursor-pointer" onclick="quickAsk('Người bị viêm gan có hiến máu được không?')">Bị viêm gan?</span>
                    <span class="badge bg-light text-danger border cursor-pointer" onclick="quickAsk('Điều kiện hiến máu là gì?')">Điều kiện hiến máu?</span>
                    <span class="badge bg-light text-danger border cursor-pointer" onclick="quickAsk('Xăm hình có được hiến máu không?')">Xăm hình?</span>
                    <span class="badge bg-light text-danger border cursor-pointer" onclick="quickAsk('Quyền lợi điểm rèn luyện?')">Điểm rèn luyện?</span>
                </div>`;
            }

            const aiHtml = `
                <div class="d-flex gap-2 mb-3">
                    <div class="bg-danger text-white rounded-circle p-1 d-flex align-items-center justify-content-center flex-shrink-0" style="width:30px; height:30px; font-size:12px;">AI</div>
                    <div class="bg-white p-3 rounded-3 shadow-sm border" style="max-width: 82%;">
                        <div class="mb-0 small text-dark lh-base">${botReply}</div>
                        ${pillsHtml}
                    </div>
                </div>
            `;
            chatMessagesContainer.insertAdjacentHTML('beforeend', aiHtml);
            chatMessagesContainer.scrollTop = chatMessagesContainer.scrollHeight;
        }, 450);
    }

    if (chatSendBtn && chatInput) {
        chatSendBtn.addEventListener('click', sendChatMessage);
        chatInput.addEventListener('keypress', function (e) {
            if (e.key === 'Enter') {
                sendChatMessage();
            }
        });
    }

    // Helper: Escape HTML
    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    // 6. Xử lý Form Đăng ký hiến máu mẫu
    const regForm = document.getElementById('bloodDonationForm');
    if (regForm) {
        regForm.addEventListener('submit', function (e) {
            e.preventDefault();
            const fullName = document.getElementById('regFullName')?.value || '';
            const phone = document.getElementById('regPhone')?.value || '';
            const campaign = document.getElementById('regCampaign')?.options[document.getElementById('regCampaign')?.selectedIndex]?.text || '';
            
            const modalBody = document.getElementById('regSuccessBody');
            if (modalBody) {
                modalBody.innerHTML = `
                    <div class="text-center py-3">
                        <div class="text-success mb-3" style="font-size: 3.5rem;">
                            <i class="bi bi-check-circle-fill"></i>
                        </div>
                        <h4 class="fw-bold text-dark mb-2">Đăng Ký Thành Công!</h4>
                        <p class="text-muted small mb-3">
                            Chúc mừng bạn <strong>${escapeHtml(fullName)}</strong> đã đăng ký tham gia chiến dịch <strong>${escapeHtml(campaign)}</strong>.
                        </p>
                        <div class="alert alert-danger text-start small mb-0">
                            <i class="bi bi-info-circle-fill me-1"></i> Mã hồ sơ đăng ký đã gửi đến số điện thoại <strong>${escapeHtml(phone)}</strong>. Vui lòng mang CCCD và ăn nhẹ trước khi đến điểm hiến máu!
                        </div>
                    </div>
                `;
                const successModal = new bootstrap.Modal(document.getElementById('regSuccessModal'));
                successModal.show();
                regForm.reset();
            }
        });
    }

    // 7. Tab chuyển đổi đối tượng: Sinh viên ĐH Vinh vs Người ngoài trường
    const donorTypeSelect = document.getElementById('donorTypeSelect');
    const studentFields = document.querySelectorAll('.student-only-field');
    if (donorTypeSelect) {
        donorTypeSelect.addEventListener('change', function () {
            if (this.value === 'Student') {
                studentFields.forEach(el => el.classList.remove('d-none'));
            } else {
                studentFields.forEach(el => el.classList.add('d-none'));
            }
        });
    }
});