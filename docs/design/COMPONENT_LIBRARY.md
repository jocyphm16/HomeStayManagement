# Thư viện thành phần

Các thành phần có từ bản 1 (nút, ô nhập, bảng, nhãn, thông báo, hộp hỏi lại, biển số...) được mô tả ở `DESIGN_SYSTEM.md` mục 7 và xem trực tiếp ở `thanh-phan.html`. Tệp này ghi các thành phần **thêm hoặc đổi ở bản 2**.

## 1. Biểu tượng

```html
<svg class="icon" aria-hidden="true" focusable="false"><use href="#i-receipt"></use></svg>
```

| Tên | Dùng cho |
|---|---|
| `i-house` | Tổng quan |
| `i-door-open` | Phòng |
| `i-users` | Khách thuê |
| `i-file-text` | Hợp đồng |
| `i-wrench` | Sửa chữa |
| `i-zap` | Điện nước |
| `i-receipt` | Hóa đơn |
| `i-wallet` | Công nợ |
| `i-plug` | Dịch vụ |
| `i-sliders` | Cấu hình |
| `i-user` | Tài khoản |
| `i-log-out` | Đăng xuất |
| `i-menu` | Mục khác (thanh dưới) |

Cỡ mặc định `--icon` 20px; trong menu 18px. Biểu tượng luôn đi kèm chữ nên có `aria-hidden="true"`.

## 2. Logo

```html
<svg class="logo" aria-hidden="true" focusable="false"><use href="#logo"></use></svg>
<span>Quản lý nhà trọ</span>
```

## 3. Khung trang

| Class | Phần tử | Ghi chú |
|---|---|---|
| `sidebar` | `aside` | Giữ tên class này: kịch bản kiểm thử dùng nó để biết trang có menu hay không |
| `nav-groups`, `nav-group`, `nav-group-title`, `nav-list` | Menu chia nhóm | Mục đang mở khai báo `aria-current="page"` |
| `main-col` | Cột bên phải | Chứa thanh trên và nội dung |
| `topbar`, `topbar-brand`, `topbar-date`, `topbar-account`, `topbar-user` | Thanh trên | `topbar-brand` chỉ hiện dưới 992px; `topbar-account` chỉ hiện từ 992px |
| `logout` | Form đăng xuất | Có ở thanh trên và trong Mục khác. Action vẫn là `Account/Logout`, method `post` |
| `bottom-nav`, `more-menu` | Thanh dưới, bảng trượt Mục khác | Như bản 1, thêm biểu tượng |

## 4. Khối nội dung

```html
<div class="panel panel-pad">...</div>
```

Nền trắng, viền mảnh, bo 12px. `panel-pad` thêm lề trong 18 × 20px. Hiện khai báo trong `dashboard.css`; khi trang khác cần sẽ chuyển sang `components.css` ở giai đoạn 6.

## 5. Thẻ phòng (Tổng quan)

| Class | Ý nghĩa |
|---|---|
| `room-grid` | Lưới thẻ, mỗi thẻ rộng tối thiểu 220px |
| `room` | Một thẻ |
| `room.is-late` | Viền đỏ 2px: phòng có việc đã trễ (hóa đơn quá hạn hoặc hợp đồng quá hạn) |
| `room.is-soon` | Hợp đồng hết hạn trong 30 ngày, chưa trễ |
| `room.is-empty-room` | Viền nét đứt: phòng chưa có hợp đồng |
| `room-plate` | Chứa biển số, biển trải hết bề ngang thẻ |
| `room-flag` | Nhãn ở góc biển: "Quá hạn" (`tag-danger`) hoặc "Sắp hết hạn" (`tag-attention`) |
| `room-body`, `room-name`, `room-status`, `room-debt`, `room-paid`, `room-term` | Tên khách, tình trạng tiền tháng, hạn hợp đồng |
| `room-action` | Một nút cho việc cần làm nhất, lấy từ `ActionLink` |
| `room-calm` | Phòng không có việc: nút thành liên kết |

Mọi chữ và liên kết trên thẻ lấy từ `DashboardRoom`, không thêm trường mới.

## 6. Dòng việc cần làm

| Class | Ý nghĩa |
|---|---|
| `task-list` | Danh sách trong một `panel` |
| `task`, `task-late` | Cả dòng là một liên kết; việc trễ có ghi chú màu đỏ |
| `task-plate` | Mã phòng dạng biển nhỏ khi việc gắn với một phòng |
| `task-room` | Nhãn chữ khi việc gắn với nhiều phòng ("3 phòng") |
| `task-end`, `task-end-link` | Số tiền hoặc tên thao tác ở cuối dòng |

## 7. Tiền tháng

| Class | Ý nghĩa |
|---|---|
| `money-label`, `money-figure` | Dòng giải thích và số đã thu trên số đã lập hóa đơn |
| `money-bar` | Thanh tiến độ, phần đã thu màu `--success`. Có `role="img"` và `aria-label` nói đủ hai con số |
| `money-paid`, `money-due` | "Đã thu N%" và "Còn ..." |
| `money-total`, `has-debt` | Tổng công nợ, liên kết sang trang Công nợ |

## 8. Dòng thời gian hợp đồng

`terms`, `term-track`, `term-run` (xanh), `term-soon` (vàng, hết hạn trong 30 ngày), `term-over` (đỏ, đã quá hạn), `term-open` (nét đứt, không thời hạn), `term-today`, `term-axis`, `term-legend`, `term-key`. Chú thích màu chỉ hiện khi có thanh màu đó.

## 9. Bảng nhiều cột tiền

`table-wide` từ 768px trở lên dùng chữ 14px, lề ô 8px, nút trong bảng nhỏ hơn. `table-scroll` có `position: relative` để chữ ẩn cho trình đọc màn hình không làm tràn cả trang.
