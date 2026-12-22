# 10. Mô tả sơ đồ luồng dữ liệu (DFD)

> Bản v1.2, ngày 21/12/2026. Dựng từ BFD ở tài liệu 05 và các quyết định ở tài liệu 09. Chỉ chủ nhà trọ dùng hệ thống; không kết nối ngân hàng. Ngày 22/12/2026 cập nhật cột "Bảng hiện có trong mã nguồn" theo mã nguồn sau Đợt 3; sơ đồ và luồng dữ liệu không đổi.

## 1. Danh sách sơ đồ

| Mức | Tệp trong `diagrams/` | Nội dung |
|---|---|---|
| Ngữ cảnh | `DFD_01_Muc_ngu_canh.drawio` | 1 tiến trình, 1 tác nhân |
| 0 | `DFD_02_Muc_0.drawio` | 9 tiến trình, 9 kho |
| 1 | `DFD_03_Muc_1.drawio` | 9 trang, mỗi trang một tiến trình mức 0 |
| 2 | `DFD_04_Muc_2.drawio` | 9 trang: 4.1, 4.2, 4.3, 4.4, 5.1, 5.2, 6.1, 6.2, 6.3 |

Mức 2 chỉ vẽ cho hợp đồng, điện nước và hóa đơn, vì đây là phần tính tiền và đọc ghi nhiều kho nhất. Các tiến trình còn lại đã đủ rõ ở mức 1.

## 2. Quy ước

- Số tiến trình trùng mã chức năng trong BFD: 4.0 là phân hệ 4, 4.2 là nhóm 4.2, 4.2.3 là chức năng 4.2.3.
- Tên luồng là một cụm danh từ, không ghép bằng dấu phẩy.
- Tác nhân không nối thẳng với kho hoặc với tác nhân khác; kho không nối với kho. Các tiến trình trao đổi dữ liệu qua kho.
- Luồng kho không ghi tên là đọc hoặc ghi chung dữ liệu của kho. Có tên nghĩa là chỉ dùng phần dữ liệu đó.
- Khách thuê không phải tác nhân, vì không trao đổi dữ liệu trực tiếp với hệ thống. Thông tin của khách do chủ nhà trọ nhập; hóa đơn, mã QR, thông báo do chủ nhà trọ nhận rồi gửi cho khách.
- Ngân hàng không phải tác nhân, vì hệ thống không kết nối với ngân hàng. Khách chuyển khoản theo mã QR; chủ nhà trọ kiểm tra tài khoản của mình, nhập mã giao dịch rồi xác nhận ở 6.2.3.
- Kho được vẽ lặp lại để đường không cắt nhau.

## 3. Tác nhân ngoài

| Tác nhân | Vai trò | Giai đoạn |
|---|---|---|
| Chủ nhà trọ | Người dùng duy nhất: nhập mọi dữ liệu và nhận mọi kết quả | GĐ1 |

## 4. Kho dữ liệu

| Kho | Tên | Nội dung | Bảng hiện có trong mã nguồn | Giai đoạn |
|---|---|---|---|---|
| D1 | Tài khoản | Tên đăng nhập, mật khẩu đã mã hóa, hồ sơ của chủ nhà trọ | Users | GĐ1 |
| D2 | Nhật ký thao tác | Thời điểm, đối tượng, nội dung thay đổi | Chưa có | GĐ1 ghi, GĐ2 tra cứu |
| D3 | Cơ sở và phòng | Cơ sở, tòa nhà, tầng, loại phòng, phòng, tài sản, tài khoản nhận tiền | Properties (không còn cột đơn giá), Rooms, RoomAssets | GĐ1 |
| D4 | Khách thuê | Khách thuê, giấy tờ, người ở cùng, tình trạng tạm trú | Tenants; người ở cùng nằm ở ContractOccupants | GĐ1 |
| D5 | Hợp đồng | Hợp đồng, phiếu giữ chỗ, lần gia hạn, phụ lục, biên bản, biến động cọc và tạm ứng | Contracts, ContractChanges, ContractOccupants, HeldMoneyEntries, Handovers, HandoverItems | GĐ1 |
| D6 | Dịch vụ và chỉ số | Loại dịch vụ, đơn giá theo ngày áp dụng, dịch vụ đăng ký, chỉ số, lần thay đồng hồ | ServiceTypes, ServicePrices, ServiceRegistrations, MeterReadings, MeterReadingAdjustments (lần thay đồng hồ chưa có) | GĐ1 |
| D7 | Hóa đơn và thanh toán | Hóa đơn, chi tiết hóa đơn, khoản thu kèm hình thức và mã giao dịch | Invoices, InvoiceDetails, Payments | GĐ1 |
| D8 | Thu chi | Loại thu chi, phiếu thu, phiếu chi | Chưa có | GĐ2 |
| D9 | Bảo trì và thông báo | Yêu cầu sửa chữa, tiến độ, chi phí, thông báo, lịch nhắc | Repairs (phần thông báo, lịch nhắc chưa có) | GĐ2, phần sửa chữa làm sớm theo CR-08 |

