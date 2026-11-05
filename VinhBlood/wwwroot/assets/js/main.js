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

    // 5. Chatbot AI Simulator (Dựa trên bảng tb_Chat)
    const chatInput = document.getElementById('chatInput');
    const chatSendBtn = document.getElementById('chatSendBtn');
    const chatMessagesContainer = document.getElementById('chatMessages');

    const botKnowledge = [
        {
            keywords: ['điều kiện', 'tiêu chuẩn', 'ai được'],
            reply: 'Điều kiện hiến máu: Tuổi từ 18 - 60, cân nặng từ 45kg trở lên đối với nữ và 48kg đối với nam, không mắc các bệnh lây truyền qua đường máu, mang theo CCCD khi đi hiến máu bạn nhé!'
        },
        {
            keywords: ['chiến dịch', 'lịch', 'ngày nào', 'ở đâu'],
            reply: 'Chiến dịch gần nhất là "Giọt hồng Đại học Vinh" tổ chức tại Hội trường A - Trường Đại học Vinh. Bạn có thể đăng ký trực tuyến ngay ở form bên dưới trang web!'
        },
        {
            keywords: ['quà', 'lưu niệm', 'bồi dưỡng', 'tiền'],
            reply: 'Người hiến máu thành công tại VinhBlood sẽ nhận được Giấy chứng nhận hiến máu tình nguyện, gói xét nghiệm máu miễn phí và quà lưu niệm (Áo VinhBlood, bình nước giữ nhiệt hoặc túi quà sức khỏe)!'
        },
        {
            keywords: ['sinh viên', 'đại học vinh', 'điểm rèn luyện'],
            reply: 'Tham gia hiến máu tại Trường Đại học Vinh sẽ được cấp Giấy chứng nhận hiến máu tình nguyện và được cộng điểm rèn luyện theo quy chế của Nhà trường!'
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

        // Xử lý phản hồi AI
        setTimeout(() => {
            let botReply = 'Cảm ơn bạn đã liên hệ VinhBlood! Bạn vui lòng để lại số điện thoại hoặc chọn "Đăng ký hiến máu" để được hỗ trợ cụ thể nhất nhé!';
            const lowerMsg = msg.toLowerCase();
            
            for (const item of botKnowledge) {
                if (item.keywords.some(k => lowerMsg.includes(k))) {
                    botReply = item.reply;
                    break;
                }
            }

            const aiHtml = `
                <div class="d-flex gap-2 mb-3">
                    <div class="bg-danger text-white rounded-circle p-1 d-flex align-items-center justify-content-center flex-shrink-0" style="width:30px; height:30px; font-size:12px;">AI</div>
                    <div class="bg-white p-3 rounded-3 shadow-sm border" style="max-width: 80%;">
                        <p class="mb-0 small text-dark">${botReply}</p>
                    </div>
                </div>
            `;
            chatMessagesContainer.insertAdjacentHTML('beforeend', aiHtml);
            chatMessagesContainer.scrollTop = chatMessagesContainer.scrollHeight;
        }, 700);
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