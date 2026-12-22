# Design System: Biển số phòng 2.0

| Bản | Ngày | Nội dung |
|---|---|---|
| 1 | 22/12/2026 (CR-07) | Hướng B "Biển số phòng": phông Barlow, không biểu tượng, menu phẳng |
| 2 | 22/12/2026 (CR-11) | Hướng 2 "Biển số phòng 2.0": giữ nguyên màu; đổi phông sang Be Vietnam Pro; thêm logo, biểu tượng Lucide, menu chia nhóm, thanh trên; bo góc mềm hơn; Tổng quan dạng thẻ phòng |

Xem mọi thành phần bằng cách mở tệp `thanh-phan.html` cùng thư mục trong trình duyệt; trang đó dùng đúng các tệp CSS của ứng dụng. Lý do chọn hướng: `DESIGN_DIRECTION.md`. Nhận diện: `BRAND_GUIDELINES.md`. Thành phần mới của bản 2: `COMPONENT_LIBRARY.md`.

## 1. Nguyên tắc

1. **Phòng là trung tâm.** Hợp đồng, chỉ số, hóa đơn, công nợ đều gắn với một phòng. Ở đâu nhắc tới phòng thì mã phòng đứng đầu.
2. **Nói việc cần làm, không chỉ nêu số liệu.** Mỗi phòng có tối đa một nút, cho việc cần làm nhất.
3. **Màu để báo động, không để trang trí.** Màn hình bình thường chỉ có xanh, trắng, xám. Thấy đỏ hoặc vàng là có việc.
4. **Chữ mang nghĩa, màu chỉ hỗ trợ.** Che hết màu vẫn phải hiểu được trạng thái.
5. **Một điểm nhấn.** Biển số là thứ nổi bật duy nhất, mọi thứ quanh nó giữ yên lặng.

## 2. Nhận diện

Dấu hiệu riêng là **biển số nhà men xanh, viền trắng, chữ số trắng**. Trong giao diện, mỗi phòng là một tấm biển.

| Kiểu biển | Class | Khi nào |
|---|---|---|
| Nền xanh, viền trắng | `plate` | Đang thuê |
| Nền trắng, viền nét đứt | `plate plate-vacant` | Trống |
| Sọc xám, chữ đen | `plate plate-repair` | Đang sửa chữa |
| Chữ nhỏ hơn | thêm `plate-long` | Mã phòng dài hơn 6 ký tự |

- Chỉ dùng biển cho mã phòng. Không dùng làm nút, nhãn hay khung trang trí.
- Biển cỡ lớn chỉ xuất hiện ở trang lấy phòng làm chính: Tổng quan, Phòng, hồ sơ phòng. Trong bảng dữ liệu, mã phòng là chữ đậm màu men xanh.
- Tên ứng dụng là "Quản lý nhà trọ". Logo là một tấm biển số men xanh có mái nhà bên trong, xem `BRAND_GUIDELINES.md`.

## 3. Màu

Khai báo trong `wwwroot/css/tokens.css`. Không viết mã màu trực tiếp ở nơi khác.

| Biến | Mã | Dùng cho | Tương phản chữ |
|---|---|---|---|
| `--enamel` | #12479B | Biển số, nút chính, liên kết, mục menu đang mở | Chữ trắng trên nền này: 8,7 |
| `--enamel-dark` | #0C3271 | Khi rê chuột, khi nhấn | |
| `--enamel-soft` | #E4ECF7 | Nền dòng đang rê chuột | |
| `--ink` | #16202B | Chữ chính, nét đậm | Trên nền trang: 14,6 |
| `--ink-soft` | #4C5A69 | Chữ phụ | Trên nền trang: 6,3 |
| `--ground` | #EEF2F6 | Nền trang | |
| `--surface` | #FFFFFF | Bảng, dãy phòng, ô nhập | |
| `--line` | #CFD8E1 | Đường kẻ | |
| `--control-border` | #63717F | Viền ô nhập, viền nút phụ | So với nền trắng: 5,0 |
| `--danger` | #B3261E | Trễ hạn, nợ, lỗi, thao tác không quay lại được | Trên nền trang: 5,8 |
| `--attention` | #F2C230 | Sắp tới hạn. Chữ trên nền này luôn là `--ink` | 9,8 |
| `--success` | #1C6B45 | Viền thông báo thành công, chữ "đã trả đủ", phần đã thu trên thanh tiền | Trên nền trắng: 6,5 |

- Đỏ dành cho việc **đã trễ hoặc sai**. Việc sắp tới dùng vàng. Bình thường thì không tô màu.
- Không dùng dải màu chuyển.

## 4. Chữ

