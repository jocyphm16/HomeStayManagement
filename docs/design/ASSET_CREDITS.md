# Nguồn tài nguyên và giấy phép

Mọi phông, biểu tượng, hình ảnh không do dự án tự làm đều ghi ở đây. Thêm tài nguyên mới thì thêm một dòng.

| Tài nguyên | Phiên bản, nguồn | Giấy phép | Nằm ở | Ghi chú |
|---|---|---|---|---|
| Be Vietnam Pro 400, 600, 700, bộ latin và vietnamese | Gói npm `@fontsource/be-vietnam-pro` 5.3.1 (bản đóng gói của Google Fonts). Tác giả: The Be Vietnam Pro Project Authors, https://github.com/bettergui/BeVietnamPro | SIL Open Font License 1.1 | `wwwroot/fonts/be-vietnam-pro/` (6 tệp woff2, tổng 101.528 byte) | Toàn văn giấy phép: `wwwroot/fonts/be-vietnam-pro/OFL.txt`, bản sao ở `docs/design/licenses/be-vietnam-pro-OFL.txt` |
| Barlow Semi Condensed 700 | Có từ bản 1 | SIL Open Font License 1.1 | `wwwroot/fonts/barlow/` | Chỉ dùng cho biển số. `wwwroot/fonts/barlow/OFL.txt` |
| Barlow 400, 600, 700 | Có từ bản 1 | SIL Open Font License 1.1 | `wwwroot/fonts/barlow/` | Bản 2 không còn dùng, có thể xóa |
| 13 biểu tượng: house, door-open, users, file-text, wrench, zap, receipt, wallet, plug, sliders-horizontal, circle-user-round, log-out, menu | Gói npm `lucide-static` 1.95.0, https://lucide.dev | ISC (Lucide Contributors). Riêng `log-out` có nguồn từ Feather, MIT (Cole Bemis) | Chép đường vẽ vào `Views/Shared/_Icons.cshtml`, kèm thông báo bản quyền trong tệp | Toàn văn: `docs/design/licenses/lucide-LICENSE.txt` |
| Logo, favicon, biểu tượng iPhone | Dự án tự vẽ | Của dự án | `_Icons.cshtml` (symbol `logo`), `wwwroot/favicon.svg`, `wwwroot/favicon.ico`, `wwwroot/apple-touch-icon.png` | `favicon.ico` cũ (5.430 byte, biểu tượng mặc định của mẫu dự án) đã được thay; bản gốc lưu trong thư mục sao lưu |

Không có ảnh chụp nào trong bản này.

Cách lấy tệp: tải gói bằng `npm pack` trên máy làm việc, chỉ chép những tệp cần dùng vào dự án. Dự án không thêm gói npm, không thêm PackageReference, không gọi CDN lúc chạy.
