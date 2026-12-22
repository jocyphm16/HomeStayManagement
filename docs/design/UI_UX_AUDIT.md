# Đánh giá giao diện hiện tại (UI/UX Audit)

| Mục | Nội dung |
|---|---|
| Phiên bản | 1.1 (cập nhật trạng thái sau CR-11) |
| Ngày | 22/12/2026 |
| Phạm vi | Toàn bộ giao diện NhaTroManagement sau CR-09, trước khi nâng cấp frontend |
| Cách làm | Đọc mã Razor, CSS, JS trong kho; xem 36 ảnh chụp màn hình đã chụp cho bộ tài liệu dự án (`docs/project-documentation/assets/`) |
| Giới hạn | Chưa thử trên điện thoại thật. Chưa đo tốc độ tải trên Render. Các nhận xét về điện thoại dựa trên ảnh chụp trình duyệt thu nhỏ |

Tài liệu này chỉ ghi nhận hiện trạng. Không sửa mã nguồn, không cài thư viện, không đổi backend.

## 1. Điều chỉnh so với đề bài nâng cấp giao diện

Đề bài nâng cấp giao diện có vài giả định khác với dự án thật. Phần thiết kế bám theo dự án thật:

| Đề bài nói | Thực tế trong mã | Ảnh hưởng tới thiết kế |
|---|---|---|
| Cơ sở dữ liệu SQL Server | PostgreSQL (CR-06, `Npgsql.EntityFrameworkCore.PostgreSQL`) | Không ảnh hưởng giao diện |
| Có nhân viên, người thuê, phân quyền | Chỉ chủ trọ dùng (CR-02). Không có tài khoản nhân viên hay người thuê, không có phân quyền | Không thiết kế màn hình phân quyền, không có menu theo vai trò |
| Nhiều khu trọ | Bảng `Properties` có sẵn nhưng giao diện nhiều khu là giai đoạn 2 (chức năng 2.1.3) | Không thêm bộ chọn khu trọ ở thanh trên |
| Ảnh phòng, thu chi, báo cáo, thông báo | Chưa có trong mã | Không vẽ các mục này. Không tạo nút không hoạt động |
| Biểu đồ doanh thu | `DashboardViewModel` chỉ có số của kỳ hiện tại (`BilledThisPeriod`, `CollectedThisPeriod`, `TotalOutstandingDebt`), không có lịch sử theo tháng | Không vẽ biểu đồ xu hướng. Muốn có thì phải thêm phần đọc dữ liệu ở backend, cần anh duyệt riêng |
| Chọn 1 trong 3 bảng màu teal, navy, olive | Anh quyết định giữ mã màu hiện có (22/12/2026, 20:49) | Cả 3 hướng dùng chung bảng màu hiện tại, xem `DESIGN_DIRECTION.md` mục 2 |

## 2. Kiểm kê kỹ thuật frontend

| Thành phần | Hiện trạng |
|---|---|
| Số view Razor | 45 file `.cshtml` trong 14 thư mục (Account, Asset, Contract, DashBoard, Debt, Invoice, MeterReading, Payment, Repair, Room, Service, Settings, Shared, Tenant) |
| Khung CSS | Bootstrap 5.3.3, nạp nguyên `bootstrap.min.css` (233 KB) |
| JavaScript | `bootstrap.bundle.min.js` (81 KB), jQuery 3.7.1 (88 KB) nạp ở mọi trang sau đăng nhập; jquery-validation và unobtrusive nạp qua `_ValidationScriptsPartial` ở trang có form; `site.js` 81 dòng |
| CSS riêng | `tokens.css` (117 dòng), `components.css` (315), `layout.css` (123), `dashboard.css` (97), `billing.css` (24) |
| Phông chữ | Barlow 400/600/700 và Barlow Semi Condensed 700, tự lưu trong `wwwroot/fonts/barlow`, có bộ chữ tiếng Việt |
| Biểu tượng | Không có. Đây là quy định có chủ ý trong `docs/design/DESIGN_SYSTEM.md` mục 6 |
| Thương hiệu | Chỉ có chữ "Quản lý nhà trọ". Không có logo. `favicon.ico` 5.430 byte, nhiều khả năng là biểu tượng mặc định của mẫu dự án (chưa xác minh) |
| Bố cục chung | `_Layout.cshtml`: menu phẳng 11 mục, không chia nhóm, không biểu tượng, không có thanh trên. Trên điện thoại có thanh dưới (Tổng quan, Điện nước, Hóa đơn, Mục khác mở offcanvas). Có link bỏ qua menu, hộp hỏi lại `<dialog id="hoi-lai">`. Trang đăng nhập dùng bố cục `app-plain` |
| Thiết kế hiện hành | Hướng "Biển số phòng" (anh chọn hướng B ở đợt trước), mô tả trong `docs/design/DESIGN_SYSTEM.md` mục 1 đến 12 và `docs/design/thanh-phan.html` |

