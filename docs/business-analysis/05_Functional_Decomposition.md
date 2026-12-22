# 05. Phân rã chức năng (BFD)

> Bản v1.4, ngày 22/12/2026. Phạm vi đã chốt: chỉ chủ nhà trọ dùng hệ thống; hệ thống không kết nối ngân hàng, chủ nhà trọ tự xác nhận chuyển khoản. Lịch sử thay đổi xem tài liệu 00.

## 1. Quy ước

- Cấp 0 là hệ thống, cấp 1 là phân hệ, cấp 2 là nhóm hoặc chức năng, cấp 3 là chức năng lá. Không có cấp 4.
- Actor duy nhất là **chủ nhà trọ (CT)**. Khách thuê là dữ liệu được quản lý, không đăng nhập.
- Hiện trạng: ● đã có, ◐ một phần, ○ chưa có, ＋ đề xuất thêm. Chi tiết ở tài liệu 02.
- Thêm, sửa, ngừng sử dụng gộp trong một chức năng "Quản lý…". Chỉ tách khi mỗi thao tác là một sự kiện nghiệp vụ riêng, ví dụ hủy hóa đơn.
- Lọc theo tháng, quý, năm, cơ sở và xuất tệp là tùy chọn của mọi báo cáo, không phải chức năng riêng.

Tổng cộng: 9 phân hệ, 70 chức năng lá. GĐ1 có 39, GĐ2 có 31.

## 2. Cây chức năng

### 1. Quản lý tài khoản

- 1.1 Đăng nhập, đăng xuất — GĐ1 ●
- 1.2 Cập nhật hồ sơ và mật khẩu — GĐ1 ○
- 1.3 Theo dõi nhật ký thao tác — GĐ2 ○

### 2. Quản lý cơ sở và phòng trọ

- 2.1 Quản lý cơ sở
  - 2.1.1 Cập nhật thông tin cơ sở — GĐ1 ◐
  - 2.1.2 Thiết lập tài khoản nhận tiền — GĐ1 ●
  - 2.1.3 Mở, ngừng hoạt động cơ sở — GĐ2 ○
  - 2.1.4 Quản lý tòa nhà, tầng — GĐ2 ○
- 2.2 Quản lý phòng
  - 2.2.1 Quản lý loại phòng — GĐ2 ○
  - 2.2.2 Quản lý hồ sơ phòng — GĐ1 ●
  - 2.2.3 Theo dõi trạng thái phòng — GĐ1 ◐
- 2.3 Quản lý tài sản trong phòng
  - 2.3.1 Khai báo tài sản, thiết bị — GĐ2 ○
  - 2.3.2 Kiểm kê tình trạng tài sản — GĐ2 ○

### 3. Quản lý khách thuê

- 3.1 Quản lý hồ sơ khách thuê
  - 3.1.1 Quản lý thông tin khách thuê — GĐ1 ◐
  - 3.1.2 Lưu trữ giấy tờ tùy thân — GĐ2 ◐
- 3.2 Quản lý người ở cùng
  - 3.2.1 Đăng ký người ở cùng — GĐ1 ○
  - 3.2.2 Kết thúc ở cùng — GĐ1 ○
- 3.3 Theo dõi khai báo tạm trú — GĐ2 ○

### 4. Quản lý hợp đồng thuê

- 4.1 Lập hợp đồng
  - 4.1.1 Ghi nhận giữ chỗ phòng — GĐ2 ＋
  - 4.1.2 Lập hợp đồng thuê — GĐ1 ●
  - 4.1.3 Xuất hợp đồng PDF — GĐ1 ○
- 4.2 Quản lý tiền cọc và tạm ứng
  - 4.2.1 Ghi nhận thu cọc và tạm ứng — GĐ1 ◐
  - 4.2.2 Theo dõi số dư cọc và tạm ứng — GĐ1 ◐
  - 4.2.3 Hoàn trả, khấu trừ tiền cọc — GĐ1 ◐
- 4.3 Gia hạn và thay đổi hợp đồng
  - 4.3.1 Theo dõi hợp đồng sắp hết hạn — GĐ1 ◐
  - 4.3.2 Gia hạn hợp đồng — GĐ1 ●
  - 4.3.3 Xác nhận không gia hạn — GĐ1 ●
  - 4.3.4 Cập nhật điều khoản hợp đồng — GĐ1 ○
  - 4.3.5 Chuyển phòng — GĐ2 ○