### Tiến trình nào đọc, ghi kho nào (mức 0)

| Kho | 1.0 | 2.0 | 3.0 | 4.0 | 5.0 | 6.0 | 7.0 | 8.0 | 9.0 |
|---|---|---|---|---|---|---|---|---|---|
| D1 Tài khoản | Đọc, ghi |  |  |  |  |  |  |  |  |
| D2 Nhật ký thao tác | Đọc, ghi |  |  | Ghi |  | Ghi | Ghi |  |  |
| D3 Cơ sở và phòng |  | Đọc, ghi |  | Đọc, ghi | Đọc | Đọc |  | Đọc | Đọc |
| D4 Khách thuê |  |  | Đọc, ghi | Đọc |  | Đọc |  | Đọc | Đọc |
| D5 Hợp đồng |  | Đọc | Đọc | Đọc, ghi | Đọc | Đọc, ghi | Đọc | Đọc | Đọc |
| D6 Dịch vụ và chỉ số |  |  |  | Đọc | Đọc, ghi | Đọc |  |  | Đọc |
| D7 Hóa đơn và thanh toán |  |  |  | Đọc, ghi | Đọc | Đọc, ghi | Đọc | Đọc | Đọc |
| D8 Thu chi |  |  |  |  |  |  | Đọc, ghi |  | Đọc |
| D9 Bảo trì và thông báo |  |  |  |  |  | Đọc | Đọc | Đọc, ghi |  |

## 5. Cân bằng luồng giữa các mức

Mức ngữ cảnh và mức 0 có cùng 18 luồng tác nhân, trùng tên. Từ mức 0 trở xuống, một luồng tách thành các luồng con như sau. Luồng kho cũng đã được kiểm tra cân bằng.

### Mức 0 xuống mức 1

