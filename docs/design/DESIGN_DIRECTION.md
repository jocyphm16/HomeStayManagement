# Hướng thiết kế cho đợt nâng cấp giao diện

| Mục | Nội dung |
|---|---|
| Phiên bản | 1.1, đã duyệt Hướng 2 |
| Ngày | 22/12/2026 |
| Trạng thái | Đã chọn Hướng 2. Xong giai đoạn 3 đến 5 (hệ thiết kế, khung chung, Tổng quan mẫu), đang chờ duyệt Tổng quan |
| Bản vẽ | Artifact "Ba hướng thiết kế giao diện NhaTroManagement": mỗi hướng một màn hình Tổng quan và một màn hình Đăng nhập, dùng dữ liệu minh họa |
| Tài liệu đi kèm | `UI_UX_AUDIT.md` (hiện trạng), `DESIGN_SYSTEM.md` (hệ thiết kế "Biển số phòng" đang dùng) |

## 1. Nhật ký quyết định

| Ngày giờ | Quyết định | Người quyết |
|---|---|---|
| 22/12/2026 20:40 | Nhận đề bài nâng cấp giao diện: chỉ phân tích và đề xuất trước, chờ duyệt rồi mới làm | Chủ dự án |
| 22/12/2026 20:49 | Giữ mã màu hiện có của app. Không dùng 3 bảng màu teal, navy, olive gợi ý trong đề bài vì "rất nặng mùi AI làm" | Chủ dự án |
| 22/12/2026 21:06 | Chọn Hướng 2: Biển số phòng 2.0 ("tôi chọn hướng 2") | Chủ dự án |
| 22/12/2026 | Khi làm, đổi nhóm menu so với bản vẽ: Sửa chữa chuyển vào nhóm Cho thuê, nhóm cuối đổi tên thành Thiết lập (Dịch vụ, Cấu hình, Tài khoản). Nút "Ghi số điện" trên bản vẽ đổi thành "Ghi chỉ số" vì nước có thể tính theo người hoặc theo đồng hồ. Menu trái rộng 220px thay vì 248px để bảng hóa đơn vẫn vừa màn 1280 | Tôi đề xuất, chờ duyệt cùng Tổng quan |

## 2. Bảng màu dùng chung cho cả 3 hướng

Lấy đúng từ `wwwroot/css/tokens.css`. Ba hướng chỉ khác nhau ở bố cục, phông chữ, cách trình bày, không khác ở màu.

| Token | Mã | Dùng cho |
|---|---|---|
| `--enamel` | `#12479b` | Màu chính: nút chính, link, mục menu đang chọn, biển số phòng |
| `--enamel-dark` | `#0c3271` | Nền thanh menu (Hướng 1), khối tiền (Hướng 3), chữ khi rê chuột |
| `--enamel-soft` | `#e4ecf7` | Nền thanh menu (Hướng 2), nền nhạt |
| `--ink` | `#16202b` | Chữ chính |
| `--ink-soft` | `#4c5a69` | Chữ phụ |
| `--ground` | `#eef2f6` | Nền trang |
| `--surface` | `#ffffff` | Nền khối, bảng, form |
| `--line` | `#cfd8e1` | Đường kẻ, viền khối |
| `--track` | `#dbe3eb` | Nền thanh tiến độ, đường kẻ trong bảng |
| `--control-border` | `#63717f` | Viền ô nhập |
| `--danger` | `#b3261e` | Quá hạn, nợ trễ |
| `--attention` | `#f2c230` | Sắp đến hạn, sắp hết hạn hợp đồng (luôn đi với chữ màu `--ink`) |
| `--success` | `#1c6b45` | Đã trả đủ |

Chỉ dùng màu trạng thái cho trạng thái có thật trong dữ liệu: đã trả đủ, còn nợ chưa tới hạn, quá hạn, sắp hết hạn hợp đồng, phòng trống, phòng đang sửa.

## 3. Ba hướng

Phần chung của cả 3 hướng, đều đáp ứng đề bài:

- Thanh menu trái có logo, chia nhóm, có biểu tượng: Tổng quan; Cho thuê (Phòng, Khách thuê, Hợp đồng); Thu tiền hằng tháng (Điện nước, Hóa đơn, Công nợ); Nhà và dịch vụ (Sửa chữa, Dịch vụ, Cấu hình, Tài khoản). Đủ 11 mục đang có, không thêm mục chưa có chức năng.
- Thanh trên chỉ có thứ có thật: tên trang, ngày hoặc kỳ, nút Ghi số điện và Lập hóa đơn.
- Trên điện thoại, thanh menu xếp lên trên hoặc chuyển thành thanh dưới như hiện nay.
- Một bộ biểu tượng duy nhất (Lucide), vẽ bằng SVG ngay trong trang, không cần JS.
- Không biểu đồ trang trí, không số liệu giả, không gradient, không kính mờ, không emoji.

