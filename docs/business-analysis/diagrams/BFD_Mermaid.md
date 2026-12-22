# BFD dạng Mermaid

Dùng để kiểm tra cấu trúc logic. Bản chính để chỉnh sửa là các tệp `.drawio` cùng thư mục.

## Tổng thể

```mermaid
flowchart TD
  R["Hệ thống quản lý nhà trọ"]
  R --- N1["1. Quản lý tài khoản"]
  R --- N2["2. Quản lý cơ sở và phòng trọ"]
  R --- N3["3. Quản lý khách thuê"]
  R --- N4["4. Quản lý hợp đồng thuê"]
  R --- N5["5. Quản lý điện, nước và dịch vụ"]
  R --- N6["6. Quản lý hóa đơn và thanh toán"]
  R --- N7["7. Quản lý thu chi"]
  R --- N8["8. Quản lý vận hành và bảo trì"]
  R --- N9["9. Báo cáo và thống kê"]
```

## 1. Quản lý tài khoản

```mermaid
flowchart LR
  N1["1. Quản lý tài khoản"]
  N1 --- N1_1["1.1 Đăng nhập, đăng xuất"]
  N1 --- N1_2["1.2 Cập nhật hồ sơ và mật khẩu"]
  N1 --- N1_3["1.3 Theo dõi nhật ký thao tác"]
```

## 2. Quản lý cơ sở và phòng trọ

```mermaid
flowchart LR
  N2["2. Quản lý cơ sở và phòng trọ"]
  N2 --- N2_1["2.1 Quản lý cơ sở"]
  N2_1 --- N2_1_1["2.1.1 Cập nhật thông tin cơ sở"]
  N2_1 --- N2_1_2["2.1.2 Thiết lập tài khoản nhận tiền"]
  N2_1 --- N2_1_3["2.1.3 Mở, ngừng hoạt động cơ sở"]
  N2_1 --- N2_1_4["2.1.4 Quản lý tòa nhà, tầng"]
  N2 --- N2_2["2.2 Quản lý phòng"]
  N2_2 --- N2_2_1["2.2.1 Quản lý loại phòng"]
  N2_2 --- N2_2_2["2.2.2 Quản lý hồ sơ phòng"]
  N2_2 --- N2_2_3["2.2.3 Theo dõi trạng thái phòng"]
  N2 --- N2_3["2.3 Quản lý tài sản trong phòng"]
  N2_3 --- N2_3_1["2.3.1 Khai báo tài sản, thiết bị"]
  N2_3 --- N2_3_2["2.3.2 Kiểm kê tình trạng tài sản"]
```

## 3. Quản lý khách thuê

```mermaid
flowchart LR
  N3["3. Quản lý khách thuê"]
  N3 --- N3_1["3.1 Quản lý hồ sơ khách thuê"]
  N3_1 --- N3_1_1["3.1.1 Quản lý thông tin khách thuê"]
  N3_1 --- N3_1_2["3.1.2 Lưu trữ giấy tờ tùy thân"]
  N3 --- N3_2["3.2 Quản lý người ở cùng"]
  N3_2 --- N3_2_1["3.2.1 Đăng ký người ở cùng"]
  N3_2 --- N3_2_2["3.2.2 Kết thúc ở cùng"]
  N3 --- N3_3["3.3 Theo dõi khai báo tạm trú"]
```

## 4. Quản lý hợp đồng thuê

```mermaid
flowchart LR
  N4["4. Quản lý hợp đồng thuê"]
  N4 --- N4_1["4.1 Lập hợp đồng"]
  N4_1 --- N4_1_1["4.1.1 Ghi nhận giữ chỗ phòng"]
  N4_1 --- N4_1_2["4.1.2 Lập hợp đồng thuê"]
  N4_1 --- N4_1_3["4.1.3 Xuất hợp đồng PDF"]
  N4 --- N4_2["4.2 Quản lý tiền cọc và tạm ứng"]
  N4_2 --- N4_2_1["4.2.1 Ghi nhận thu cọc và tạm ứng"]
  N4_2 --- N4_2_2["4.2.2 Theo dõi số dư cọc và tạm ứng"]
  N4_2 --- N4_2_3["4.2.3 Hoàn trả, khấu trừ tiền cọc"]
  N4 --- N4_3["4.3 Gia hạn và thay đổi hợp đồng"]
  N4_3 --- N4_3_1["4.3.1 Theo dõi hợp đồng sắp hết hạn"]
  N4_3 --- N4_3_2["4.3.2 Gia hạn hợp đồng"]
  N4_3 --- N4_3_3["4.3.3 Xác nhận không gia hạn"]
  N4_3 --- N4_3_4["4.3.4 Cập nhật điều khoản hợp đồng"]
  N4_3 --- N4_3_5["4.3.5 Chuyển phòng"]
  N4 --- N4_4["4.4 Bàn giao và thanh lý hợp đồng"]
  N4_4 --- N4_4_1["4.4.1 Lập biên bản bàn giao phòng"]
  N4_4 --- N4_4_2["4.4.2 Thanh lý hợp đồng"]
  N4 --- N4_5["4.5 Tra cứu lịch sử thuê"]
```

