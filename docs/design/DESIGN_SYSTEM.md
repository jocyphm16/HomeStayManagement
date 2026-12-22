# Design System: Biển số phòng

Hướng B, chốt ngày 22/12/2026 (CR-07). Xem mọi thành phần bằng cách mở tệp `thanh-phan.html` cùng thư mục trong trình duyệt; trang đó dùng đúng các tệp CSS của ứng dụng.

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
- Tên ứng dụng tạm để "Quản lý nhà trọ". Chưa có tên thương hiệu và logo.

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
| `--success` | #1C6B45 | Viền thông báo thành công | |

- Đỏ dành cho việc **đã trễ hoặc sai**. Việc sắp tới dùng vàng. Bình thường thì không tô màu.
- Không dùng dải màu chuyển.

## 4. Chữ

- **Barlow** cho toàn bộ giao diện, ba độ đậm: 400, 600, 700.
- **Barlow Semi Condensed 700** chỉ cho biển số.
- Phông có đủ dấu tiếng Việt, giấy phép mở OFL, đặt sẵn tại `wwwroot/fonts/barlow`, không tải từ bên ngoài.

| Biến | Cỡ | Dùng cho |
|---|---|---|
| `--text-2xl` | 30 (điện thoại 25) | Tiêu đề trang, mỗi trang một cái |
| `--text-xl` | 21 | Tiêu đề khu vực, tiêu đề hộp thoại |
| `--text-lg` | 18 | Tên người, tên ứng dụng |
| `--text-base` | 16 | Nội dung, ô nhập, nút |
| `--text-sm` | 14 | Chỉ cho mốc thời gian trên trục |

- Cột số tiền dùng class `num` để chữ số rộng bằng nhau, và căn phải bằng `is-money`.
- Không viết hoa toàn bộ nhãn.

## 5. Khoảng cách, góc, viền, bóng

- **Khoảng cách** theo bội số của 4: `--space-1` 4, `--space-2` 8, `--space-3` 12, `--space-4` 16, `--space-5` 24, `--space-6` 32, `--space-7` 48.
- **Bo góc** `--radius` 4px cho nút, ô nhập, biển số. Bảng, dãy phòng, nhãn, thông báo để góc vuông.
- **Viền** mảnh `--border` để ngăn dòng. Nét đậm `--ink` chỉ ở mép trên của vùng chính và dưới tiêu đề cột.
- **Bóng** chỉ cho lớp nổi lên trên trang: hộp thoại, bảng trượt.
- Các khu vực ngăn nhau bằng khoảng trống và đường kẻ, không bọc từng khu vực vào khung.

## 6. Biểu tượng

Ứng dụng dùng chữ, không dùng biểu tượng trang trí và không dùng emoji. Chỉ được thêm biểu tượng khi nó là một thao tác quen thuộc và đứng ở chỗ chật: đóng (x), mũi tên mở danh sách, kính lúp trong ô tìm kiếm. Nút chỉ có biểu tượng phải có `aria-label`.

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

### Menu bên trái và thanh dưới

- Từ 992px trở lên: menu trái rộng 212px, đứng yên khi cuộn.
- Dưới 992px: thanh dưới gồm Tổng quan, Điện nước, Hóa đơn và Mục khác. Ba mục đầu là việc làm hằng tháng khi đi lại giữa các phòng.
- Thứ tự và tên mục sửa ở một chỗ duy nhất: đầu tệp `Views/Shared/_Layout.cshtml`.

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
| Từ 992px | Menu trái | Dãy phòng nhiều cột; bên dưới hai cột |
| 576 đến 991px | Thanh dưới | Dãy phòng 3 đến 4 cột; bên dưới một cột |
| Dưới 576px | Thanh dưới | Mỗi phòng một dòng, phòng trễ lên trước |

Nội dung rộng tối đa 1240px, căn trái.

## 9. Trợ năng

- Chữ có tương phản từ 4,5:1 trở lên. Đã đo trên 10 trang, thấp nhất là 5,8.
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
| `wwwroot/css/layout.css` | Menu, thanh dưới, đầu trang |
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