### Hướng 1: Sổ thu chi

| Mục | Nội dung |
|---|---|
| Ý tưởng | Màn hình chính là một trang sổ thu tháng này, như cuốn sổ chủ trọ vẫn ghi tay: mỗi phòng một dòng, cột phải thu, đã thu, còn nợ, dòng cộng ở cuối |
| Phông chữ | IBM Plex Sans (có bộ chữ tiếng Việt), số dùng chữ số cùng độ rộng |
| Thanh menu | Nền `--enamel-dark`, chữ sáng, mục đang chọn nền `--enamel` |
| Tổng quan | Ba số tổng (phải thu, đã thu, còn phải thu) trên một dải; bảng sổ thu theo phòng; dưới là Việc cần làm và Hạn hợp đồng |
| Bảng | Kẻ ngang mảnh, cột tiền canh phải, dòng cộng kẻ đậm |
| Form | Ô nhập vuông góc nhẹ (6px), nhãn đậm phía trên |
| Đăng nhập | Chia đôi: nửa trái nền xanh men đậm với câu giới thiệu, nửa phải form |
| Hình ảnh | Không dùng ảnh |
| Ưu | Trả lời ngay câu hỏi quan trọng nhất của chủ trọ: tháng này còn ai chưa đóng, thiếu bao nhiêu. Hợp với các trang Hóa đơn, Công nợ vốn là bảng |
| Nhược | Mất biển số phòng, thứ đang làm app khác biệt. Trông gần với phần mềm kế toán thông thường hơn |
| Backend | Cột phải thu và đã thu theo từng phòng chưa có trong `DashboardViewModel` (BE-UI-01). Không thêm thì chỉ hiện được cột còn nợ và tình trạng, tổng vẫn lấy từ `BilledThisPeriod`, `CollectedThisPeriod` |

### Hướng 2: Biển số phòng 2.0 (đề xuất)

| Mục | Nội dung |
|---|---|
| Ý tưởng | Giữ biển số phòng tráng men làm nhận diện chính, nâng phần khung: logo hình biển số, menu có nhóm và biểu tượng, thanh trên, phông chữ tiếng Việt |
| Phông chữ | Be Vietnam Pro cho chữ thường (do người Việt thiết kế, dấu tiếng Việt chuẩn); giữ Barlow Semi Condensed 700 cho biển số, đã có sẵn trong `wwwroot/fonts` |
| Thanh menu | Nền `--enamel-soft`, chữ `--ink`, mục đang chọn nền `--enamel` chữ trắng |
| Tổng quan | Dãy biển số phòng (tên khách, tình trạng tiền tháng, hạn hợp đồng, nhãn Quá hạn hoặc Sắp hết hạn trên góc biển); Cần làm; thanh Tiền tháng; dòng thời gian hợp đồng 6 tháng |
| Bảng | Như hiện nay, thêm canh phải cột tiền và lớp `.num` đều khắp |
| Form | Bo góc 8px, nhãn đậm, nút cao 44 đến 48px |
| Đăng nhập | Nền `--ground`, logo biển số "NHÀ TRỌ" lớn phía trên form |
| Hình ảnh | Không dùng ảnh |
| Ưu | Giữ thứ anh đã chọn ở đợt trước và đang chạy tốt. Mọi khối trên Tổng quan đều có sẵn dữ liệu trong `DashboardViewModel` (`Rooms`, `Tasks`, `BilledThisPeriod`, `CollectedThisPeriod`, `TotalOutstandingDebt`, `Timeline`), **không phải sửa backend**. Ít thay đổi Razor nhất nên ít rủi ro làm hỏng form |
| Nhược | Ít "mới" nhất trong 3 hướng. Biển số chiếm chỗ, hợp nhà trọ nhỏ hơn là khu nhiều phòng |
| Backend | Không cần |

### Hướng 3: Vòng thu tiền tháng