### Những gì JS đang dựa vào, phải giữ nguyên khi đổi giao diện

| Loại | Tên |
|---|---|
| id | `hoi-lai`, `hoi-lai-noi-dung`, `hoi-lai-ten` |
| thuộc tính dữ liệu trong `site.js` | `data-confirm`, `data-confirm-text`, `data-confirm-button`, `data-confirm-yes`, `data-confirm-no`, `data-confirmed`, `data-filter`, `aria-busy` |
| thuộc tính dùng trong view và script riêng của trang | `data-label` (124 chỗ, cho bảng xếp dọc trên điện thoại), `data-show`, `data-old`, `data-new`, `data-value`, `data-use`, `data-room`, `data-previous` |
| Razor | mọi `asp-action`, `asp-controller`, `asp-route-*`, `asp-for`, `asp-validation-for`, `asp-validation-summary`, `@Html.AntiForgeryToken()`, `ViewBag`, `ViewData`, `TempData` |

## 3. Điểm tốt nên giữ

- Màn hình Tổng quan có bản sắc rõ: biển số phòng tráng men, khối "Cần làm", thanh tiền tháng, dòng thời gian hợp đồng. Mọi số liệu lấy từ dữ liệu thật.
- Độ tương phản chữ tốt, thấp nhất đo được 6,28:1.
- Có link bỏ qua menu, viền focus rõ, hộp hỏi lại trước thao tác xóa hoặc hủy.
- Bảng chuyển thành dạng thẻ dọc trên điện thoại nhờ `table-stack` và `data-label`.
- Chữ trên nút nói rõ việc sẽ làm (Ghi số điện, Lập hóa đơn, Ghi tiền thu).

## 4. Vấn đề theo từng phần

Mức: **Cao** làm khó dùng hoặc trông thiếu chuyên nghiệp rõ rệt; **Vừa** nên sửa trong đợt nâng cấp; **Thấp** sửa khi tiện.

### 4.1 Khung chung

| Mã | Vấn đề | Mức |
|---|---|---|
| UX-01 | Không có logo và favicon riêng. Trên tab trình duyệt và khi lưu ra màn hình điện thoại, app không nhận ra được | Cao. **Đã sửa ở CR-11** |
| UX-02 | Menu phẳng 11 mục, không nhóm, không biểu tượng. Mắt phải đọc từng chữ để tìm mục | Cao. **Đã sửa ở CR-11** |
| UX-03 | Không có thanh trên: không thấy tên trang, kỳ đang xem, tài khoản đang đăng nhập và nút đăng xuất ở một chỗ cố định | Vừa. **Đã sửa ở CR-11** |
| UX-04 | Ảnh chụp toàn trang trên khổ điện thoại cho thấy thanh dưới đè lên nội dung cuối trang. Có thể chỉ là do cách chụp toàn trang, cần thử trên máy thật | **Không phải lỗi**: cuộn tới cuối trang trong khung 390 × 844 thì nội dung không bị che (22/12/2026). Vẫn nên thử trên điện thoại thật |
| UX-05 | Phông Barlow hơi hẹp, đọc đoạn dài tiếng Việt kém hơn các phông thiết kế riêng cho tiếng Việt | Thấp. **Đã đổi sang Be Vietnam Pro ở CR-11** |

