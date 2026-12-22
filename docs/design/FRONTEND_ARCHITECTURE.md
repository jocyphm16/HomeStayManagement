# Kiến trúc frontend

| Mục | Nội dung |
|---|---|
| Phiên bản | 1.0 |
| Ngày | 22/12/2026 (CR-11) |

## 1. Nguyên tắc

- Giao diện dựng trên máy chủ bằng Razor (ASP.NET Core MVC). Không dùng React, Vue, Angular, không có bước build frontend.
- Bootstrap 5.3.3 là nền; diện mạo đổi qua biến và lớp CSS riêng của dự án, không sửa tệp của Bootstrap.
- Không gọi CDN lúc chạy: phông, biểu tượng, thư viện đều nằm trong `wwwroot` hoặc trong view.
- Frontend không chứa nghiệp vụ. Mọi số liệu, trạng thái, liên kết lấy từ ViewModel do Service dựng sẵn.

## 2. Thứ tự nạp

| Thứ tự | Tệp | Trang |
|---|---|---|
| 1 | `lib/bootstrap/dist/css/bootstrap.min.css` | Mọi trang |
| 2 | `css/tokens.css` | Mọi trang: biến thiết kế, phông |
| 3 | `css/components.css` | Mọi trang: đổi diện mạo thành phần Bootstrap, biển số, nhãn |
| 4 | `css/layout.css` | Mọi trang: khung, menu, thanh trên, thanh dưới |
| 5 | `@section Styles` | Riêng từng trang: `dashboard.css`, `billing.css` |
| 6 | `lib/jquery`, `lib/bootstrap/dist/js/bootstrap.bundle.min.js`, `js/site.js` | Trang có menu |
| 7 | `_ValidationScriptsPartial` (jquery-validation, unobtrusive) | Trang có form |

Trang đăng nhập, đổi mật khẩu bắt buộc, quên mật khẩu dùng nhánh không có menu của `_Layout.cshtml` (`ViewData["Plain"]` hoặc chưa đăng nhập) và chỉ nạp `site.js`.

## 3. Cấu trúc tệp

| Tệp | Vai trò |
|---|---|
| `Views/Shared/_Layout.cshtml` | Khung chung. Danh sách menu (nhóm, tên, controller, biểu tượng, có trên thanh dưới hay không) khai báo ở đầu tệp |
| `Views/Shared/_Icons.cshtml` | Logo và biểu tượng, vẽ một lần ở đầu `<body>` |
| `Views/Shared/_Alerts.cshtml` | Thông báo sau khi lưu |
| `Views/DashBoard/Index.cshtml`, `_RoomBay.cshtml` | Tổng quan và một thẻ phòng |
| `Helpers/DisplayText.cs` | Cách viết tiền, ngày, nhãn trạng thái, class biển số. View gọi qua `@using static` trong `_ViewImports.cshtml` |
| `wwwroot/js/site.js` | Hộp hỏi lại (`data-confirm`), khóa nút khi gửi form (`aria-busy`), ô lọc bảng (`data-filter`) |

## 4. Những thứ JavaScript dựa vào, không được đổi tên

`#hoi-lai`, `#hoi-lai-ten`, `#hoi-lai-noi-dung`, `[data-confirm]`, `[data-confirm-text]`, `[data-confirm-button]`, `[data-confirm-yes]`, `[data-confirm-no]`, `[data-confirmed]`, `input[data-filter]`, `[aria-busy]`, và các thuộc tính `data-show`, `data-old`, `data-new`, `data-value`, `data-use`, `data-room`, `data-previous` mà script riêng của các trang Điện nước, Lập hợp đồng, Biên bản bàn giao, Sửa chữa dùng. Bảng xếp dọc trên điện thoại dựa vào `data-label`.

## 5. Kiểm tra sau mỗi lần sửa giao diện

1. Build không lỗi.
2. Chạy lại toàn bộ kịch bản kiểm thử đầu cuối (186 mục).
3. Đo tràn ngang ở 31 trang chính tại 4 bề rộng 1280, 1100, 820, 390; so với bản trước, không được tệ hơn.
4. Chụp Tổng quan và trang vừa sửa ở 3 khổ: 1280, 820, 390.
5. Thử Tab từ đầu trang: link bỏ qua menu đứng đầu, vòng focus nhìn thấy được.
6. Đo tương phản các cặp màu mới.
