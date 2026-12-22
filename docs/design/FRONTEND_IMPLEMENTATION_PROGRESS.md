# Tiến độ nâng cấp giao diện

| Giai đoạn | Trạng thái | Ngày | Ghi chú |
|---|---|---|---|
| 1. Đánh giá hiện trạng | Xong | 22/12/2026 | `UI_UX_AUDIT.md` |
| 2. Ba hướng thiết kế | Xong | 22/12/2026 | `DESIGN_DIRECTION.md`. Anh chọn Hướng 2 lúc 21:06 |
| 3. Hệ thiết kế | Xong | 22/12/2026 | `DESIGN_SYSTEM.md` bản 2, `BRAND_GUIDELINES.md`, `COMPONENT_LIBRARY.md`, `ASSET_CREDITS.md`, `FRONTEND_ARCHITECTURE.md`. Phông Be Vietnam Pro, biểu tượng Lucide, logo, favicon |
| 4. Khung chung | Xong | 22/12/2026 | Menu chia 4 nhóm có biểu tượng, thanh trên (ngày, tài khoản, đăng xuất), thanh dưới có biểu tượng |
| 5. Tổng quan mẫu | Xong, **chờ duyệt** | 22/12/2026 | Thẻ phòng, Cần làm, Tiền tháng, Thời hạn hợp đồng. Chỉ dùng dữ liệu `DashboardViewModel` đang có |
| 6. Các module | Chưa bắt đầu | | |
| 7. Rà soát | Chưa bắt đầu | | |

## Tệp đã sửa ở giai đoạn 3 đến 5

| Tệp | Thay đổi |
|---|---|
| `wwwroot/css/tokens.css` | Phông Be Vietnam Pro; cỡ chữ 13 đến 28; bo góc 8 và 12; menu 220px; thanh trên 60px; màu giữ nguyên |
| `wwwroot/css/components.css` | Nhãn bo 4px; `table-scroll` có `position: relative`; `table-wide` chữ 14 và lề ô 8; dưới 1100px lề ô bảng 12 |
| `wwwroot/css/layout.css` | Viết lại phần khung: menu nhóm, thanh trên, thanh dưới có biểu tượng |
| `wwwroot/css/dashboard.css` | Viết lại theo thẻ phòng |
| `Views/Shared/_Layout.cshtml` | Menu nhóm, thanh trên, favicon, tải trước phông |
| `Views/Shared/_Icons.cshtml` | Mới: logo và 13 biểu tượng |
| `Views/DashBoard/Index.cshtml`, `_RoomBay.cshtml` | Bố cục mới, cùng dữ liệu, cùng liên kết |
| `wwwroot/fonts/be-vietnam-pro/` | Mới: 6 tệp woff2 và OFL.txt |
| `wwwroot/favicon.ico` | Thay biểu tượng mặc định bằng logo |
| `wwwroot/favicon.svg`, `wwwroot/apple-touch-icon.png` | Mới |

Không sửa Controller, Service, Repository, Model, DbContext, migration, `site.js`.

## Kết quả kiểm tra ngày 22/12/2026

| Kiểm tra | Kết quả |
|---|---|
| Build | Không lỗi. Chỉ còn cảnh báo MVC1004 có từ trước |
| Kịch bản kiểm thử đầu cuối | 186 trên 186 mục đạt |
| Tràn ngang, 31 trang × 4 bề rộng, so với bản trước | Ở 1280: không trang nào tệ hơn (lập hóa đơn còn cuộn 4px trong khung bảng, bản trước 6px). Ở 1100 và 820: bảng hóa đơn vẫn cuộn ngang trong khung như bản trước, chênh tối đa 19px; hết lỗi cả trang bị kéo ngang ở trang Hóa đơn (bản trước có). Ở 390: không trang nào tràn |
| Thanh dưới trên điện thoại | Cuộn tới cuối trang Tổng quan trên khung 390 × 844: nội dung cuối không bị che. UX-04 trong `UI_UX_AUDIT.md` là do cách chụp toàn trang |
| Bàn phím | Tab đầu tiên là "Đến nội dung chính", sau đó logo rồi các mục menu theo nhóm; vòng focus thấy rõ |
| Tương phản | Cặp thấp nhất 5,93 (tên nhóm menu trên nền menu) |
| Lỗi JavaScript trên trình duyệt | Không có |
| Chưa kiểm tra | Điện thoại thật, Safari, tốc độ tải trên Render |