- 4.4 Bàn giao và thanh lý hợp đồng
  - 4.4.1 Lập biên bản bàn giao phòng — GĐ2 ○
  - 4.4.2 Thanh lý hợp đồng — GĐ1 ◐
- 4.5 Tra cứu lịch sử thuê — GĐ1 ◐

### 5. Quản lý điện, nước và dịch vụ

- 5.1 Quản lý dịch vụ và đơn giá
  - 5.1.1 Quản lý danh mục dịch vụ — GĐ1 ○
  - 5.1.2 Thiết lập đơn giá — GĐ1 ◐
  - 5.1.3 Đăng ký dịch vụ cho phòng — GĐ1 ＋
- 5.2 Quản lý chỉ số điện, nước
  - 5.2.1 Ghi chỉ số định kỳ — GĐ1 ●
  - 5.2.2 Điều chỉnh chỉ số ghi sai — GĐ1 ○
  - 5.2.3 Cảnh báo chỉ số bất thường — GĐ2 ◐
  - 5.2.4 Ghi nhận thay đồng hồ — GĐ2 ＋
  - 5.2.5 Tra cứu lịch sử chỉ số — GĐ1 ◐

### 6. Quản lý hóa đơn và thanh toán

- 6.1 Quản lý hóa đơn
  - 6.1.1 Lập hóa đơn định kỳ — GĐ1 ●
  - 6.1.2 Lập hóa đơn tất toán — GĐ1 ＋
  - 6.1.3 Hủy hóa đơn — GĐ1 ●
  - 6.1.4 Điều chỉnh hóa đơn đã thu — GĐ2 ○
  - 6.1.5 Tra cứu hóa đơn — GĐ1 ●
  - 6.1.6 Xuất hóa đơn PDF — GĐ1 ●
- 6.2 Quản lý thanh toán
  - 6.2.1 Ghi nhận thu tiền mặt — GĐ1 ●
  - 6.2.2 Tạo mã QR thanh toán — GĐ1 ●
  - 6.2.3 Xác nhận chuyển khoản — GĐ1 ◐
  - 6.2.4 Hủy khoản thu ghi nhầm — GĐ1 ＋
  - 6.2.5 Tra cứu lịch sử thanh toán — GĐ1 ◐
- 6.3 Quản lý công nợ
  - 6.3.1 Theo dõi công nợ — GĐ1 ◐
  - 6.3.2 Theo dõi hóa đơn quá hạn — GĐ1 ◐

### 7. Quản lý thu chi

- 7.1 Quản lý danh mục thu chi — GĐ2 ○
- 7.2 Lập phiếu thu — GĐ2 ○
- 7.3 Lập phiếu chi — GĐ2 ○
- 7.4 Theo dõi sổ quỹ — GĐ2 ○

### 8. Quản lý vận hành và bảo trì

- 8.1 Quản lý sửa chữa
  - 8.1.1 Ghi nhận yêu cầu sửa chữa — GĐ2 ○
  - 8.1.2 Giao việc cho thợ — GĐ2 ○
  - 8.1.3 Cập nhật tiến độ và kết quả — GĐ2 ○
- 8.2 Tra cứu lịch sử bảo trì — GĐ2 ○
- 8.3 Quản lý thông báo
  - 8.3.1 Soạn thông báo cho khách thuê — GĐ2 ○
  - 8.3.2 Thiết lập nhắc việc — GĐ2 ○

### 9. Báo cáo và thống kê

- 9.1 Theo dõi tổng quan — GĐ1 ◐
- 9.2 Thống kê vận hành
  - 9.2.1 Thống kê tỷ lệ lấp đầy — GĐ2 ○
  - 9.2.2 Thống kê khách thuê và hợp đồng — GĐ2 ○
  - 9.2.3 Thống kê tiêu thụ điện, nước — GĐ2 ○
- 9.3 Thống kê tài chính
  - 9.3.1 Thống kê doanh thu — GĐ2 ○
  - 9.3.2 Thống kê chi phí — GĐ2 ○
  - 9.3.3 Thống kê lợi nhuận — GĐ2 ○
  - 9.3.4 Thống kê công nợ — GĐ2 ○

## 3. Danh mục chức năng tổng thể

