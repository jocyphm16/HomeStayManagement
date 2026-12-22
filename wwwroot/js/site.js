// --- Hỏi lại trước thao tác không quay lại được ---
// Form cần hỏi lại khai báo data-confirm (câu hỏi), data-confirm-text (hậu quả), data-confirm-button (chữ trên nút).
(function () {
    const dialog = document.getElementById('hoi-lai');
    if (!dialog) return;
    let pending = null;

    document.addEventListener('submit', function (e) {
        const form = e.target;
        if (!form.dataset.confirm || form.dataset.confirmed === 'true') return;

        e.preventDefault();
        pending = { form: form, submitter: e.submitter };
        document.getElementById('hoi-lai-ten').textContent = form.dataset.confirm;
        document.getElementById('hoi-lai-noi-dung').textContent = form.dataset.confirmText || '';
        dialog.querySelector('[data-confirm-yes]').textContent = form.dataset.confirmButton || 'Tiếp tục';
        dialog.showModal();
    });
    dialog.querySelector('[data-confirm-no]').addEventListener('click', function () { dialog.close(); });
    dialog.querySelector('[data-confirm-yes]').addEventListener('click', function () {
        dialog.close();
        pending.form.dataset.confirmed = 'true';
        pending.form.requestSubmit(pending.submitter);
    });
})();

// --- Khi gửi form: khóa nút và báo đang xử lý, tránh bấm hai lần thành hai khoản thu ---
document.addEventListener('submit', function (e) {
    // Đang chờ trả lời câu hỏi lại thì form chưa được gửi
    if (e.defaultPrevented || e.target.method !== 'post') return;

    const button = e.submitter || e.target.querySelector('button[type="submit"]');
    if (!button) return;

    if (button.getAttribute('aria-busy') === 'true') {
        e.preventDefault();
        return;
    }
    button.setAttribute('aria-busy', 'true');
});

// Bấm nút Quay lại của trình duyệt: trang lấy từ bộ nhớ đệm phải bấm lại được
window.addEventListener('pageshow', function () {
    document.querySelectorAll('[aria-busy="true"]').forEach(function (button) {
        button.removeAttribute('aria-busy');
    });
    document.querySelectorAll('[data-confirmed]').forEach(function (form) { delete form.dataset.confirmed; });
});

// --- Tiện ích cho các trang ---
const NhaTro = {
    money: function (value) { return Math.round(value).toLocaleString('vi-VN') + 'đ'; },

    // Đọc số tiền người dùng gõ: "3.500.000", "3500000", "3.500.000,00"
    parseMoney: function (text) {
        const value = parseFloat(String(text).replace(/\./g, '').replace(',', '.'));
        return isNaN(value) ? 0 : value;
    },

    // Bỏ dấu để gõ "duc" vẫn tìm ra "Đức"
    plain: function (text) {
        return text.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/g, 'd');
    }
};

// --- Ô tìm kiếm lọc ngay trong bảng: data-filter="#id-cua-bang" ---
document.querySelectorAll('input[data-filter]').forEach(function (input) {
    const rows = Array.from(document.querySelectorAll(input.dataset.filter + ' tbody tr'));
    const empty = document.querySelector(input.dataset.filter + '-trong');
    input.addEventListener('input', function () {
        const words = NhaTro.plain(input.value).split(/\s+/).filter(Boolean);
        let shown = 0;
        rows.forEach(function (row) {
            const text = NhaTro.plain(row.textContent);
            const match = words.every(function (word) { return text.includes(word); });
            row.hidden = !match;
            if (match) shown++;
        });
        if (empty) empty.hidden = shown > 0;
    });
});