| Mục | Nội dung |
|---|---|
| Ý tưởng | Màn hình chính là bảng tiến độ của chu kỳ tháng: mỗi phòng một dòng, ba bước Ghi số điện, Lập hóa đơn, Thu tiền, thêm cột Hợp đồng. Tiêu đề nói thẳng tháng này xong mấy bước |
| Phông chữ | Manrope (có bộ chữ tiếng Việt), đậm 800 cho tiêu đề |
| Thanh menu | Nền trắng, mục đang chọn dạng viên thuốc nền `--enamel` |
| Tổng quan | Bảng vòng thu tiền với dấu tích, dấu chấm than, nửa vòng tròn cho từng bước; dải tiền tháng nền `--enamel-dark` với ô còn phải thu nền `--attention` |
| Bảng | Đầu bảng nền `--ground`, dòng cao, có chữ phụ dưới mã phòng |
| Form | Ô nhập và nút bo tròn hẳn (24px) |
| Đăng nhập | Ảnh kiến trúc lớn bên trái, form bên phải. Ảnh lấy từ Unsplash hoặc Pexels, đổi sang WebP, tải lười, ghi nguồn trong `ASSET_CREDITS.md` |
| Ưu | Bám đúng nhịp công việc hằng tháng, nhìn là biết phòng nào kẹt ở bước nào |
| Nhược | Cần thêm cờ từng bước cho mỗi phòng (BE-UI-01), hiện `DashboardRoom` chỉ có `PeriodNote` dạng chữ. Phải tải ảnh, thêm dung lượng cho trang đăng nhập |
| Backend | Cần thêm phần đọc dữ liệu (không đổi nghiệp vụ), phải anh duyệt riêng |

## 4. So sánh

| Tiêu chí | Hướng 1 | Hướng 2 | Hướng 3 |
|---|---|---|---|
| Giữ nhận diện đã chọn | Không | Có | Một phần (màu) |
| Cần sửa backend | Có, nếu muốn đủ cột | Không | Có |
| Lượng sửa Razor | Vừa | Ít | Vừa |
| Hợp với 3 đến 8 phòng | Tốt | Tốt | Tốt |
| Hợp khi lên 20 phòng trở lên | Tốt | Kém hơn | Tốt |
| Cần ảnh, cần ghi nguồn | Không | Không | Có |

## 5. Đề xuất

Chọn **Hướng 2: Biển số phòng 2.0**, vì nó đáp ứng đủ đề bài (logo, menu nhóm có biểu tượng, thanh trên, phông tiếng Việt, hệ thành phần) mà không phải đụng backend và giữ được nhận diện anh đã duyệt.

Có thể mượn từ hai hướng kia mà vẫn không đụng backend:

- Từ Hướng 1: cách trình bày bảng kiểu sổ (cột tiền canh phải, dòng cộng kẻ đậm) cho trang Hóa đơn và Công nợ.
- Từ Hướng 3: nếu sau này anh duyệt BE-UI-01, thêm bảng vòng thu tiền làm một khối trên Tổng quan.

## 6. Template và thư viện

### 6.1 Template quản trị

| Template | Giấy phép | Nhận xét |
|---|---|---|
| Tabler | MIT (có bản Tabler Admin trả phí riêng) | Bootstrap 5, đẹp, nhưng kéo theo bộ CSS riêng rất lớn và nhận diện rất phổ biến |
| AdminLTE 4 | MIT | Bootstrap 5.3, không cần jQuery, có gói cho ASP.NET Core. Đã bỏ ApexCharts, chuyển sang Chart.js |
| CoreUI (bản miễn phí) | MIT, có bản PRO trả phí | Không được bán lại như một template |
| Sneat (bản miễn phí) | MIT nhưng nhà làm yêu cầu giữ dòng ghi công ở chân trang | Thêm ràng buộc hiển thị |
| Mazer | MIT | Bootstrap 5, dùng ApexCharts |
| Volt | MIT, có bản Pro trả phí | Bootstrap 5 |
| Metronic | Trả phí (Regular 49 USD, Extended 969 USD theo trang của KeenThemes) | Không dùng vì chưa có giấy phép |

**Đề xuất: không dùng template nào.** Dự án đã có Bootstrap 5.3.3 và lớp CSS riêng (`tokens.css`, `components.css`, `layout.css`). Lắp template vào sẽ phải viết lại phần lớn 45 view, dễ làm hỏng `asp-*` và selector JS, và kết quả trông giống hàng nghìn trang quản trị khác, đúng thứ đề bài muốn tránh. Tiếp tục làm lớp CSS riêng trên Bootstrap.

### 6.2 Tài nguyên