| Mã chức năng | Tên chức năng | Chức năng cha | Actor | Mô tả | Giai đoạn |
|---|---|---|---|---|---|
| 0 | Hệ thống quản lý nhà trọ | | | Nút gốc | |
| **1** | **Quản lý tài khoản** | 0 | CT | Nhóm chức năng | GĐ1, 2 |
| 1.1 | Đăng nhập, đăng xuất | 1 | CT | Xác nhận chủ nhà trọ trước khi vào hệ thống | GĐ1 |
| 1.2 | Cập nhật hồ sơ và mật khẩu | 1 | CT | Sửa thông tin cá nhân, đổi mật khẩu, lấy lại mật khẩu khi quên | GĐ1 |
| 1.3 | Theo dõi nhật ký thao tác | 1 | CT | Tra cứu đã thay đổi gì, lúc nào | GĐ2 |
| **2** | **Quản lý cơ sở và phòng trọ** | 0 | CT | Nhóm chức năng | GĐ1, 2 |
| **2.1** | **Quản lý cơ sở** | 2 | CT | Nhóm chức năng | GĐ1, 2 |
| 2.1.1 | Cập nhật thông tin cơ sở | 2.1 | CT | Tên, điện thoại, địa chỉ in trên chứng từ | GĐ1 |
| 2.1.2 | Thiết lập tài khoản nhận tiền | 2.1 | CT | Ngân hàng, số tài khoản dùng để tạo mã QR | GĐ1 |
| 2.1.3 | Mở, ngừng hoạt động cơ sở | 2.1 | CT | Thêm cơ sở mới, ngừng cơ sở không còn kinh doanh | GĐ2 |
| 2.1.4 | Quản lý tòa nhà, tầng | 2.1 | CT | Chia cơ sở thành tòa, tầng để lọc và ghi chỉ số theo tuyến | GĐ2 |
| **2.2** | **Quản lý phòng** | 2 | CT | Nhóm chức năng | GĐ1, 2 |
| 2.2.1 | Quản lý loại phòng | 2.2 | CT | Nhóm phòng cùng tiêu chuẩn và mức giá | GĐ2 |
| 2.2.2 | Quản lý hồ sơ phòng | 2.2 | CT | Thêm, sửa, ngừng sử dụng phòng; gồm diện tích và giá niêm yết | GĐ1 |
| 2.2.3 | Theo dõi trạng thái phòng | 2.2 | CT | Trống, đang thuê, đang sửa chữa | GĐ1 |
| **2.3** | **Quản lý tài sản trong phòng** | 2 | CT | Nhóm chức năng | GĐ2 |
| 2.3.1 | Khai báo tài sản, thiết bị | 2.3 | CT | Danh sách đồ đạc, thiết bị theo phòng, kèm giá trị đền bù | GĐ2 |
| 2.3.2 | Kiểm kê tình trạng tài sản | 2.3 | CT | Ghi nhận còn, hỏng, mất tại một thời điểm | GĐ2 |
| **3** | **Quản lý khách thuê** | 0 | CT | Nhóm chức năng | GĐ1, 2 |
| **3.1** | **Quản lý hồ sơ khách thuê** | 3 | CT | Nhóm chức năng | GĐ1, 2 |
| 3.1.1 | Quản lý thông tin khách thuê | 3.1 | CT | Họ tên, điện thoại, số CCCD, liên hệ khẩn cấp | GĐ1 |
| 3.1.2 | Lưu trữ giấy tờ tùy thân | 3.1 | CT | Ảnh giấy tờ, ngày cấp, nơi cấp | GĐ2 |
| **3.2** | **Quản lý người ở cùng** | 3 | CT | Nhóm chức năng | GĐ1 |
| 3.2.1 | Đăng ký người ở cùng | 3.2 | CT | Thêm người ở vào hợp đồng, kèm ngày bắt đầu ở | GĐ1 |
| 3.2.2 | Kết thúc ở cùng | 3.2 | CT | Ghi ngày rời đi, giữ lại lịch sử | GĐ1 |
| 3.3 | Theo dõi khai báo tạm trú | 3 | CT | Tình trạng khai báo và thời hạn tạm trú của từng người ở | GĐ2 |
| **4** | **Quản lý hợp đồng thuê** | 0 | CT | Nhóm chức năng | GĐ1, 2 |
| **4.1** | **Lập hợp đồng** | 4 | CT | Nhóm chức năng | GĐ1, 2 |
| 4.1.1 | Ghi nhận giữ chỗ phòng | 4.1 | CT | Giữ phòng cho khách trước khi ký, có thể kèm tiền giữ chỗ | GĐ2 |
| 4.1.2 | Lập hợp đồng thuê | 4.1 | CT | Chọn phòng, khách, thời hạn, giá thuê, cọc và tạm ứng | GĐ1 |
| 4.1.3 | Xuất hợp đồng PDF | 4.1 | CT | In hợp đồng để hai bên ký | GĐ1 |
| **4.2** | **Quản lý tiền cọc và tạm ứng** | 4 | CT | Nhóm chức năng | GĐ1 |
| 4.2.1 | Ghi nhận thu cọc và tạm ứng | 4.2 | CT | Số tiền, ngày thu, hình thức thu khi ký hợp đồng | GĐ1 |
| 4.2.2 | Theo dõi số dư cọc và tạm ứng | 4.2 | CT | Còn giữ bao nhiêu, đã trừ vào kỳ nào | GĐ1 |
| 4.2.3 | Hoàn trả, khấu trừ tiền cọc | 4.2 | CT | Quyết toán cọc và tạm ứng khi kết thúc hợp đồng | GĐ1 |
| **4.3** | **Gia hạn và thay đổi hợp đồng** | 4 | CT | Nhóm chức năng | GĐ1, 2 |
| 4.3.1 | Theo dõi hợp đồng sắp hết hạn | 4.3 | CT | Danh sách hợp đồng còn từ 30 ngày trở xuống và hợp đồng đã quá hạn | GĐ1 |
| 4.3.2 | Gia hạn hợp đồng | 4.3 | CT | Đổi ngày kết thúc và giá thuê, giữ nguyên cọc và tạm ứng | GĐ1 |
| 4.3.3 | Xác nhận không gia hạn | 4.3 | CT | Chốt khách sẽ rời đi, bắt đầu trừ tạm ứng vào tiền phòng | GĐ1 |
| 4.3.4 | Cập nhật điều khoản hợp đồng | 4.3 | CT | Sửa sai hoặc ghi phụ lục khi hai bên thỏa thuận lại | GĐ1 |
| 4.3.5 | Chuyển phòng | 4.3 | CT | Chuyển khách sang phòng khác, mang theo cọc và công nợ | GĐ2 |
| **4.4** | **Bàn giao và thanh lý hợp đồng** | 4 | CT | Nhóm chức năng | GĐ1, 2 |
| 4.4.1 | Lập biên bản bàn giao phòng | 4.4 | CT | Tình trạng phòng, tài sản, chỉ số khi nhận và khi trả phòng | GĐ2 |
| 4.4.2 | Thanh lý hợp đồng | 4.4 | CT | Chốt công nợ, kết thúc hợp đồng, trả phòng về trạng thái trống | GĐ1 |
| 4.5 | Tra cứu lịch sử thuê | 4 | CT | Ai đã thuê phòng nào, từ khi nào đến khi nào | GĐ1 |
| **5** | **Quản lý điện, nước và dịch vụ** | 0 | CT | Nhóm chức năng | GĐ1, 2 |
| **5.1** | **Quản lý dịch vụ và đơn giá** | 5 | CT | Nhóm chức năng | GĐ1 |
| 5.1.1 | Quản lý danh mục dịch vụ | 5.1 | CT | Khai báo dịch vụ và cách tính phí | GĐ1 |
| 5.1.2 | Thiết lập đơn giá | 5.1 | CT | Đơn giá điện, nước, dịch vụ kèm ngày bắt đầu áp dụng | GĐ1 |
| 5.1.3 | Đăng ký dịch vụ cho phòng | 5.1 | CT | Phòng nào dùng dịch vụ gì, số lượng bao nhiêu | GĐ1 |
| **5.2** | **Quản lý chỉ số điện, nước** | 5 | CT | Nhóm chức năng | GĐ1, 2 |
| 5.2.1 | Ghi chỉ số định kỳ | 5.2 | CT | Nhập số điện, nước mới của tất cả phòng đang thuê trong kỳ | GĐ1 |
| 5.2.2 | Điều chỉnh chỉ số ghi sai | 5.2 | CT | Sửa chỉ số khi chưa lập hóa đơn; đã lập thì phải hủy hóa đơn trước | GĐ1 |
| 5.2.3 | Cảnh báo chỉ số bất thường | 5.2 | CT | Báo khi mức tiêu thụ lệch nhiều so với các kỳ trước | GĐ2 |
| 5.2.4 | Ghi nhận thay đồng hồ | 5.2 | CT | Chốt số đồng hồ cũ và nhận số đầu của đồng hồ mới | GĐ2 |
| 5.2.5 | Tra cứu lịch sử chỉ số | 5.2 | CT | Chỉ số và mức tiêu thụ qua các kỳ | GĐ1 |
| **6** | **Quản lý hóa đơn và thanh toán** | 0 | CT | Nhóm chức năng | GĐ1, 2 |
| **6.1** | **Quản lý hóa đơn** | 6 | CT | Nhóm chức năng | GĐ1, 2 |
| 6.1.1 | Lập hóa đơn định kỳ | 6.1 | CT | Tổng hợp tiền phòng, điện, nước, dịch vụ, phí khác, giảm trừ | GĐ1 |
| 6.1.2 | Lập hóa đơn tất toán | 6.1 | CT | Hóa đơn cuối khi khách trả phòng giữa kỳ | GĐ1 |
| 6.1.3 | Hủy hóa đơn | 6.1 | CT | Hủy hóa đơn lập nhầm khi chưa thu tiền | GĐ1 |
| 6.1.4 | Điều chỉnh hóa đơn đã thu | 6.1 | CT | Ghi khoản chênh lệch thay vì sửa hóa đơn cũ | GĐ2 |
| 6.1.5 | Tra cứu hóa đơn | 6.1 | CT | Danh sách, chi tiết và trạng thái hóa đơn | GĐ1 |
| 6.1.6 | Xuất hóa đơn PDF | 6.1 | CT | In hoặc gửi phiếu tính tiền cho khách | GĐ1 |
| **6.2** | **Quản lý thanh toán** | 6 | CT | Nhóm chức năng | GĐ1 |
| 6.2.1 | Ghi nhận thu tiền mặt | 6.2 | CT | Thu đủ hoặc thu một phần bằng tiền mặt | GĐ1 |
| 6.2.2 | Tạo mã QR thanh toán | 6.2 | CT | Mã chuyển khoản điền sẵn số tiền còn thiếu và mã hóa đơn | GĐ1 |
| 6.2.3 | Xác nhận chuyển khoản | 6.2 | CT | Chủ nhà trọ tự kiểm tra tài khoản ngân hàng, nhập mã giao dịch và số tiền rồi xác nhận | GĐ1 |
| 6.2.4 | Hủy khoản thu ghi nhầm | 6.2 | CT | Hủy khoản thu kèm lý do, trả lại công nợ | GĐ1 |
| 6.2.5 | Tra cứu lịch sử thanh toán | 6.2 | CT | Các lần nộp tiền theo hóa đơn, phòng, khách | GĐ1 |
| **6.3** | **Quản lý công nợ** | 6 | CT | Nhóm chức năng | GĐ1 |
| 6.3.1 | Theo dõi công nợ | 6.3 | CT | Số tiền còn nợ theo phòng, khách | GĐ1 |
| 6.3.2 | Theo dõi hóa đơn quá hạn | 6.3 | CT | Hóa đơn chưa thu đủ sau hạn thanh toán | GĐ1 |
| **7** | **Quản lý thu chi** | 0 | CT | Nhóm chức năng | GĐ2 |
| 7.1 | Quản lý danh mục thu chi | 7 | CT | Phân loại khoản thu, chi (vận hành, sửa chữa, thuế…) | GĐ2 |
| 7.2 | Lập phiếu thu | 7 | CT | Khoản thu ngoài hóa đơn và ngoài tiền cọc | GĐ2 |
| 7.3 | Lập phiếu chi | 7 | CT | Chi vận hành, sửa chữa, hoàn cọc | GĐ2 |
| 7.4 | Theo dõi sổ quỹ | 7 | CT | Tiền vào, ra và số dư theo tiền mặt, tài khoản | GĐ2 |
| **8** | **Quản lý vận hành và bảo trì** | 0 | CT | Nhóm chức năng | GĐ2 |
| **8.1** | **Quản lý sửa chữa** | 8 | CT | Nhóm chức năng | GĐ2 |
| 8.1.1 | Ghi nhận yêu cầu sửa chữa | 8.1 | CT | Ghi lại sự cố do khách báo hoặc tự phát hiện | GĐ2 |
| 8.1.2 | Giao việc cho thợ | 8.1 | CT | Chọn thợ, hẹn ngày sửa, chi phí dự kiến | GĐ2 |
| 8.1.3 | Cập nhật tiến độ và kết quả | 8.1 | CT | Đang làm, hoàn thành, chi phí, bên chịu phí | GĐ2 |
| 8.2 | Tra cứu lịch sử bảo trì | 8 | CT | Các lần sửa chữa theo phòng, theo thiết bị | GĐ2 |
| **8.3** | **Quản lý thông báo** | 8 | CT | Nhóm chức năng | GĐ2 |
| 8.3.1 | Soạn thông báo cho khách thuê | 8.3 | CT | Soạn sẵn nội dung nhắc nợ, thông báo chung để in hoặc tự gửi | GĐ2 |
| 8.3.2 | Thiết lập nhắc việc | 8.3 | CT | Tự nhắc chủ nhà trọ: đến kỳ ghi số, hóa đơn quá hạn, hợp đồng sắp hết hạn | GĐ2 |
| **9** | **Báo cáo và thống kê** | 0 | CT | Nhóm chức năng | GĐ1, 2 |
| 9.1 | Theo dõi tổng quan | 9 | CT | Tình trạng phòng, công nợ, việc cần xử lý trong ngày | GĐ1 |
| **9.2** | **Thống kê vận hành** | 9 | CT | Nhóm chức năng | GĐ2 |
| 9.2.1 | Thống kê tỷ lệ lấp đầy | 9.2 | CT | Tỷ lệ phòng có khách theo thời gian | GĐ2 |
| 9.2.2 | Thống kê khách thuê và hợp đồng | 9.2 | CT | Khách mới, khách rời đi, hợp đồng theo trạng thái | GĐ2 |
| 9.2.3 | Thống kê tiêu thụ điện, nước | 9.2 | CT | Mức dùng theo phòng, theo kỳ | GĐ2 |
| **9.3** | **Thống kê tài chính** | 9 | CT | Nhóm chức năng | GĐ2 |
| 9.3.1 | Thống kê doanh thu | 9.3 | CT | Doanh thu phát sinh và tiền thực thu, trình bày tách riêng | GĐ2 |
| 9.3.2 | Thống kê chi phí | 9.3 | CT | Theo loại chi, cơ sở, thời gian | GĐ2 |
| 9.3.3 | Thống kê lợi nhuận | 9.3 | CT | Doanh thu trừ chi phí | GĐ2 |
| 9.3.4 | Thống kê công nợ | 9.3 | CT | Nợ theo thời gian quá hạn, theo cơ sở | GĐ2 |