- **Be Vietnam Pro** cho toàn bộ giao diện, ba độ đậm: 400, 600, 700. Phông do người Việt thiết kế, dấu tiếng Việt chuẩn. Đặt tại `wwwroot/fonts/be-vietnam-pro`, chỉ bộ chữ latin và vietnamese, giấy phép OFL.
- **Barlow Semi Condensed 700** chỉ cho biển số và mã phòng trên dòng thời gian, đặt tại `wwwroot/fonts/barlow`.
- Không tải phông từ bên ngoài. Hai tệp chữ thường (latin và vietnamese, 400) được tải trước bằng `<link rel="preload">`.
- Các tệp `barlow-latin-*` và `barlow-vietnamese-*` (400, 600, 700) không còn dùng, có thể xóa khi tiện.

| Biến | Cỡ | Dùng cho |
|---|---|---|
| `--text-2xl` | 28 (điện thoại 24) | Tiêu đề trang, mỗi trang một cái |
| `--text-money` | 26 | Số tiền nổi bật |
| `--text-xl` | 20 | Tiêu đề khu vực, tiêu đề hộp thoại |
| `--text-lg` | 17 | Tên người, tên ứng dụng trên thanh trên điện thoại |
| `--text-base` | 15 | Nội dung, ô nhập, nút. Be Vietnam Pro to mặt chữ hơn Barlow nên 15 đọc như 16 cũ |
| `--text-sm` | 14 | Ghi chú dưới dòng, bảng nhiều cột tiền (`table-wide`) |
| `--text-xs` | 13 | Tên nhóm menu, chữ trên thanh dưới, mốc trên trục |

- Cột số tiền dùng class `num` để chữ số rộng bằng nhau, và căn phải bằng `is-money`.
- Không viết hoa toàn bộ nhãn.

## 5. Khoảng cách, góc, viền, bóng

- **Khoảng cách** theo bội số của 4: `--space-1` 4, `--space-2` 8, `--space-3` 12, `--space-4` 16, `--space-5` 24, `--space-6` 32, `--space-7` 48.
- **Bo góc** `--radius` 8px cho nút, ô nhập, biển số, mục menu. `--radius-panel` 12px cho khối nội dung trên nền trang (thẻ phòng, danh sách việc, khối tiền). `--radius-tag` 4px cho nhãn. Bảng, thông báo của các trang chưa làm lại vẫn để góc vuông cho tới giai đoạn 6.
- **Viền** mảnh `--border` để ngăn dòng. Nét đậm `--ink` chỉ dưới tiêu đề cột và trên dòng cộng.
- **Bóng** chỉ cho lớp nổi lên trên trang: hộp thoại, bảng trượt. Thẻ và khối không có bóng, chỉ có viền mảnh.
- Khối `panel` chỉ dùng khi nội dung cần tách khỏi nền (danh sách, số tiền, dòng thời gian). Không lồng khối trong khối.

## 6. Biểu tượng

- Một bộ duy nhất: **Lucide**, nét 2px, khung 24, tô bằng `currentColor`. Giấy phép ISC (riêng `log-out` là MIT từ Feather), toàn văn ở `docs/design/licenses/lucide-LICENSE.txt`.
- Các hình được chép sẵn vào `Views/Shared/_Icons.cshtml` và vẽ một lần ở đầu trang. Dùng: `<svg class="icon" aria-hidden="true" focusable="false"><use href="#i-house"></use></svg>`. Không cần JavaScript, không tải thêm tệp.
- Chỉ dùng biểu tượng đi kèm chữ: menu, thanh dưới, tài khoản, đăng xuất. Không dùng biểu tượng trang trí trong nội dung, không dùng emoji. Nút chỉ có biểu tượng phải có `aria-label`.
- Cần hình mới thì lấy từ Lucide, thêm một `<symbol id="i-tên">` vào `_Icons.cshtml` và ghi tên vào `COMPONENT_LIBRARY.md`.

## 7. Thành phần

Dựa trên class của Bootstrap đã có trong dự án, đổi diện mạo qua `components.css`. Không tạo bộ nút hay bảng thứ hai.

### Nút

| Loại | Class | Dùng khi |
|---|---|---|
| Chính | `btn btn-primary` | Việc quan trọng nhất. Mỗi khu vực tối đa một |
| Viền xanh | `btn btn-outline-primary` | Việc nên làm nhưng chưa gấp |
| Phụ | `btn btn-secondary` | Hủy, quay lại, xem |
| Nguy hiểm | `btn btn-outline-danger` | Hủy hóa đơn, trả phòng. Luôn hỏi lại trước khi làm |

- Cao tối thiểu 44px, trong bảng dùng `btn-sm` cao 36px.
- Chữ trên nút là động từ nói đúng việc sẽ xảy ra: "Thu tiền", "Lập hóa đơn". Không dùng "OK", "Xác nhận".
- Trạng thái có sẵn: rê chuột, nhấn, focus, khóa, đang xử lý.

