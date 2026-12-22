# 02. Phân tích hiện trạng hệ thống

> Bản v1.4, ngày 22/12/2026. Phạm vi đã chốt: chỉ chủ nhà trọ dùng hệ thống; hệ thống không kết nối ngân hàng, chủ nhà trọ tự xác nhận chuyển khoản.

## 1. Phạm vi đã đọc

- Đã đọc toàn bộ mã nguồn trong `NhaTroManagement`: 9 lớp dữ liệu, `ApplicationDbContext`, 11 migration, 9 dịch vụ, 8 repository, 11 controller, các view, `Program.cs`, cấu hình và lịch sử git.
- Chỉ đọc. Không sửa mã nguồn, không sửa cơ sở dữ liệu, không cài thư viện.
- **Chưa kiểm tra được:** dữ liệu thật trong SQL Server LocalDB trên máy bạn. Cấu trúc bảng dưới đây lấy từ migration. Ứng dụng cũng chưa được chạy thử; các lỗi ở mục 5 suy ra từ mã nguồn.

## 2. Tóm tắt

Hệ thống hiện phục vụ **một chủ nhà trọ, một cơ sở, một tài khoản**, và mã nguồn đã nối đủ trục: phòng → khách thuê → hợp đồng → chỉ số điện nước → hóa đơn → thanh toán → công nợ.

So với danh mục 70 chức năng lá đề xuất ở tài liệu 05:

| Hiện trạng | Ý nghĩa | Số chức năng | Trong đó thuộc MVP |
|---|---|---|---|
| Đã triển khai | Đủ màn hình và xử lý cho nghiệp vụ chính, theo mã nguồn | 13 | 13 |
| Một phần | Có dữ liệu hoặc màn hình nhưng thiếu bước chính, hoặc cho kết quả sai | 18 | 16 |
| Chưa triển khai | Bạn yêu cầu, mã nguồn chưa có | 34 | 7 |
| Đề xuất mở rộng | Chưa có trong mã nguồn, cũng chưa có trong danh sách của bạn | 5 | 3 |
| **Tổng** | | **70** | **39** |

## 3. Công nghệ và dữ liệu thực tế

| Hạng mục | Bạn mô tả | Thực tế trong mã nguồn |
|---|---|---|
| Nền tảng | ASP.NET Core MVC, .NET 10, EF Core | Đúng (`NhaTroManagement.csproj:4,10`) |
| Cơ sở dữ liệu | SQL Server | **Không thống nhất**, xem lỗi L2 |
| QRCoder, QuestPDF | Có | Đúng; dùng cho mã QR và PDF hóa đơn |
| Tầng xử lý | | Controller → Service → Repository → DbContext |

**9 bảng dữ liệu:** Users, Rooms, Tenants, Contracts, SystemSettings, MeterReadings, Invoices, InvoiceDetails, Payments.

| Quan hệ | Ràng buộc |
|---|---|
| Phòng 1 – n Hợp đồng | Chỉ một hợp đồng hiệu lực mỗi phòng, kiểm tra trong `ContractService.cs:34-39`, chưa có ràng buộc ở cơ sở dữ liệu |
| Khách thuê 1 – n Hợp đồng | Mỗi hợp đồng đúng một khách thuê |
| Hợp đồng 1 – n Chỉ số | Mỗi kỳ một lần ghi (`ApplicationDbContext.cs:26-28`) |
| Hợp đồng 1 – n Hóa đơn | Mỗi kỳ một hóa đơn chưa hủy (`ApplicationDbContext.cs:37-41`) |
| Hóa đơn 1 – n Chi tiết, 1 – n Thanh toán | Thanh toán bắt buộc gắn hóa đơn, nên tiền cọc và tạm ứng không ghi được vào đây |

**Actor thực tế:** chỉ có một, là tài khoản `admin` tên "Chủ nhà trọ" (`Program.cs:65-77`). Điều này khớp với phạm vi đã chốt là chỉ chủ nhà trọ dùng hệ thống. "Khách thuê" là hồ sơ dữ liệu, không phải người dùng.

## 4. Bảng hiện trạng chức năng

Số trong ngoặc là mã chức năng ở tài liệu 05. Bằng chứng ghi theo dạng `tệp:dòng`.