## 4. Khác gì so với 9 phân hệ bạn đưa ra

Giữ 9 phân hệ, đổi tên phân hệ 1 thành Quản lý tài khoản. Các mục sau được bỏ, gộp hoặc chuyển.

| Mục ban đầu | Đặt tại | Lý do |
|---|---|---|
| Trang thiết bị trong phòng (phân hệ 2); tài sản, thiết bị (phân hệ 8) | 2.3 | Cùng một đối tượng. Phân hệ 8 chỉ xử lý sự cố và sửa chữa |
| Lịch sử sử dụng phòng (2), lịch sử thuê (3), lịch sử hợp đồng (4) | 4.5 | Cùng đọc từ hợp đồng, chỉ khác cách lọc |
| Tính tiền điện, nước, dịch vụ (5) | 6.1.1 | Là bước của việc lập hóa đơn, không phải chức năng độc lập |
| Tổng hợp doanh thu, chi phí, lợi nhuận (7) | 9.3 | Trùng với phân hệ báo cáo. Phân hệ 7 chỉ giữ chứng từ và sổ quỹ |
| Chi phí vận hành, chi phí sửa chữa (7) | 7.1, 7.3 | Là loại chi trong danh mục |
| Theo dõi quá trình vào ở và trả phòng (3) | 4.4 | Gắn với hợp đồng |
| Quản lý giá thuê (2) | 2.2.2, 4.1.2 | Giá niêm yết thuộc phòng; giá thực thuê thuộc hợp đồng |
| Báo cáo theo tháng, quý, năm, theo cơ sở; xuất báo cáo (9) | Tùy chọn của 9.2, 9.3 | Là cách xem, không phải nghiệp vụ |
| Quản lý vai trò, phân quyền, trạng thái tài khoản, phạm vi theo cơ sở (1) | Bỏ | Chỉ có một người dùng là chủ nhà trọ |
| Tiếp nhận yêu cầu từ người thuê; phân công xử lý (8) | 8.1.1, 8.1.2 | Khách báo ngoài hệ thống, chủ nhà trọ ghi lại rồi giao cho thợ |
| Quản lý thông báo (8) | 8.3 | Soạn sẵn nội dung để chủ nhà trọ tự gửi, và nhắc việc cho chính chủ nhà trọ |
| Cổng thông tin người thuê (GĐ2) | Bỏ | Người thuê không dùng hệ thống |
| Quản trị nền tảng, gói dịch vụ, thuê bao (GĐ3) | Bỏ | Không phát triển theo hướng SaaS |
| Mở rộng tích hợp thanh toán (GĐ3) | Bỏ, thay bằng 6.2.3 | Kết nối ngân hàng có rủi ro bảo mật; chủ nhà trọ tự kiểm tra tài khoản rồi xác nhận |