### Ô nhập và form

- Nhãn đậm nằm trên ô. Chữ gợi ý trong ô không thay cho nhãn.
- Lỗi hiện ngay dưới ô, viền ô chuyển đỏ và dày lên. Câu lỗi nói rõ phải sửa gì.
- Số tiền: ô chữ, nhập được `3500000` hoặc `3.500.000`. Chỉ số và diện tích: ô số.
- Form một cột, rộng tối đa khoảng 500px.

### Bảng dữ liệu

- `table` cho mọi bảng. Tiêu đề cột có nét đậm bên dưới, giữa các dòng là đường kẻ mảnh, không kẻ dọc.
- Cột đầu là phòng hoặc kỳ. Cột tiền căn phải. Cột cuối là một thao tác chính.
- `table-stack`: trên điện thoại mỗi dòng thành một khối. Mỗi ô khai báo `data-label` là tên cột; ô đầu có `is-lead`; ô thao tác có `is-action`; ô trống có `is-empty`; phần chi tiết không cần trên điện thoại có `is-detail`.
- Bảng nhiều cột thêm `table-wide` và bọc trong `table-scroll`. Bảng chỉ để xem thì chỉ cần `table-scroll`.
- Ô tìm kiếm lọc ngay trong bảng: `<input data-filter="#id-bang">`. Gõ không dấu vẫn tìm được.

### Nhãn trạng thái

| Đối tượng | Trạng thái | Class |
|---|---|---|
| Phòng | Đang thuê / Trống / Đang sửa chữa | `tag tag-solid` / `tag tag-plain` / `tag tag-plain` |
| Hợp đồng | Đang hiệu lực / Còn N ngày / Quá hạn N ngày / Đã kết thúc | `tag-plain` / `tag-attention` / `tag-danger` / `tag-plain` |
| Hóa đơn | Đã thu đủ / Chờ thu, thu một phần / Trễ hạn N ngày / Đã hủy | `tag-plain` / `tag-attention` / `tag-danger` / `tag-plain` |

Nhãn cảnh báo luôn ghi con số: "Quá hạn 21 ngày", không ghi chung "Quá hạn".

### Thông báo

`alert alert-success`, `alert-danger`, `alert-warning`, `alert-info`. Nền nhạt, nét màu ở mép trên. Đặt ngay dưới tiêu đề trang, nói việc vừa xong hoặc cách sửa lỗi. Không tự biến mất.

### Danh sách tên và giá trị

`dl.facts` cho thông tin một đối tượng và bảng cộng tiền. Dòng tổng thêm `is-total`.

### Thẻ chọn

`nav.tabs` để đổi tháng hoặc lọc theo tình trạng. Mục đang chọn khai báo `aria-current="true"`.

### Thao tác ít dùng

`details.disclosure` cho thao tác cần thêm một ô nhập nhưng hiếm khi dùng, ví dụ hủy khoản tiền ghi nhầm kèm lý do. Đóng sẵn, chỉ hiện chữ gạch chân.

### Dòng đã hủy

Dòng `tr.is-cancelled` vẫn hiện để đối chiếu: chữ nhạt, số tiền gạch ngang, kèm lý do hủy.

### Nhóm lựa chọn

`fieldset` có `legend.form-label`, bên trong là `.choice` gồm các `label.form-check`. Cả nhãn là vùng bấm, cao tối thiểu 44px. Lựa chọn có dòng giải thích thì thêm `.choice-stack` để xếp dọc, dòng giải thích là `.cell-note`.

### Hộp hỏi lại

Dùng trước thao tác không quay lại được. Không viết JavaScript riêng: form khai báo `data-confirm` (câu hỏi), `data-confirm-text` (hậu quả, kèm số tiền nếu có), `data-confirm-button` (động từ). Tiêu đề là câu hỏi có tên đối tượng: "Trả phòng P102?". Nút bên phải lặp lại đúng động từ.

### Menu bên trái, thanh trên và thanh dưới

- Từ 992px trở lên: menu trái rộng 220px, nền `--enamel-soft`, đứng yên khi cuộn. Logo ở đầu, sau đó 4 nhóm: Tổng quan; Cho thuê (Phòng, Khách thuê, Hợp đồng, Sửa chữa); Thu tiền hằng tháng (Điện nước, Hóa đơn, Công nợ); Thiết lập (Dịch vụ, Cấu hình, Tài khoản). Mỗi mục có biểu tượng.
- Thanh trên cao 60px, chỉ có thứ có thật: ngày hôm nay, tên tài khoản (mở trang Tài khoản), nút Đăng xuất.
- Dưới 992px: thanh trên có logo và ngày; thanh dưới gồm Tổng quan, Điện nước, Hóa đơn và Mục khác, có biểu tượng trên chữ. Đăng xuất nằm trong Mục khác.
- Thứ tự, nhóm, tên và biểu tượng của mục sửa ở một chỗ duy nhất: đầu tệp `Views/Shared/_Layout.cshtml`.

