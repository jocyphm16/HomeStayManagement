# 03. Đối tượng sử dụng

> Bản v1.4, ngày 22/12/2026. Lịch sử thay đổi xem tài liệu 00.

## 1. Ai dùng, ai không dùng

| Đối tượng | Dùng hệ thống | Liên quan thế nào |
|---|---|---|
| Chủ nhà trọ | Có, người dùng duy nhất | Nhập mọi dữ liệu, dùng mọi chức năng, thấy dữ liệu của mọi cơ sở |
| Khách thuê | Không | Là hồ sơ dữ liệu. Nhận hợp đồng, phiếu tính tiền, mã QR do chủ nhà trọ in hoặc gửi |
| Người ở cùng | Không | Là hồ sơ dữ liệu gắn với hợp đồng |
| Thợ sửa chữa | Không | Chủ nhà trọ ghi tên, hẹn ngày, chi phí ở 8.1 |
| Ngân hàng | Không kết nối | Chủ nhà trọ tự xem tiền về trên ứng dụng ngân hàng |

Mã nguồn hiện tại đã đúng với phạm vi này: chỉ có một tài khoản, mọi trang đều yêu cầu đăng nhập (`Program.cs:28,65-77`).

## 2. So với bốn đối tượng dự kiến ban đầu

| Đối tượng ban đầu | Kết luận | Thay đổi |
|---|---|---|
| Chủ nhà trọ | Giữ | |
| Nhân viên quản lý | Bỏ | CR-02 |
| Người thuê trọ | Bỏ | CR-02 |
| System Administrator | Bỏ | CR-03 |

## 3. Công việc theo nhịp sử dụng

| Khi nào | Việc | Chức năng |
|---|---|---|
| Hằng ngày | Xem việc cần xử lý, ghi nhận tiền đã thu, ghi sự cố | 9.1, 6.2.1, 6.2.3, 8.1.1 |
| Cuối mỗi kỳ | Ghi chỉ số, lập hóa đơn, gửi phiếu và mã QR cho khách | 5.2.1, 6.1.1, 6.1.6, 6.2.2 |
| Sau hạn thanh toán | Xem hóa đơn quá hạn, nhắc nợ | 6.3.2, 8.3.1 |
| Khi có khách vào, ra | Lập hoặc thanh lý hợp đồng, thu hoặc hoàn cọc | 4.1.2, 4.2.1, 6.1.2, 4.2.3, 4.4.2 |
| Trước khi hết hạn 30 ngày | Hỏi khách, gia hạn hoặc xác nhận không gia hạn | 4.3.1, 4.3.2, 4.3.3 |
| Cuối tháng, quý, năm | Xem doanh thu, chi phí, lợi nhuận, công nợ | 9.2, 9.3 |

## 4. Thao tác được phép trên từng loại dữ liệu

Chủ nhà trọ có toàn quyền, nhưng một số dữ liệu không được xóa hoặc sửa trực tiếp để giữ đúng sổ sách.

| Dữ liệu | Thêm | Sửa | Ngừng hoặc hủy | Xóa | Quy tắc |
|---|---|---|---|---|---|
| Cơ sở, phòng, dịch vụ | Có | Có | Ngừng sử dụng | Chỉ khi chưa phát sinh dữ liệu | BR09 |
| Khách thuê, người ở cùng | Có | Có | Ghi ngày rời đi | Chỉ khi chưa có hợp đồng | BR13 |
| Hợp đồng | Có | Qua gia hạn hoặc phụ lục | Thanh lý | Không | BR22, BR60 |
| Đơn giá | Có | Thêm mức giá mới theo ngày | | Không | BR31 |
| Chỉ số | Có | Kỳ gần nhất, chưa lập hóa đơn | | Không | BR35 |
| Hóa đơn | Có | Không | Hủy khi chưa thu tiền | Không | BR43, BR44 |
| Khoản thu, phiếu thu, phiếu chi | Có | Không | Hủy kèm lý do | Không | BR52, BR60 |
| Nhật ký thao tác | Hệ thống tự ghi | Không | | Không | BR60 |

## 5. Nếu sau này cần thêm nhân viên

Phải bổ sung vai trò, quyền và người lập trên từng chứng từ. Không cần đổi cấu trúc phòng, hợp đồng hay hóa đơn. Khi đó ghi một thay đổi mới vào tài liệu 00 trước khi sửa các tài liệu khác.