| STT | Phân hệ | Chức năng | Hiện trạng | Bằng chứng trong source code | Đề xuất |
|---|---|---|---|---|---|
| 1 | Quản lý tài khoản | Đăng nhập, đăng xuất (1.1) | Đã triển khai | AccountController.cs:29-60; AuthService.cs:18-25; phiên 8 giờ: Program.cs:37 | Sau khi đăng nhập đang về trang Welcome mặc định (AccountController.cs:51), nên về trang Tổng quan |
| 2 | Quản lý tài khoản | Cập nhật hồ sơ và mật khẩu (1.2) | Chưa triển khai | Không có chức năng đổi mật khẩu; mật khẩu mặc định nằm trong mã nguồn: Program.cs:74 | Bắt buộc đổi mật khẩu lần đăng nhập đầu. Chỉ có một người dùng nên phải có cách lấy lại mật khẩu |
| 3 | Quản lý tài khoản | Theo dõi nhật ký thao tác (1.3) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Ngay từ MVP nên lưu thời điểm và nội dung thay đổi của hợp đồng, hóa đơn, khoản thu |
| 4 | Quản lý cơ sở và phòng trọ | Cập nhật thông tin cơ sở (2.1.1) | Một phần | SystemSettings.cs:11-13; SettingController.cs:37-68. Chỉ có một bộ thông tin cho toàn hệ thống; địa chỉ được lưu nhưng không in (InvoicePdfGenerator.cs:34-39) | Tách thành thông tin riêng của từng cơ sở |
| 5 | Quản lý cơ sở và phòng trọ | Thiết lập tài khoản nhận tiền (2.1.2) | Đã triển khai | SystemSettings.cs:16-18; SettingController.cs:54-56; danh sách có 4 ngân hàng: VietQrBankList.cs:6-12 | Bổ sung ngân hàng; gắn tài khoản theo cơ sở |
| 6 | Quản lý cơ sở và phòng trọ | Mở, ngừng hoạt động cơ sở (2.1.3) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | MVP tạo sẵn 1 cơ sở mặc định để không phải làm lại dữ liệu |
| 7 | Quản lý cơ sở và phòng trọ | Quản lý tòa nhà, tầng (2.1.4) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Để tùy chọn, cơ sở nhỏ không phải khai báo |
| 8 | Quản lý cơ sở và phòng trọ | Quản lý loại phòng (2.2.1) | Chưa triển khai | Room.cs:3-12 không có loại phòng | Để GĐ2 |
| 9 | Quản lý cơ sở và phòng trọ | Quản lý hồ sơ phòng (2.2.2) | Đã triển khai | RoomController.cs:17-92; mã phòng không trùng: ApplicationDbContext.cs:21-23 | Thêm thao tác ngừng sử dụng; mã phòng chỉ cần không trùng trong một cơ sở |
| 10 | Quản lý cơ sở và phòng trọ | Theo dõi trạng thái phòng (2.2.3) | Một phần | RoomStatus.cs:3-8; tự đổi khi lập và kết thúc hợp đồng (ContractService.cs:62,134); nhưng màn hình sửa phòng cho đổi tùy ý (RoomController.cs:81) | Trạng thái đang thuê, trống chỉ đổi theo hợp đồng; bằng tay chỉ được chuyển giữa trống và sửa chữa |
| 11 | Quản lý cơ sở và phòng trọ | Khai báo tài sản, thiết bị (2.3.1) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Là căn cứ cho biên bản bàn giao 4.4.1 |
| 12 | Quản lý cơ sở và phòng trọ | Kiểm kê tình trạng tài sản (2.3.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Làm cùng 2.3.1 |
| 13 | Quản lý khách thuê | Quản lý thông tin khách thuê (3.1.1) | Một phần | Thêm và xem danh sách chạy được: TenantController.cs:17-44. Phần sửa có xử lý (46-77) nhưng thiếu màn hình Views/Tenant/Edit.cshtml, bấm Sửa sẽ lỗi | Bổ sung màn hình sửa; cảnh báo trùng số CCCD |
| 14 | Quản lý khách thuê | Lưu trữ giấy tờ tùy thân (3.1.2) | Một phần | Mới có số CCCD, không bắt buộc: Tenant.cs:8 | Để GĐ2 vì cần chính sách bảo vệ dữ liệu cá nhân |
| 15 | Quản lý khách thuê | Đăng ký người ở cùng (3.2.1) | Chưa triển khai | Hợp đồng chỉ có một người thuê: Contract.cs:10-11 | Đưa vào MVP vì số người ảnh hưởng phí tính theo đầu người |
| 16 | Quản lý khách thuê | Kết thúc ở cùng (3.2.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Không xóa, chỉ ghi ngày kết thúc |
| 17 | Quản lý khách thuê | Theo dõi khai báo tạm trú (3.3) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Chỉ theo dõi và nhắc, không thay việc khai báo với cơ quan công an |
| 18 | Quản lý hợp đồng thuê | Ghi nhận giữ chỗ phòng (4.1.1) | Đề xuất mở rộng | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Tiền giữ chỗ chuyển thành cọc khi ký hợp đồng (quyết định Q4) |
| 19 | Quản lý hợp đồng thuê | Lập hợp đồng thuê (4.1.2) | Đã triển khai | ContractController.cs:30-59; ContractService.cs:27-65 | Kiểm tra ngày kết thúc sau ngày bắt đầu; lấy giá niêm yết làm gợi ý |
| 20 | Quản lý hợp đồng thuê | Xuất hợp đồng PDF (4.1.3) | Chưa triển khai | Chỉ có mẫu PDF cho hóa đơn: InvoicePdfGenerator.cs | Dùng lại QuestPDF đang có |
| 21 | Quản lý hợp đồng thuê | Ghi nhận thu cọc và tạm ứng (4.2.1) | Một phần | Số tiền tự tính và coi như đã thu: ContractService.cs:41-58; không có chứng từ, ngày thu | Lưu thành khoản thu riêng, không tính là doanh thu; chuyển khoản thì nhập mã giao dịch như 6.2.3 |
| 22 | Quản lý hợp đồng thuê | Theo dõi số dư cọc và tạm ứng (4.2.2) | Một phần | Hiện số dư: Views/Contract/Details.cshtml:18-19; tự trừ tạm ứng khi không gia hạn: InvoiceService.cs:90-92,203-207 | Thêm lịch sử biến động số dư |
| 23 | Quản lý hợp đồng thuê | Hoàn trả, khấu trừ tiền cọc (4.2.3) | Một phần | Có tính số tiền (ContractService.cs:127) nhưng chỉ hiện thông báo một lần (ContractController.cs:132-139), không lưu lại | Lưu số tiền hoàn, lý do khấu trừ, ngày trả |
| 24 | Quản lý hợp đồng thuê | Theo dõi hợp đồng sắp hết hạn (4.3.1) | Một phần | DashboardService.cs:14,50-58. Hợp đồng đã quá hạn bị loại khỏi danh sách (dòng 55) | Thêm nhóm đã quá hạn chưa xử lý |
| 25 | Quản lý hợp đồng thuê | Gia hạn hợp đồng (4.3.2) | Đã triển khai | ContractService.cs:69-92; ContractController.cs:68-104 | Lưu lịch sử từng lần gia hạn (hiện ghi đè); giá mới chỉ áp dụng từ kỳ gia hạn |
| 26 | Quản lý hợp đồng thuê | Xác nhận không gia hạn (4.3.3) | Đã triển khai | ContractService.cs:95-111 | Giữ nguyên |
| 27 | Quản lý hợp đồng thuê | Cập nhật điều khoản hợp đồng (4.3.4) | Chưa triển khai | ContractController.cs không có thao tác sửa hợp đồng | Lưu giá trị trước và sau khi sửa |
| 28 | Quản lý hợp đồng thuê | Chuyển phòng (4.3.5) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Trong MVP dùng tạm: thanh lý rồi lập hợp đồng mới |
| 29 | Quản lý hợp đồng thuê | Lập biên bản bàn giao phòng (4.4.1) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Phụ thuộc 2.3.1 |
| 30 | Quản lý hợp đồng thuê | Thanh lý hợp đồng (4.4.2) | Một phần | ContractService.cs:113-137. Chưa chốt điện nước, chưa có hóa đơn cuối; hóa đơn nợ vẫn treo sau khi đã trừ vào cọc | Bắt buộc lập hóa đơn tất toán 6.1.2 trước khi thanh lý |
| 31 | Quản lý hợp đồng thuê | Tra cứu lịch sử thuê (4.5) | Một phần | Danh sách gồm cả hợp đồng đã kết thúc: ContractRepository.cs:17-24; chưa lọc theo phòng hoặc khách | Một chức năng, lọc theo phòng, khách hoặc thời gian |
| 32 | Quản lý điện, nước và dịch vụ | Quản lý danh mục dịch vụ (5.1.1) | Chưa triển khai | Chỉ có một khoản phí dịch vụ cố định: SystemSettings.cs:8 | Cách tính: theo đồng hồ, theo phòng, theo người hoặc số lượng |
| 33 | Quản lý điện, nước và dịch vụ | Thiết lập đơn giá (5.1.2) | Một phần | SettingController.cs:47-58; sửa giá là ghi đè, mất giá cũ: SystemSettingsRepository.cs:23-28 | Lưu đơn giá theo ngày hiệu lực và theo cơ sở |
| 34 | Quản lý điện, nước và dịch vụ | Đăng ký dịch vụ cho phòng (5.1.3) | Đề xuất mở rộng | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Cần có thì mới tính được phí theo người, theo xe (quyết định Q3) |
| 35 | Quản lý điện, nước và dịch vụ | Ghi chỉ số định kỳ (5.2.1) | Đã triển khai | MeterReadingController.cs:16-39; MeterReadingService.cs:21-100 | Gắn chỉ số với phòng thay vì hợp đồng, để khách mới nối tiếp số của khách cũ |
| 36 | Quản lý điện, nước và dịch vụ | Điều chỉnh chỉ số ghi sai (5.2.2) | Chưa triển khai | Dòng đã ghi bị bỏ qua, không sửa được: MeterReadingService.cs:65-66 | Lưu số trước khi sửa và lý do |
| 37 | Quản lý điện, nước và dịch vụ | Cảnh báo chỉ số bất thường (5.2.3) | Một phần | Mới chặn số mới nhỏ hơn số cũ: MeterReadingService.cs:72-84 | Cảnh báo, không chặn lưu |
| 38 | Quản lý điện, nước và dịch vụ | Ghi nhận thay đồng hồ (5.2.4) | Đề xuất mở rộng | Quy tắc số mới không nhỏ hơn số cũ khiến trường hợp này không nhập được | Tách riêng vì là sự kiện thực tế, không phải lỗi nhập |
| 39 | Quản lý điện, nước và dịch vụ | Tra cứu lịch sử chỉ số (5.2.5) | Một phần | Xem được theo kỳ trên màn hình nhập; cột số cũ của kỳ đã ghi hiện sai vì lấy số mới nhất: MeterReadingService.cs:32,41-42 | Hiện đúng số cũ đã lưu của từng kỳ |
| 40 | Quản lý hóa đơn và thanh toán | Lập hóa đơn định kỳ (6.1.1) | Đã triển khai | InvoiceController.cs:28-61; InvoiceService.cs:27-213 | Tháng đầu và tháng cuối tính theo số ngày ở (quyết định Q6); nợ kỳ trước chỉ hiển thị, không cộng vào tổng (Q8) |
| 41 | Quản lý hóa đơn và thanh toán | Lập hóa đơn tất toán (6.1.2) | Đề xuất mở rộng | Mỗi hợp đồng chỉ có một hóa đơn mỗi kỳ (ApplicationDbContext.cs:37-41) và luôn tính đủ tháng (InvoiceService.cs:86) | Cần cho quy trình 7 |
| 42 | Quản lý hóa đơn và thanh toán | Hủy hóa đơn (6.1.3) | Đã triển khai | InvoiceService.cs:219-245 | Bắt buộc nhập lý do; cho xem lại hóa đơn đã hủy |
| 43 | Quản lý hóa đơn và thanh toán | Điều chỉnh hóa đơn đã thu (6.1.4) | Chưa triển khai | Đã thu tiền thì không hủy được: InvoiceService.cs:228-229 | MVP xử lý bằng 6.2.4 rồi 6.1.3 |
| 44 | Quản lý hóa đơn và thanh toán | Tra cứu hóa đơn (6.1.5) | Đã triển khai | InvoiceController.cs:19-26,63-68 | Thêm lọc theo kỳ, phòng, trạng thái |
| 45 | Quản lý hóa đơn và thanh toán | Xuất hóa đơn PDF (6.1.6) | Đã triển khai | InvoiceController.cs:70-80; InvoicePdfGenerator.cs:10-141 | Giữ dòng ghi chú không phải hóa đơn điện tử (dòng 133) |
| 46 | Quản lý hóa đơn và thanh toán | Ghi nhận thu tiền mặt (6.2.1) | Đã triển khai | PaymentController.cs:15-27; PaymentService.cs:18-48; chưa phân biệt hình thức thu (Payment.cs:3-13) | Thêm hình thức và ngày nộp thực tế; chặn thu tiền trên hóa đơn đã hủy |
| 47 | Quản lý hóa đơn và thanh toán | Tạo mã QR thanh toán (6.2.2) | Đã triển khai | InvoiceController.cs:83-100; VietQrHelper.cs:40-83 | Giữ nguyên. Mã được tạo ngay trong hệ thống, không gọi ra ngân hàng |
| 48 | Quản lý hóa đơn và thanh toán | Xác nhận chuyển khoản (6.2.3) | Một phần | Màn hình đã nhắc tự kiểm tra tài khoản rồi ghi nhận (Views/Invoice/Details.cshtml:42-46), nhưng không lưu mã giao dịch (Payment.cs:3-13) | Làm như web nhà thuốc: chuyển khoản thì bắt buộc nhập mã giao dịch, chặn bấm xác nhận hai lần, ghi nhật ký. Nên chặn thêm mã giao dịch trùng |
| 49 | Quản lý hóa đơn và thanh toán | Hủy khoản thu ghi nhầm (6.2.4) | Đề xuất mở rộng | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Không có chức năng này thì ghi nhầm tiền là không sửa được |
| 50 | Quản lý hóa đơn và thanh toán | Tra cứu lịch sử thanh toán (6.2.5) | Một phần | Có lưu và có hàm đọc (PaymentRepository.cs:23-29) nhưng không màn hình nào dùng | Hiện ngay trên chi tiết hóa đơn |
| 51 | Quản lý hóa đơn và thanh toán | Theo dõi công nợ (6.3.1) | Một phần | DebtController.cs:15-25; tổng nợ bị cộng trùng (mục 5, lỗi L1) | Sửa cách tính trước khi dùng thật |
| 52 | Quản lý hóa đơn và thanh toán | Theo dõi hóa đơn quá hạn (6.3.2) | Một phần | Hạn thanh toán được lưu (InvoiceService.cs:134) nhưng không hiện hay dùng ở đâu | Số ngày hạn nên cấu hình được |
| 53 | Quản lý thu chi | Quản lý danh mục thu chi (7.1) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Chi phí vận hành và sửa chữa là loại chi, không phải chức năng riêng |
| 54 | Quản lý thu chi | Lập phiếu thu (7.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Không lập phiếu thu cho tiền đã thu qua hóa đơn, tránh tính hai lần |
| 55 | Quản lý thu chi | Lập phiếu chi (7.3) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Phiếu hoàn cọc lấy số tiền từ 4.2.3 |
| 56 | Quản lý thu chi | Theo dõi sổ quỹ (7.4) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Lấy từ khoản thu hóa đơn, cọc, phiếu thu, phiếu chi |
| 57 | Quản lý vận hành và bảo trì | Ghi nhận yêu cầu sửa chữa (8.1.1) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Khách báo qua điện thoại hoặc tin nhắn, chủ nhà trọ nhập vào |
| 58 | Quản lý vận hành và bảo trì | Giao việc cho thợ (8.1.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Để GĐ2 |
| 59 | Quản lý vận hành và bảo trì | Cập nhật tiến độ và kết quả (8.1.3) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Chi phí tạo phiếu chi 7.3; khách chịu thì đưa vào hóa đơn 6.1.1 |
| 60 | Quản lý vận hành và bảo trì | Tra cứu lịch sử bảo trì (8.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Để GĐ2 |
| 61 | Quản lý vận hành và bảo trì | Soạn thông báo cho khách thuê (8.3.1) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Khách không vào hệ thống, nên chủ nhà trọ tự gửi qua Zalo hoặc tin nhắn |
| 62 | Quản lý vận hành và bảo trì | Thiết lập nhắc việc (8.3.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Để GĐ2 |
| 63 | Báo cáo và thống kê | Theo dõi tổng quan (9.1) | Một phần | DashboardService.cs:26-61. Tổng công nợ bị cộng trùng; doanh thu tính theo kỳ hóa đơn, không theo tháng thu tiền (dòng 42-47) | Tách hai số: phát sinh trong kỳ và thực thu trong tháng |
| 64 | Báo cáo và thống kê | Thống kê tỷ lệ lấp đầy (9.2.1) | Chưa triển khai | Mới có số phòng tại thời điểm xem, thuộc 9.1 | Lọc theo tháng, quý, năm, cơ sở |
| 65 | Báo cáo và thống kê | Thống kê khách thuê và hợp đồng (9.2.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Để GĐ2 |
| 66 | Báo cáo và thống kê | Thống kê tiêu thụ điện, nước (9.2.3) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Để GĐ2 |
| 67 | Báo cáo và thống kê | Thống kê doanh thu (9.3.1) | Chưa triển khai | Mới có một con số trong tháng, thuộc 9.1 | Không tính tiền cọc là doanh thu |
| 68 | Báo cáo và thống kê | Thống kê chi phí (9.3.2) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Phụ thuộc phân hệ 7 |
| 69 | Báo cáo và thống kê | Thống kê lợi nhuận (9.3.3) | Chưa triển khai | Không có lớp dữ liệu, dịch vụ hay màn hình nào | Phụ thuộc 9.3.1 và 9.3.2 |
| 70 | Báo cáo và thống kê | Thống kê công nợ (9.3.4) | Chưa triển khai | Mới có danh sách nợ hiện tại, thuộc 6.3.1 | Để GĐ2 |

## 5. Lỗi và sai lệch nghiệp vụ phát hiện được

Xếp theo mức ảnh hưởng, ghi nhận trước khi sửa. Đã sửa: L1, L2, L4, L5, L6 ở Đợt 0; L10 khi làm giao diện; L8, L13 ở Đợt 1; L7, L12 ở Đợt 2. Xem mục 8.

| Mã | Mức | Vấn đề | Bằng chứng | Hậu quả |
|---|---|---|---|---|
| L1 | Nghiêm trọng | **Công nợ bị cộng trùng.** Hóa đơn mới đã gồm nợ kỳ trước, nhưng hóa đơn cũ vẫn tính là chưa thu | `InvoiceService.cs:62-67`; `DashboardService.cs:40`; `Views/Debt/Index.cshtml:8`; `ContractService.cs:139-143` | Xem ví dụ bên dưới. Sai cả số tiền hoàn cọc |
| L2 | Nghiêm trọng | **Hai loại cơ sở dữ liệu lẫn nhau.** Bản đang sửa dở (chưa commit) chuyển sang PostgreSQL, còn chuỗi kết nối và toàn bộ migration là của SQL Server | `Program.cs:23`; `appsettings.Development.json:3`; `ApplicationDbContextModelSnapshot.cs:23` | Với cấu hình trong thư mục, ứng dụng không kết nối được |
| L3 | Cao | Thanh lý không chốt điện nước, không có hóa đơn cuối, không lưu số tiền hoàn; hóa đơn nợ vẫn treo sau khi đã trừ vào cọc | `ContractService.cs:113-137` | Mất tiền điện nước kỳ cuối; khách đã đi vẫn nằm trong danh sách nợ |
| L4 | Cao | Thu tiền được trên hóa đơn đã hủy | `Views/Invoice/Details.cshtml:59`; `PaymentService.cs:23-45` | Hóa đơn hủy trở lại trạng thái đã thu |
| L5 | Cao | Bấm Sửa khách thuê sẽ lỗi vì thiếu tệp màn hình `Views/Tenant/Edit.cshtml` | `TenantController.cs:46-59`; `Views/Tenant/Index.cshtml:32` | Không sửa được thông tin khách |
| L6 | Cao | Hợp đồng quá hạn biến mất khỏi cảnh báo nhưng vẫn được lập hóa đơn | `DashboardService.cs:52-56`; `InvoiceService.cs:31` | Chủ nhà trọ không biết để xử lý |
| L7 | Cao | Tiền thu lúc ký (3 tháng) không được ghi thành khoản thu | `ContractService.cs:44-59` | Không đối chiếu được tiền thực nhận |
| L8 | Trung bình | Trạng thái phòng sửa tay được, không xét hợp đồng | `RoomController.cs:81` | Phòng có khách nhưng hiện là trống |
| L9 | Trung bình | Chỉ số gắn với hợp đồng, khách mới phải nhập tay số đầu | `MeterReading.cs:7`; `MeterReadingService.cs:32-43` | Có thể hở số giữa hai khách |
| L10 | Trung bình | Số cũ luôn lấy từ lần ghi mới nhất, kể cả khi chọn kỳ đã qua | `MeterReadingService.cs:32,41-42`; `MeterReadingRepository.cs:17-23` | Hiện sai, hoặc nhập bù sai kỳ trước |
| L11 | Trung bình | "Doanh thu tháng này" là tiền đã thu của hóa đơn kỳ này, không phải tiền thu trong tháng | `DashboardService.cs:42-47` | Bỏ sót tiền khách trả cho hóa đơn cũ |
| L12 | Trung bình | Giá mới khi gia hạn áp dụng ngay hóa đơn kế tiếp, dù kỳ hạn cũ chưa hết | `ContractService.cs:82-88` | Thu sai giá các tháng còn lại |
| L13 | Trung bình | Mật khẩu quản trị mặc định nằm trong mã nguồn, không có chức năng đổi | `Program.cs:74` | Rủi ro khi đưa lên mạng |
| L14 | Trung bình | Nghiệp vụ tiền ghi nhiều bước, không gộp thành một giao dịch | `PaymentService.cs:37-45`; `InvoiceService.cs:197-207` | Lỗi giữa chừng thì số liệu lệch nhau |

**Ví dụ lỗi L1.** Mỗi kỳ phát sinh 3.000.000đ, khách chưa trả kỳ nào; cọc 3.000.000đ, tạm ứng 6.000.000đ:

| Số kỳ chưa trả | Nợ thật | Nợ hệ thống hiện | Hoàn đúng | Hoàn theo hệ thống |
|---|---|---|---|---|
| 1 | 3.000.000 | 3.000.000 | 6.000.000 | 6.000.000 |
| 2 | 6.000.000 | 9.000.000 | 3.000.000 | 0 |
| 3 | 9.000.000 | 18.000.000 | 0 | Khách phải trả thêm 9.000.000 |

## 6. Quy tắc nghiệp vụ đã có trong mã nguồn

Mã nguồn đã dùng các mã BR-01, BR-03, BR-04, BR-07, FR-12, NFR-04 từ một tài liệu "Phase 1" không còn được lưu trữ, nên mã nguồn là căn cứ duy nhất. Tài liệu 06 sẽ giữ cột "Mã cũ" để không nhầm với BR01, BR02 mới.

| Mã cũ | Quy tắc | Bằng chứng |
|---|---|---|
| BR-01 | Giá điện mặc định 3.800đ/số | `Program.cs:84` |
| | Giá nước 15.000đ/số, ghi chú là giá tạm | `Program.cs:85` |
| BR-03 | Phí dịch vụ cố định 150.000đ/phòng/tháng | `Program.cs:86`; `SystemSettingsViewModel.cs:21` |
| BR-04 | Ký hợp đồng thu 3 tháng: 1 tháng cọc và 2 tháng tạm ứng | `ContractService.cs:41-46` |
| | Tạm ứng chỉ trừ khi đã xác nhận không gia hạn, mỗi kỳ tối đa bằng tiền phòng | `InvoiceService.cs:90-92` |
| BR-07 | Nợ kỳ trước cộng vào hóa đơn mới | `InvoiceService.cs:62-67` |
| | Một phòng chỉ có một hợp đồng hiệu lực; phòng phải đang trống mới lập được | `ContractService.cs:34-39` |
| | Lập hợp đồng thì phòng sang đang thuê; trả phòng thì về trống | `ContractService.cs:62,134` |
| | Phải có chỉ số trong kỳ mới lập được hóa đơn; số mới không nhỏ hơn số cũ | `InvoiceService.cs:52-58`; `MeterReadingService.cs:72-84` |
| | Mỗi hợp đồng một hóa đơn mỗi kỳ; hủy rồi được lập lại | `ApplicationDbContext.cs:37-41` |
| | Thu tiền lớn hơn 0 và không vượt số còn thiếu; cho phép thu một phần | `PaymentService.cs:20-43` |
| | Đã thu tiền thì không hủy hóa đơn; hủy thì trả lại tạm ứng đã trừ | `InvoiceService.cs:228-239` |
| | Hạn thanh toán là 10 ngày sau ngày lập | `InvoiceService.cs:134` |
| | Gia hạn: ngày mới phải sau ngày cũ, giữ nguyên cọc và tạm ứng | `ContractService.cs:67-92` |
| FR-12 | Cảnh báo hợp đồng còn từ 30 ngày trở xuống | `DashboardService.cs:14,49-58` |
| | Tiền hoàn = cọc + tạm ứng còn lại − công nợ | `ContractService.cs:122-127` |

## 7. Khai báo nhưng chưa dùng

- Trạng thái gia hạn `Renewed` không bao giờ được gán (`ContractRenewStatus.cs:6`).
- `Invoice.DueDate` được lưu nhưng không hiển thị.
- `PaymentRepository.GetByInvoiceIdAsync` và `UserRepository.AddAsync` không nơi nào gọi.
- Trang Home và Privacy là mẫu mặc định của Visual Studio, vẫn nằm trên thanh menu.

## 8. Các lỗi đã sửa (22/12/2026)

Mục 1 đến 7 mô tả mã nguồn **trước** Đợt 0; số dòng dẫn chứng trong mọi tài liệu cũng tính theo bản đó (bản sao nằm ở `_backup_truoc_Dot0/`, cạnh thư mục dự án).

| Mã | Đã làm | Kiểm tra bằng cách |
|---|---|---|
| L1 | Tổng hóa đơn chỉ gồm phát sinh của kỳ; nợ các kỳ trước hiện thành dòng riêng ở màn hình xem trước, chi tiết và PDF | Khách nợ hai kỳ: tổng công nợ bằng tổng từng hóa đơn; tiền hoàn khi trả phòng đúng |
| L2 | Chuyển hẳn sang PostgreSQL theo CR-06: thư viện, kiểu ngày giờ, điều kiện index, migration, chuỗi kết nối | Tạo cơ sở dữ liệu trống từ đầu và chạy mọi màn hình |
| L4 | Chặn thu tiền trên hóa đơn đã hủy; ẩn ô thu tiền và mã QR; PDF ghi rõ đã hủy | Gửi thẳng lệnh thu tiền vẫn bị từ chối |
| L5 | Thêm màn hình sửa khách thuê | Mở, sửa, lưu, nhập sai số điện thoại |
| L6 | Hợp đồng quá hạn hiện trong cảnh báo kèm số ngày quá hạn | Hợp đồng quá hạn 21 ngày |
| L13 | Đợt 0: khi chạy trên mạng, mật khẩu admin lần đầu lấy từ biến môi trường. Đợt 1: bắt đổi mật khẩu lần đầu, đổi mật khẩu, mã khôi phục, khóa 15 phút sau 5 lần sai | Mật khẩu mặc định cũ không đăng nhập được; đổi mật khẩu thì máy khác bị đăng xuất; sai 5 lần thì nhập đúng cũng bị chặn |
| L10 | Làm cùng giao diện mới: số cũ lấy từ lần ghi gần nhất **trước** kỳ đang chọn, và máy chủ tự tính lại khi lưu | Ghi bù một kỳ đã qua |
| L8 | Đợt 1: chỉ đổi tay giữa trống và đang sửa chữa; trạng thái đang thuê do hợp đồng quyết định. Dữ liệu cũ được tính lại | Gửi thẳng trạng thái đang thuê vẫn bị bỏ qua |
| L7 | Đợt 2: sổ tiền cọc và tạm ứng theo từng hợp đồng, ghi số khách thực nộp, hình thức, mã giao dịch | Ghi vượt mức, mã giao dịch trùng, hủy khoản ghi nhầm |
| L12 | Đợt 2: giá mới khi gia hạn chỉ áp dụng từ tháng hiệu lực; mỗi lần gia hạn hoặc đổi giá được lưu lịch sử | Gia hạn khi còn 10 ngày: tháng này giữ giá cũ, tháng hiệu lực tính giá mới |
| L9 | Đợt 3: số cũ lấy từ lần ghi gần nhất của phòng, không còn theo hợp đồng, nên khách mới nối tiếp số của khách cũ | Khách cũ trả phòng ở số 110, khách mới vào cùng phòng: số cũ kỳ đầu là 110 |
| L14 | Phần lớn: lập hợp đồng, trả phòng, lập và hủy hóa đơn, thu tiền và hủy khoản thu đều ghi trong một giao dịch. Còn phân bổ một lần trả cho nhiều hóa đơn ở Đợt 4 | |

Thay đổi đi kèm vì chạy trên máy chủ Linux:

- Cố định kiểu số Việt Nam (3.500.000). Ô nhập chỉ số và diện tích chuyển thành ô nhập số, để 12,5 không bị đọc thành 125.
- Mã phòng và tên đăng nhập vẫn không phân biệt hoa thường như khi dùng SQL Server.
- Thêm bảng `DataProtectionKeys` để máy chủ khởi động lại không bắt đăng nhập lại.
- Bảng được tạo và cập nhật tự động khi ứng dụng khởi động.

Đã chạy thử bản phát hành trên Linux với PostgreSQL 16, kể cả nâng cấp từ dữ liệu của bản trước. Chưa chạy trên Neon, Render hay Visual Studio, và chưa dựng thử Dockerfile.