Chức năng đề xuất thêm, đã được duyệt: 4.1.1 Ghi nhận giữ chỗ phòng, 5.1.3 Đăng ký dịch vụ cho phòng, 5.2.4 Ghi nhận thay đồng hồ, 6.1.2 Lập hóa đơn tất toán, 6.2.4 Hủy khoản thu ghi nhầm.

Chức năng có trong mã nguồn nhưng danh sách của bạn chưa nhắc: 2.1.2 Thiết lập tài khoản nhận tiền, 4.3.3 Xác nhận không gia hạn, 6.1.3 Hủy hóa đơn, và phần tạm ứng trong 4.2.

## 5. Kiểm tra bao phủ 9 quy trình

Chi tiết từng bước ở tài liệu 04.

| Quy trình | Chức năng hỗ trợ |
|---|---|
| 1. Tiếp nhận khách thuê mới | 2.2.3, 3.1.1, 3.2.1, 4.1.1, 4.1.2, 4.1.3, 4.2.1, 4.2.2, 4.4.1, 5.1.3 |
| 2. Quản lý khách ở cùng | 3.2.1, 3.2.2, 3.3, 4.5, 5.1.3 |
| 3. Lập hóa đơn định kỳ | 5.1.2, 5.1.3, 5.2.1, 5.2.2, 5.2.4, 6.1.1, 6.1.3, 6.1.6, 6.2.2, 6.3.1, 6.3.2 |
| 4. Thanh toán hóa đơn | 6.1.3, 6.1.6, 6.2.1, 6.2.2, 6.2.3, 6.2.4, 6.2.5, 6.3.1 |
| 5. Gia hạn hợp đồng | 4.1.3, 4.2.1, 4.3.1, 4.3.2, 4.3.3, 4.3.4 |
| 6. Chuyển phòng (GĐ2) | 4.2.1, 4.2.3, 4.3.5, 4.4.1, 5.2.1, 6.1.2 |
| 7. Trả phòng và thanh lý hợp đồng | 2.2.3, 2.3.2, 4.2.3, 4.4.1, 4.4.2, 5.2.1, 6.1.2, 6.3.1 |
| 8. Xử lý yêu cầu sửa chữa (GĐ2) | 6.1.1, 7.3, 8.1.1, 8.1.2, 8.1.3, 8.2 |
| 9. Quản lý nhiều cơ sở (GĐ2) | 2.1.1, 2.1.2, 2.1.3, 2.1.4, 2.2.2, 5.1.2, 9.2.1, 9.3.1 |