| Tiến trình | Tác nhân | Chiều | Luồng ở mức trên | Luồng ở mức dưới |
|---|---|---|---|---|
| 1.0 | Chủ nhà trọ | Vào | Thông tin tài khoản | 1.1 Thông tin đăng nhập; 1.2 Thông tin cần cập nhật; 1.3 Điều kiện tra cứu |
| 1.0 | Chủ nhà trọ | Ra | Kết quả xử lý tài khoản | 1.1 Kết quả đăng nhập; 1.2 Kết quả cập nhật; 1.3 Lịch sử thao tác |
| 2.0 | Chủ nhà trọ | Vào | Thông tin nhà trọ | 2.1 Thông tin cơ sở; 2.2 Thông tin phòng; 2.3 Tình trạng tài sản |
| 2.0 | Chủ nhà trọ | Ra | Tình hình nhà trọ | 2.1 Danh sách cơ sở; 2.2 Danh sách phòng; 2.3 Danh sách tài sản |
| 3.0 | Chủ nhà trọ | Vào | Thông tin khách thuê | 3.1 Thông tin cá nhân; 3.2 Thông tin người ở cùng; 3.3 Tình trạng khai báo |
| 3.0 | Chủ nhà trọ | Ra | Hồ sơ khách thuê | 3.1 Hồ sơ cá nhân; 3.2 Danh sách người ở; 3.3 Danh sách cần khai báo |
| 4.0 | Chủ nhà trọ | Vào | Thông tin hợp đồng | 4.1 Thông tin lập hợp đồng; 4.2 Thông tin tiền cọc; 4.3 Yêu cầu thay đổi hợp đồng; 4.4 Thông tin bàn giao phòng; 4.5 Điều kiện tra cứu |
| 4.0 | Chủ nhà trọ | Ra | Hồ sơ hợp đồng | 4.1 Hợp đồng đã lập; 4.2 Kết quả xử lý tiền cọc; 4.3 Kết quả thay đổi hợp đồng; 4.4 Hồ sơ bàn giao phòng; 4.5 Lịch sử thuê |
| 5.0 | Chủ nhà trọ | Vào | Thông tin sử dụng dịch vụ | 5.1 Thông tin dịch vụ; 5.2 Dữ liệu chỉ số |
| 5.0 | Chủ nhà trọ | Ra | Tình hình sử dụng dịch vụ | 5.1 Bảng giá dịch vụ; 5.2 Kết quả xử lý chỉ số |
| 6.0 | Chủ nhà trọ | Vào | Thông tin thu tiền phòng | 6.1 Yêu cầu về hóa đơn; 6.2 Thông tin thanh toán; 6.3 Tiêu chí xem công nợ |
| 6.0 | Chủ nhà trọ | Ra | Kết quả thu tiền phòng | 6.1 Hóa đơn của phòng; 6.2 Kết quả thanh toán; 6.3 Danh sách công nợ |
| 7.0 | Chủ nhà trọ | Vào | Thông tin thu chi | 7.1 Thông tin loại thu chi; 7.2 Thông tin khoản thu khác; 7.3 Thông tin khoản chi; 7.4 Kỳ xem sổ quỹ |
| 7.0 | Chủ nhà trọ | Ra | Tình hình thu chi | 7.1 Danh mục thu chi; 7.2 Phiếu thu; 7.3 Phiếu chi; 7.4 Sổ quỹ |
| 8.0 | Chủ nhà trọ | Vào | Thông tin vận hành | 8.1 Thông tin sửa chữa; 8.2 Điều kiện tra cứu; 8.3 Thiết lập thông báo |
| 8.0 | Chủ nhà trọ | Ra | Kết quả vận hành | 8.1 Tiến độ sửa chữa; 8.2 Lịch sử bảo trì; 8.3 Thông báo cần xử lý |
| 9.0 | Chủ nhà trọ | Vào | Điều kiện thống kê | 9.1 Yêu cầu xem tổng quan; 9.2 Tiêu chí vận hành; 9.3 Kỳ báo cáo tài chính |
| 9.0 | Chủ nhà trọ | Ra | Báo cáo thống kê | 9.1 Số liệu tổng quan; 9.2 Báo cáo vận hành; 9.3 Báo cáo tài chính |

### Mức 1 xuống mức 2