### Đầu trang và đường dẫn

- Khối `page-head` gồm `h1.page-title` và thông tin phụ hoặc nút chính ở bên phải.
- Trang con có `breadcrumb` phía trên tiêu đề, ví dụ "Hóa đơn / HD202612-P102-5". Trang cấp một không cần.

### Trạng thái trống

Khối `empty`: một câu nói vì sao trống và một nút để bắt đầu. Không dùng hình minh họa.

### Đang tải

Trang dựng sẵn trên máy chủ nên không cần khung giả. Khi gửi form, nút tự khóa và có vòng quay (`site.js`), nhờ đó bấm hai lần không thành hai khoản thu.

## 8. Bố cục theo màn hình

| Bề rộng | Khung | Tổng quan |
|---|---|---|
| Từ 992px | Menu trái, thanh trên | Thẻ phòng rộng tối thiểu 220px (4 thẻ một hàng ở màn 1280); Cần làm và Tiền tháng cạnh nhau từ 1100px |
| 576 đến 991px | Thanh trên, thanh dưới | Thẻ phòng 3 cột; bên dưới một cột |
| Dưới 576px | Thanh trên, thanh dưới | Mỗi phòng một dòng (biển nhỏ bên trái), phòng trễ lên trước |

Nội dung rộng tối đa 1240px, căn trái. Lề trang 28px, từ 1440px là 36px. Dưới 1100px ô bảng bớt lề ngang còn 12px để bảng vừa khung.

## 9. Trợ năng

- Chữ có tương phản từ 4,5:1 trở lên. Bản 2 đo thêm các cặp mới: tên nhóm menu 5,9; chữ trên thanh dưới 7,1; nhãn vàng 9,8; nhãn đỏ 6,5.
- Mọi thao tác dùng được bằng bàn phím, vòng focus màu đen dày 3px. Phím Tab đầu tiên cho phép nhảy qua menu.
- Vùng bấm tối thiểu 44px, trừ liên kết nằm trong câu và nút trong bảng.
- Người dùng bật giảm chuyển động thì vòng quay đứng yên.
- Trang khai báo `lang="vi"` để trình đọc màn hình đọc đúng tiếng Việt.

## 10. Cách viết

- Dùng từ của chủ nhà trọ: "ghi số", "thu tiền", "trả phòng". Không dùng "ghi nhận", "xử lý giao dịch".
- Ngày viết 22/12/2026, tiền viết 3.400.000đ, tháng viết "tháng 12", khác năm thì "tháng 12/2025".
- Câu lỗi nói điều sai và cách sửa, không xin lỗi.

## 11. Tệp và cách thêm trang mới

| Tệp | Chứa gì |
|---|---|
| `wwwroot/css/tokens.css` | Biến thiết kế, khai báo phông |
| `wwwroot/css/components.css` | Nút, ô nhập, bảng, nhãn, thông báo, hộp thoại, biển số |
| `wwwroot/css/layout.css` | Menu, thanh trên, thanh dưới, đầu trang |
| `Views/Shared/_Icons.cshtml` | Logo và bộ biểu tượng Lucide |
| `wwwroot/favicon.ico`, `favicon.svg`, `apple-touch-icon.png` | Biểu tượng trên tab trình duyệt và màn hình điện thoại |
| `wwwroot/css/dashboard.css` | Riêng trang Tổng quan |
| `wwwroot/css/billing.css` | Riêng nhóm Hóa đơn và Điện nước |
| `wwwroot/js/site.js` | Hộp hỏi lại, khóa nút khi gửi form, ô tìm kiếm trong bảng |
| `Helpers/DisplayText.cs` | Cách viết tiền, tháng, nhãn trạng thái. Trang nào cũng gọi từ đây để không viết mỗi nơi một kiểu |
| `Views/Shared/_Alerts.cshtml` | Thông báo sau khi lưu |
| `Views/Shared/_Layout.cshtml` | Khung chung |

Trang mới dùng thành phần có sẵn trước. Chỉ tạo tệp CSS riêng khi trang có bố cục không trang nào khác dùng, rồi nạp bằng `@section Styles`.

## 12. Còn để lại

- Lọc theo cơ sở, tầng, loại phòng cần dữ liệu của Đợt 6.
- Trên khoảng 20 phòng, dãy phòng nên có chế độ thu gọn và nhóm theo tầng.
- Chưa có giao diện nền tối.
- Các trang ngoài Tổng quan mới nhận khung, phông, bo góc mới; bố cục bên trong làm lại ở giai đoạn 6 (xem `FRONTEND_IMPLEMENTATION_PROGRESS.md`).