## 6. Actor và phạm vi dữ liệu

| Đối tượng | Có dùng hệ thống không | Ghi chú |
|---|---|---|
| Chủ nhà trọ | Có, là người dùng duy nhất | Dùng mọi chức năng, thấy dữ liệu của mọi cơ sở |
| Khách thuê, người ở cùng | Không | Là dữ liệu do chủ nhà trọ nhập và quản lý. Hóa đơn, mã QR, thông báo được chủ nhà trọ in hoặc tự gửi |
| Ngân hàng | Không | Hệ thống không kết nối. Chủ nhà trọ xem tiền về trên ứng dụng ngân hàng của mình |

Vì chỉ có một vai trò nên không cần ma trận phân quyền; tài liệu 07 trong kế hoạch ban đầu không còn cần thiết.

## 7. Giai đoạn phát triển

**GĐ1 – MVP.** Đồng ý với định hướng của bạn, có ba điều chỉnh:

- Thêm: đăng ký dịch vụ cho phòng, hóa đơn tất toán, hủy khoản thu ghi nhầm, theo dõi quá hạn, người ở cùng. Thiếu các mục này thì chủ nhà trọ phải ghi sổ bên ngoài.
- Đẩy sang GĐ2: loại phòng, ảnh giấy tờ, chuyển phòng, biên bản bàn giao, điều chỉnh hóa đơn đã thu. Đều có cách làm tạm trong MVP.
- Sửa các lỗi thuộc Đợt 0 ở tài liệu 08 trước khi thêm chức năng mới.