| Tiến trình | Tác nhân | Chiều | Luồng ở mức trên | Luồng ở mức dưới |
|---|---|---|---|---|
| 4.1 | Chủ nhà trọ | Vào | Thông tin lập hợp đồng | 4.1.1 Thông tin giữ chỗ; 4.1.2 Thông tin thuê phòng; 4.1.3 Yêu cầu in hợp đồng |
| 4.1 | Chủ nhà trọ | Ra | Hợp đồng đã lập | 4.1.1 Phiếu giữ chỗ; 4.1.2 Kết quả lập hợp đồng; 4.1.3 Hợp đồng PDF |
| 4.2 | Chủ nhà trọ | Vào | Thông tin tiền cọc | 4.2.1 Thông tin khoản thu ban đầu; 4.2.2 Yêu cầu xem số dư; 4.2.3 Quyết định khấu trừ |
| 4.2 | Chủ nhà trọ | Ra | Kết quả xử lý tiền cọc | 4.2.1 Phiếu xác nhận thu; 4.2.2 Số dư hiện tại; 4.2.3 Kết quả quyết toán cọc |
| 4.3 | Chủ nhà trọ | Vào | Yêu cầu thay đổi hợp đồng | 4.3.1 Khoảng thời gian cần xem; 4.3.2 Thông tin gia hạn; 4.3.3 Quyết định không gia hạn; 4.3.4 Điều khoản thay đổi; 4.3.5 Thông tin chuyển phòng |
| 4.3 | Chủ nhà trọ | Ra | Kết quả thay đổi hợp đồng | 4.3.1 Danh sách đến hạn; 4.3.2 Kết quả gia hạn; 4.3.3 Kết quả xác nhận; 4.3.4 Phụ lục hợp đồng; 4.3.5 Kết quả chuyển phòng |
| 4.4 | Chủ nhà trọ | Vào | Thông tin bàn giao phòng | 4.4.1 Tình trạng bàn giao; 4.4.2 Quyết định thanh lý |
| 4.4 | Chủ nhà trọ | Ra | Hồ sơ bàn giao phòng | 4.4.1 Biên bản bàn giao; 4.4.2 Biên bản thanh lý |
| 5.1 | Chủ nhà trọ | Vào | Thông tin dịch vụ | 5.1.1 Thông tin loại dịch vụ; 5.1.2 Đơn giá áp dụng; 5.1.3 Dịch vụ phòng sử dụng |
| 5.1 | Chủ nhà trọ | Ra | Bảng giá dịch vụ | 5.1.1 Danh mục dịch vụ; 5.1.2 Lịch sử đơn giá; 5.1.3 Danh sách đăng ký dịch vụ |
| 5.2 | Chủ nhà trọ | Vào | Dữ liệu chỉ số | 5.2.1 Chỉ số mới; 5.2.2 Thông tin điều chỉnh; 5.2.4 Thông tin đồng hồ mới; 5.2.5 Điều kiện tra cứu |
| 5.2 | Chủ nhà trọ | Ra | Kết quả xử lý chỉ số | 5.2.1 Kết quả ghi chỉ số; 5.2.2 Kết quả điều chỉnh; 5.2.3 Cảnh báo bất thường; 5.2.4 Kết quả thay đồng hồ; 5.2.5 Lịch sử chỉ số |
| 6.1 | Chủ nhà trọ | Vào | Yêu cầu về hóa đơn | 6.1.1 Thông tin kỳ hóa đơn; 6.1.2 Thông tin trả phòng; 6.1.3 Yêu cầu hủy hóa đơn; 6.1.4 Khoản chênh lệch; 6.1.5 Điều kiện tra cứu; 6.1.6 Yêu cầu in hóa đơn |
| 6.1 | Chủ nhà trọ | Ra | Hóa đơn của phòng | 6.1.1 Hóa đơn định kỳ; 6.1.2 Hóa đơn tất toán; 6.1.3 Kết quả hủy hóa đơn; 6.1.4 Hóa đơn điều chỉnh; 6.1.5 Danh sách hóa đơn; 6.1.6 Hóa đơn PDF |
| 6.2 | Chủ nhà trọ | Vào | Thông tin thanh toán | 6.2.1 Thông tin thu tiền mặt; 6.2.2 Hóa đơn cần thu; 6.2.3 Giao dịch đã kiểm tra; 6.2.4 Yêu cầu hủy khoản thu; 6.2.5 Điều kiện tra cứu |
| 6.2 | Chủ nhà trọ | Ra | Kết quả thanh toán | 6.2.1 Xác nhận thanh toán; 6.2.2 Mã QR thanh toán; 6.2.3 Kết quả xác nhận; 6.2.4 Kết quả hủy khoản thu; 6.2.5 Lịch sử thanh toán |
| 6.3 | Chủ nhà trọ | Vào | Tiêu chí xem công nợ | 6.3.1 Điều kiện tra cứu; 6.3.2 Ngày kiểm tra |
| 6.3 | Chủ nhà trọ | Ra | Danh sách công nợ | 6.3.1 Danh sách còn nợ; 6.3.2 Danh sách quá hạn |