### 4.2 Đăng nhập, tài khoản

| Mã | Vấn đề | Mức |
|---|---|---|
| UX-06 | Trang đăng nhập chỉ có một form nhỏ giữa khoảng trống lớn, không có nhận diện thương hiệu | Cao |

### 4.3 Tổng quan

| Mã | Vấn đề | Mức |
|---|---|---|
| UX-07 | Lưới biển số phòng hợp với 3 đến 8 phòng. Với số phòng lớn hơn thì dài, nhưng phạm vi hiện tại là nhà trọ nhỏ nên chưa cần đổi | Thấp |
| UX-08 | Không hiện số người ở từng phòng (dữ liệu có ở trang chi tiết phòng và hợp đồng, chưa có trong `DashboardViewModel`). Đã đề xuất trong CR-10, chưa duyệt | Vừa, chờ CR-10 |

### 4.4 Phòng, khách thuê, hợp đồng

| Mã | Vấn đề | Mức |
|---|---|---|
| UX-09 | Danh sách phòng không có ô tìm kiếm. Với 3 đến 4 phòng thì chưa cần; khách thuê thì có ô lọc `data-filter` | Thấp |
| UX-10 | Trang chi tiết hợp đồng là một cột dài, tới 10 mục xếp nối nhau (hóa đơn chưa thu đủ, tiền cọc và tạm ứng, trả phòng, biên bản bàn giao, dịch vụ, người ở, sổ tiền cọc, gia hạn và thay đổi...), phải cuộn nhiều | Vừa |
| UX-11 | Không có danh sách gộp "đồ đang hỏng hoặc mất" trên mọi phòng. Đã đề xuất trong CR-10, chưa duyệt | Vừa, chờ CR-10 |

### 4.5 Điện nước, hóa đơn, công nợ

| Mã | Vấn đề | Mức |
|---|---|---|
| UX-12 | Ô chọn ngày dùng `input type="date"` của trình duyệt. Trong ảnh chụp bằng Chromium tiếng Anh, lịch hiện "November 2026". Người dùng máy tiếng Việt sẽ thấy tiếng Việt, nhưng cách hiện phụ thuộc trình duyệt | Thấp |
| UX-13 | Lớp `.num` (chữ số cùng độ rộng) có trong `components.css` nhưng dùng chưa đều: `Invoice/Index` 1 chỗ, `Debt/Index` 0 chỗ. Cần rà lại cột tiền khi làm từng module | Vừa |
| UX-14 | Chữ ẩn cho trình đọc màn hình (`visually-hidden`, `position: absolute`) trong bảng cuộn ngang làm cả trang Hóa đơn bị kéo ngang ở bề rộng 820 đến 1100px (phát hiện khi đo ngày 22/12/2026) | Vừa. **Đã sửa ở CR-11** bằng `position: relative` cho `.table-scroll` |

## 5. Vấn đề backend phát hiện khi đánh giá (chỉ ghi nhận, không sửa)

| Mã | Nội dung | Nơi đã ghi |
|---|---|---|
| TD-04 | Giảm trừ và phí khác khi lập hóa đơn chưa được kiểm tra ở máy chủ (âm, hoặc lớn hơn số phải thu) | Tài liệu 13 |
| TD-21 | Khóa DataProtection lưu trong cơ sở dữ liệu, chưa mã hóa | Tài liệu 13 |
| BE-UI-01 | `DashboardViewModel` không có số phải thu và đã thu của từng phòng trong kỳ, cũng không có cờ từng bước (đã ghi số, đã lập hóa đơn, đã thu). Hướng 1 và Hướng 3 cần các trường này | Tài liệu này |
| BE-UI-02 | Không có dữ liệu doanh thu theo tháng cho biểu đồ | Tài liệu này |

Các mục BE-UI chỉ là thêm phần đọc dữ liệu, không đổi nghiệp vụ, nhưng vẫn là sửa backend nên cần anh duyệt trước.