**GĐ2 – Vận hành nâng cao.** Làm theo thứ tự: nhiều cơ sở (2.1.3) → tài sản và bàn giao → sửa chữa → thu chi → báo cáo → nhắc việc. Thu chi phải có trước thống kê chi phí và lợi nhuận.

**GĐ3** không còn, vì cả hướng SaaS và kết nối ngân hàng đều đã bỏ.

## 8. Quyết định nền tảng nên chốt từ MVP

Những điểm này sửa sau sẽ phải chuyển đổi dữ liệu, nên làm ngay dù chưa có chức năng tương ứng.

1. Mọi phòng, đơn giá, tài khoản nhận tiền đều thuộc một cơ sở. MVP chỉ tạo sẵn một cơ sở.
2. Chỉ số điện nước gắn với phòng, không gắn với hợp đồng.
3. Đơn giá và giá thuê lưu theo ngày hiệu lực, không ghi đè.
4. Hóa đơn chỉ chứa phát sinh của kỳ. Nợ kỳ trước chỉ để hiển thị, không cộng vào tổng của hóa đơn mới.
5. Mọi khoản tiền vào, ra đều có bản ghi riêng và loại rõ ràng: thu hóa đơn, thu cọc, thu tạm ứng, hoàn cọc, chi. Nhờ vậy tách được doanh thu với tiền thực thu.
6. Hợp đồng có danh sách người ở, trong đó một người đại diện.
7. Chứng từ tiền không xóa, chỉ hủy kèm lý do và thời điểm.
8. Chỉ dùng một loại cơ sở dữ liệu.

