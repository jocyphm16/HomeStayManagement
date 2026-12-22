# Nhận diện thương hiệu

| Mục | Nội dung |
|---|---|
| Phiên bản | 1.0 |
| Ngày | 22/12/2026 (CR-11) |
| Áp dụng | Giao diện web, favicon, biểu tượng khi lưu ra màn hình điện thoại |

## 1. Tên

"Quản lý nhà trọ". Viết thường trừ chữ đầu, không viết tắt, không thêm khẩu hiệu.

## 2. Logo

Logo là **một tấm biển số nhà men xanh, viền trắng bên trong, có mái nhà ở giữa**. Nó nối thẳng với dấu hiệu riêng của ứng dụng là biển số phòng.

| Dạng | Tệp | Kích thước | Dùng ở |
|---|---|---|---|
| Biển ngang | `<symbol id="logo">` trong `Views/Shared/_Icons.cshtml` | khung 34 × 26 | Đầu menu trái, thanh trên trên điện thoại |
| Biển vuông | `wwwroot/favicon.svg` | khung 32 × 32 | Tab trình duyệt (trình duyệt mới) |
| Biển vuông, ảnh | `wwwroot/favicon.ico` | 16, 32, 48 | Tab trình duyệt (trình duyệt cũ) |
| Biển vuông, không bo góc | `wwwroot/apple-touch-icon.png` | 180 × 180 | Khi lưu trang ra màn hình iPhone, iPad |

Quy tắc:

- Logo luôn đứng cạnh chữ "Quản lý nhà trọ", trừ favicon.
- Chỉ dùng màu men xanh `#12479b` và trắng. Không đổi màu, không thêm bóng, không đặt trên nền ảnh.
- Chừa khoảng trống quanh logo tối thiểu bằng nét viền trắng bên trong.
- Không dùng logo làm nút hay hình trang trí trong nội dung.

## 3. Màu

Giữ nguyên bảng màu từ bản 1 theo quyết định của chủ dự án ngày 22/12/2026. Bảng đầy đủ: `DESIGN_SYSTEM.md` mục 3.

| Vai trò | Màu |
|---|---|
| Màu nhận diện | Men xanh `#12479b` |
| Nền | `#eef2f6`, khối nội dung trắng |
| Chữ | `#16202b`, chữ phụ `#4c5a69` |
| Báo động | Đỏ `#b3261e` (đã trễ), vàng `#f2c230` (sắp tới), xanh lá `#1c6b45` (đã xong) |

## 4. Chữ

- Be Vietnam Pro cho mọi chữ trong giao diện.
- Barlow Semi Condensed đậm chỉ cho mã phòng trên biển số.

## 5. Giọng văn

- Nói như chủ trọ nói: "ghi số", "thu tiền", "trả phòng", "lập hợp đồng".
- Nút là động từ nói đúng việc sẽ xảy ra. Không dùng "OK", "Xác nhận", "Submit".
- Câu báo lỗi nói điều sai và cách sửa, không xin lỗi.
- Không dùng emoji, không viết hoa toàn bộ.

## 6. Hình ảnh

Bản hiện tại không dùng ảnh chụp. Nếu sau này thêm, chỉ lấy từ nguồn có giấy phép rõ ràng (Unsplash, Pexels), đổi sang WebP, tải lười và ghi vào `ASSET_CREDITS.md`.