| Loại | Chọn | Giấy phép | Cách đưa vào |
|---|---|---|---|
| Phông chữ | Be Vietnam Pro 400, 500, 600, 700 | SIL OFL 1.1 | Tự lưu file woff2 (bộ latin, latin-ext, vietnamese) trong `wwwroot/fonts`, như Barlow hiện nay. Không gọi Google Fonts lúc chạy |
| Phông dự phòng đã kiểm tra có bộ tiếng Việt | Inter, Manrope, IBM Plex Sans, Plus Jakarta Sans | SIL OFL 1.1 | Chỉ dùng nếu anh chọn Hướng 1 hoặc 3 |
| Biểu tượng | Lucide | ISC (tương đương MIT) | Chép đường SVG của khoảng 20 biểu tượng cần dùng vào một partial Razor, giữ thông báo bản quyền trong file. Không cài gói npm, không cần JS |
| Biểu tượng dự phòng | Bootstrap Icons, Tabler Icons, Phosphor | MIT | Không dùng cùng lúc với Lucide |
| Biểu đồ | Chưa cần. Khi cần thì Chart.js | MIT | Không dùng ApexCharts bản 5 trở lên vì đã chuyển sang giấy phép kép |
| Ảnh | Chỉ Hướng 3 cần, cho trang đăng nhập | Unsplash License, Pexels License: dùng miễn phí cả cho mục đích thương mại, không bắt buộc ghi công | Tải về, đổi sang WebP, `loading="lazy"`, ghi nguồn vào `ASSET_CREDITS.md` |
| Logo, favicon | Tự vẽ SVG theo hướng được chọn | Của dự án | `wwwroot/img/logo.svg`, thay `favicon.ico`, thêm `favicon.svg` |

Môi trường làm việc của tôi không tải được ảnh từ Unsplash hoặc Pexels. Nếu chọn Hướng 3, anh tải ảnh về máy, hoặc cho phép tôi mở trang ảnh trong trình duyệt.

## 7. Kế hoạch triển khai sau khi duyệt

| Giai đoạn | Việc | Dừng chờ duyệt |
|---|---|---|
| 3. Hệ thiết kế | Cập nhật `tokens.css` (giữ màu, thêm phông, cỡ biểu tượng, bo góc), viết lại `DESIGN_SYSTEM.md`, thêm `BRAND_GUIDELINES.md`, `COMPONENT_LIBRARY.md`, `ASSET_CREDITS.md`, `FRONTEND_ARCHITECTURE.md` | Không |
| 4. Khung | `_Layout.cshtml`: logo, menu nhóm có biểu tượng, thanh trên; giữ thanh dưới trên điện thoại, link bỏ qua menu, `<dialog id="hoi-lai">`; favicon mới | Không |
| 5. Tổng quan mẫu | Làm lại Tổng quan trên dữ liệu thật, thử trên trình duyệt ở 3 khổ (máy tính, máy tính bảng, điện thoại), chụp ảnh | **Có** |
| 6. Các module | Theo thứ tự: Hóa đơn, Điện nước, Công nợ; Phòng, Hợp đồng, Khách thuê; Sửa chữa, Dịch vụ, Cấu hình, Tài khoản, Đăng nhập | Báo theo từng nhóm |
| 7. Rà soát | Chạy lại 186 kịch bản kiểm thử đầu cuối, chụp lại ảnh màn hình, kiểm tra tương phản và bàn phím, cập nhật `FRONTEND_IMPLEMENTATION_PROGRESS.md` | Báo kết quả |

Quy tắc khi làm:

- Chỉ sửa `.cshtml`, CSS, `site.js` và tài nguyên tĩnh. Không sửa Controller, Service, Repository, Model, DbContext, migration.
- Giữ nguyên mọi `asp-*`, tên trường, anti-forgery, và các id, thuộc tính dữ liệu ghi trong `UI_UX_AUDIT.md` mục 2.
- Giữ jQuery vì kiểm tra form phía trình duyệt (unobtrusive validation) đang cần nó.
- Mỗi thay đổi ghi vào `FRONTEND_IMPLEMENTATION_PROGRESS.md`. Sao lưu file gốc trước khi ghi đè trên máy anh.
- Gặp vấn đề backend thì ghi vào `UI_UX_AUDIT.md` mục 5, không tự sửa.

## 8. Cần anh quyết

1. Chọn hướng nào (đề xuất Hướng 2), hoặc ghép phần nào của hướng khác.
2. Có duyệt BE-UI-01 (thêm phần đọc dữ liệu cho Tổng quan) không. Chỉ cần nếu chọn Hướng 1 đủ cột hoặc Hướng 3.
3. CR-10 (danh sách đồ hỏng, số người ở trên Tổng quan) vẫn đang chờ: làm cùng đợt giao diện hay để sau.