## 9. Danh sách sơ đồ

Các tệp nằm trong thư mục `diagrams/`, mở và sửa bằng diagrams.net. Ảnh PNG cùng tên nằm trong `diagrams/png/` để chèn vào báo cáo và slide.

| Sơ đồ | Tệp | Số chức năng lá |
|---|---|---|
| Đầy đủ, một trang | `BFD_Day_du.drawio` | 70 |
| Tổng thể | `BFD_00_Tong_the.drawio` | 9 phân hệ |
| 1. Quản lý tài khoản | `BFD_01_Tai_khoan.drawio` | 3 |
| 2. Quản lý cơ sở và phòng trọ | `BFD_02_Co_so_phong_tro.drawio` | 9 |
| 3. Quản lý khách thuê | `BFD_03_Khach_thue.drawio` | 5 |
| 4. Quản lý hợp đồng thuê | `BFD_04_Hop_dong_thue.drawio` | 14 |
| 5. Quản lý điện, nước và dịch vụ | `BFD_05_Dien_nuoc_dich_vu.drawio` | 8 |
| 6. Quản lý hóa đơn và thanh toán | `BFD_06_Hoa_don_thanh_toan.drawio` | 13 |
| 7. Quản lý thu chi | `BFD_07_Thu_chi.drawio` | 4 |
| 8. Quản lý vận hành và bảo trì | `BFD_08_Van_hanh_bao_tri.drawio` | 6 |
| 9. Báo cáo và thống kê | `BFD_09_Bao_cao_thong_ke.drawio` | 8 |

Màu sắc: nền xanh đậm là phân hệ, nền xanh vừa là nhóm chức năng, nền xanh nhạt là GĐ1, nền trắng là GĐ2.

Bản Mermaid để kiểm tra cấu trúc: `diagrams/BFD_Mermaid.md`.

Sơ đồ luồng dữ liệu (DFD) mô tả ở tài liệu 10.