## 5. Quản lý điện, nước và dịch vụ

```mermaid
flowchart LR
  N5["5. Quản lý điện, nước và dịch vụ"]
  N5 --- N5_1["5.1 Quản lý dịch vụ và đơn giá"]
  N5_1 --- N5_1_1["5.1.1 Quản lý danh mục dịch vụ"]
  N5_1 --- N5_1_2["5.1.2 Thiết lập đơn giá"]
  N5_1 --- N5_1_3["5.1.3 Đăng ký dịch vụ cho phòng"]
  N5 --- N5_2["5.2 Quản lý chỉ số điện, nước"]
  N5_2 --- N5_2_1["5.2.1 Ghi chỉ số định kỳ"]
  N5_2 --- N5_2_2["5.2.2 Điều chỉnh chỉ số ghi sai"]
  N5_2 --- N5_2_3["5.2.3 Cảnh báo chỉ số bất thường"]
  N5_2 --- N5_2_4["5.2.4 Ghi nhận thay đồng hồ"]
  N5_2 --- N5_2_5["5.2.5 Tra cứu lịch sử chỉ số"]
```

## 6. Quản lý hóa đơn và thanh toán

```mermaid
flowchart LR
  N6["6. Quản lý hóa đơn và thanh toán"]
  N6 --- N6_1["6.1 Quản lý hóa đơn"]
  N6_1 --- N6_1_1["6.1.1 Lập hóa đơn định kỳ"]
  N6_1 --- N6_1_2["6.1.2 Lập hóa đơn tất toán"]
  N6_1 --- N6_1_3["6.1.3 Hủy hóa đơn"]
  N6_1 --- N6_1_4["6.1.4 Điều chỉnh hóa đơn đã thu"]
  N6_1 --- N6_1_5["6.1.5 Tra cứu hóa đơn"]
  N6_1 --- N6_1_6["6.1.6 Xuất hóa đơn PDF"]
  N6 --- N6_2["6.2 Quản lý thanh toán"]
  N6_2 --- N6_2_1["6.2.1 Ghi nhận thu tiền mặt"]
  N6_2 --- N6_2_2["6.2.2 Tạo mã QR thanh toán"]
  N6_2 --- N6_2_3["6.2.3 Xác nhận chuyển khoản"]
  N6_2 --- N6_2_4["6.2.4 Hủy khoản thu ghi nhầm"]
  N6_2 --- N6_2_5["6.2.5 Tra cứu lịch sử thanh toán"]
  N6 --- N6_3["6.3 Quản lý công nợ"]
  N6_3 --- N6_3_1["6.3.1 Theo dõi công nợ"]
  N6_3 --- N6_3_2["6.3.2 Theo dõi hóa đơn quá hạn"]
```

## 7. Quản lý thu chi

```mermaid
flowchart LR
  N7["7. Quản lý thu chi"]
  N7 --- N7_1["7.1 Quản lý danh mục thu chi"]
  N7 --- N7_2["7.2 Lập phiếu thu"]
  N7 --- N7_3["7.3 Lập phiếu chi"]
  N7 --- N7_4["7.4 Theo dõi sổ quỹ"]
```

## 8. Quản lý vận hành và bảo trì

```mermaid
flowchart LR
  N8["8. Quản lý vận hành và bảo trì"]
  N8 --- N8_1["8.1 Quản lý sửa chữa"]
  N8_1 --- N8_1_1["8.1.1 Ghi nhận yêu cầu sửa chữa"]
  N8_1 --- N8_1_2["8.1.2 Giao việc cho thợ"]
  N8_1 --- N8_1_3["8.1.3 Cập nhật tiến độ và kết quả"]
  N8 --- N8_2["8.2 Tra cứu lịch sử bảo trì"]
  N8 --- N8_3["8.3 Quản lý thông báo"]
  N8_3 --- N8_3_1["8.3.1 Soạn thông báo cho khách thuê"]
  N8_3 --- N8_3_2["8.3.2 Thiết lập nhắc việc"]
```

## 9. Báo cáo và thống kê

```mermaid
flowchart LR
  N9["9. Báo cáo và thống kê"]
  N9 --- N9_1["9.1 Theo dõi tổng quan"]
  N9 --- N9_2["9.2 Thống kê vận hành"]
  N9_2 --- N9_2_1["9.2.1 Thống kê tỷ lệ lấp đầy"]
  N9_2 --- N9_2_2["9.2.2 Thống kê khách thuê và hợp đồng"]
  N9_2 --- N9_2_3["9.2.3 Thống kê tiêu thụ điện, nước"]
  N9 --- N9_3["9.3 Thống kê tài chính"]
  N9_3 --- N9_3_1["9.3.1 Thống kê doanh thu"]
  N9_3 --- N9_3_2["9.3.2 Thống kê chi phí"]
  N9_3 --- N9_3_3["9.3.3 Thống kê lợi nhuận"]
  N9_3 --- N9_3_4["9.3.4 Thống kê công nợ"]
```
