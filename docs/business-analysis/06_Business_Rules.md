# 06. Quy tắc nghiệp vụ

> Bản v1.5, ngày 22/12/2026 (CR-09: nước tính theo người). Lịch sử thay đổi xem tài liệu 00.

## 1. Cách đọc

- **Có căn cứ:** lấy từ mã nguồn, từ quyết định đã chốt ở tài liệu 09, hoặc từ yêu cầu ban đầu.
- **Đề xuất:** do phân tích đưa ra, chưa có ai xác nhận từng điều. Bạn có thể đổi.
- **So với mã nguồn:** cho biết khi lập trình có phải sửa mã hiện tại không.
- Cột **Mã cũ** là mã trong mã nguồn, lấy từ tài liệu Phase 1 không còn lưu trữ.

Tổng cộng 60 quy tắc: 35 có căn cứ, 25 đề xuất. Có 42 quy tắc mã nguồn hiện chưa đáp ứng đủ.

## 2. Danh sách quy tắc


### Phạm vi và tài khoản

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR01 | Chỉ chủ nhà trọ dùng hệ thống. Không cấp tài khoản cho nhân viên hay người thuê. | 1 | 1.1 | Có căn cứ | Quyết định Q2, Q13 | Khớp |  |
| BR02 | Phải đổi mật khẩu mặc định ở lần đăng nhập đầu và phải có cách lấy lại mật khẩu khi quên. | 1 | 1.2 | Đề xuất | Lỗi L13 | Một phần: khi chạy trên mạng không còn mật khẩu mặc định; chưa có chức năng đổi |  |

### Cơ sở và phòng

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR03 | Mọi phòng, đơn giá và tài khoản nhận tiền đều thuộc một cơ sở. | 2, 5 | 2.1.1, 2.1.2, 2.2.2, 5.1.2 | Đề xuất | Tài liệu 05 mục 8 | Chưa có khái niệm cơ sở |  |
| BR04 | Mã phòng không trùng trong cùng một cơ sở. | 2 | 2.2.2 | Có căn cứ | `ApplicationDbContext.cs:21-23` | Cần sửa: đang cấm trùng trên toàn hệ thống |  |
| BR05 | Phòng chuyển sang đang thuê ngay khi lập hợp đồng thành công, kể cả khi ngày bắt đầu ở tương lai, để không cho thuê trùng. | 2, 4 | 2.2.3, 4.1.2 | Có căn cứ | `ContractService.cs:62` | Khớp |  |
| BR06 | Phòng về trạng thái trống khi thanh lý hợp đồng xong. | 2, 4 | 2.2.3, 4.4.2 | Có căn cứ | `ContractService.cs:134` | Khớp |  |
| BR07 | Chỉ được đổi tay giữa trống và đang sửa chữa. Không đổi tay sang hoặc ra khỏi đang thuê. | 2 | 2.2.3 | Đề xuất | Lỗi L8 | Cần sửa: đang cho đổi tùy ý |  |
| BR08 | Chỉ lập hợp đồng cho phòng đang trống; phòng đang sửa chữa không lập được. | 4 | 4.1.2 | Có căn cứ | `ContractService.cs:34-35` | Khớp |  |
| BR09 | Phòng đã từng có hợp đồng thì không xóa, chỉ ngừng sử dụng. | 2 | 2.2.2 | Đề xuất | Giữ dữ liệu lịch sử | Chưa có thao tác ngừng sử dụng |  |

### Khách thuê và người ở cùng

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR10 | Một phòng có nhiều người ở được: một người đại diện đứng tên hợp đồng, còn lại là người ở cùng. | 3, 4 | 3.2.1, 4.1.2 | Có căn cứ | Quyết định Q1 | Chưa có người ở cùng |  |
| BR11 | Một phòng chỉ có một hợp đồng hiệu lực tại một thời điểm. | 4 | 4.1.2 | Có căn cứ | `ContractService.cs:37-39`; quyết định Q1 | Khớp, nên thêm ràng buộc ở cơ sở dữ liệu |  |
| BR12 | Một người được đứng tên nhiều hợp đồng, ở nhiều phòng hoặc nhiều thời kỳ. | 4 | 4.1.2, 4.5 | Có căn cứ | `Contract.cs:10`, không có kiểm tra chặn | Khớp |  |
| BR13 | Người ở cùng có ngày đến và ngày đi. Rời đi thì ghi ngày đi, không xóa. | 3 | 3.2.1, 3.2.2 | Đề xuất | Giữ dữ liệu lịch sử | Chưa có |  |
| BR14 | Phí theo đầu người tính theo số người đang ở vào ngày chốt chỉ số của kỳ, gồm cả người đại diện. Áp dụng cả cho tiền nước khi nước tính theo người (CR-09). | 5, 6 | 5.1.3, 6.1.1 | Đề xuất | Cần một mốc đếm thống nhất | Chưa có |  |
| BR15 | Khách thuê phải có họ tên và số điện thoại; số điện thoại bắt đầu bằng 0, dài 10 đến 11 số. | 3 | 3.1.1 | Có căn cứ | `TenantViewModel.cs:9-14` | Khớp |  |
| BR16 | Người đứng tên hợp đồng phải có số CCCD. Trùng số CCCD với hồ sơ đã có thì cảnh báo. | 3, 4 | 3.1.1, 4.1.2 | Đề xuất | Hợp đồng cần giấy tờ tùy thân | Cần sửa: CCCD đang không bắt buộc (`TenantViewModel.cs:18-19`) |  |

### Hợp đồng, cọc và tạm ứng

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR17 | Ngày kết thúc phải sau ngày bắt đầu. Để trống ngày kết thúc là hợp đồng không thời hạn. | 4 | 4.1.2 | Đề xuất | `Contract.cs:13-14` cho để trống | Cần sửa: chưa kiểm tra thứ tự ngày |  |
| BR18 | Khi ký, mặc định thu 1 tháng cọc và 2 tháng tạm ứng; sửa được trên từng hợp đồng. | 4 | 4.1.2, 4.2.1 | Có căn cứ | `ContractService.cs:41-46`; quyết định Q5 | Cần sửa: đang cố định, chưa ghi thành khoản thu (L7) | BR-04 |
| BR19 | Tạm ứng chỉ trừ vào tiền phòng sau khi xác nhận khách không gia hạn; mỗi kỳ trừ tối đa bằng tiền phòng của kỳ đó. | 4, 6 | 4.3.3, 6.1.1 | Có căn cứ | `InvoiceService.cs:90-92` | Khớp |  |
| BR20 | Nhắc hợp đồng còn từ 30 ngày trở xuống và mọi hợp đồng đã quá hạn. | 4 | 4.3.1 | Có căn cứ | `DashboardService.cs:14,49-58`; quyết định Q9 | Khớp (sửa ở Đợt 0) | FR-12 |
| BR21 | Hợp đồng hết hạn mà chưa gia hạn hoặc thanh lý thì vẫn hiệu lực theo giá cũ, được đánh dấu quá hạn và vẫn lập hóa đơn. | 4, 6 | 4.3.1, 6.1.1 | Có căn cứ | Quyết định Q9 | Khớp (sửa ở Đợt 0) |  |
| BR22 | Gia hạn: ngày kết thúc mới phải sau ngày cũ; cọc và tạm ứng giữ nguyên; lưu lại từng lần gia hạn. | 4 | 4.3.2 | Có căn cứ | `ContractService.cs:67-92` | Cần sửa: đang ghi đè, mất lịch sử |  |
| BR23 | Giá thuê mới áp dụng từ kỳ hóa đơn đầu tiên bắt đầu sau ngày hiệu lực. Không tách hai giá trong một kỳ. | 4, 6 | 4.3.2, 4.3.4, 6.1.1 | Đề xuất | Lỗi L12 | Cần sửa: giá mới áp dụng ngay |  |
| BR24 | Khách trả phòng trước hạn: báo trước ít nhất 30 ngày thì hoàn đủ cọc; không báo thì mất cọc. Cả hai trường hợp đều hoàn tạm ứng còn dư. | 4 | 4.2.3, 4.4.2 | Có căn cứ | Quyết định Q7 | Cần sửa: đang luôn hoàn đủ |  |
| BR25 | Chỉ thanh lý được khi đã chốt chỉ số và đã lập hóa đơn tất toán. | 4, 6 | 4.4.2, 6.1.2 | Đề xuất | Lỗi L3 | Chưa có |  |
| BR26 | Số tiền hoàn = cọc được hoàn + tạm ứng còn dư − công nợ − tiền đền bù. Kết quả âm thì phần thiếu được giữ lại thành công nợ để theo dõi tiếp. | 4, 6 | 4.2.3, 4.4.2, 6.3.1 | Có căn cứ | `ContractService.cs:122-127` | Cần sửa: chưa có đền bù, chưa lưu kết quả |  |
| BR27 | Sau khi cấn trừ, các hóa đơn đã được trừ vào cọc hoặc tạm ứng phải được ghi là đã thanh toán. | 4, 6 | 4.2.3, 6.3.1 | Đề xuất | Lỗi L3 | Cần sửa: hóa đơn vẫn treo nợ |  |
| BR28 | Chuyển phòng giữa kỳ: phòng cũ chốt chỉ số và tất toán theo ngày ở; cọc, tạm ứng, công nợ chuyển sang hợp đồng mới; chênh lệch cọc thu thêm hoặc hoàn lại. Không coi là trả phòng trước hạn. | 4 | 4.3.5 | Đề xuất | Quy trình 6 | Chưa có. Trong MVP dùng tạm thanh lý rồi lập mới |  |

### Điện, nước và dịch vụ

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR29 | Giá khởi tạo: điện 3.800đ/số, nước 100.000đ mỗi người mỗi tháng (CR-09; trước đó 15.000đ/số), dịch vụ 150.000đ/phòng/tháng. Chủ nhà trọ sửa được. | 5 | 5.1.2 | Có căn cứ | `DatabaseSeeder.SeedServices`; yêu cầu ngày 22/12/2026 (CR-09) | Khớp | BR-01, BR-03 |
| BR30 | Dịch vụ có ba cách tính: theo đồng hồ, theo phòng, theo người hoặc số lượng. Điện luôn theo đồng hồ; nước theo đồng hồ hoặc theo người, đổi theo ngày áp dụng của đơn giá (CR-09). | 5 | 5.1.1, 5.1.3 | Có căn cứ | Quyết định Q3 | Chưa có |  |
| BR31 | Đơn giá có ngày áp dụng. Hóa đơn dùng đơn giá có hiệu lực vào ngày chốt chỉ số; đổi giá không làm đổi hóa đơn đã lập. | 5, 6 | 5.1.2, 6.1.1 | Đề xuất | Tài liệu 05 mục 8 | Cần sửa: đang dùng giá tại lúc lập hóa đơn |  |
| BR32 | Chỉ số gắn với phòng. Số cũ của kỳ này là số mới của kỳ liền trước, kể cả khi đổi khách; chỉ khác khi thay đồng hồ. Khi nước tính theo người thì không ghi số nước, số nước của phòng giữ nguyên (CR-09). | 5 | 5.2.1 | Đề xuất | Lỗi L9, L10 | Cần sửa: đang gắn với hợp đồng |  |
| BR33 | Mỗi kỳ ghi một lần cho mỗi phòng. Số mới không nhỏ hơn số cũ, trừ khi thay đồng hồ. | 5 | 5.2.1, 5.2.4 | Có căn cứ | `MeterReadingService.cs:65-84`; `ApplicationDbContext.cs:26-28` | Khớp |  |
| BR34 | Tiêu thụ gấp 2 lần trung bình 3 kỳ trước, hoặc bằng 0 khi phòng có người ở, thì cảnh báo nhưng vẫn cho lưu. | 5 | 5.2.3 | Đề xuất | Ngưỡng do tôi đề xuất | Chưa có |  |
| BR35 | Chỉ số sai: chưa lập hóa đơn thì sửa trực tiếp; đã lập thì phải hủy hóa đơn trước. Chỉ sửa kỳ gần nhất; lưu số trước khi sửa và lý do. | 5 | 5.2.2 | Đề xuất | Tránh lệch số giữa các kỳ | Chưa có |  |

### Hóa đơn

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR36 | Phải có chỉ số của kỳ thì mới lập được hóa đơn. | 6 | 6.1.1 | Có căn cứ | `InvoiceService.cs:52-58` | Khớp |  |
| BR37 | Mỗi hợp đồng có một hóa đơn định kỳ mỗi kỳ, không tính hóa đơn đã hủy. Hóa đơn tất toán là loại riêng. | 6 | 6.1.1, 6.1.2 | Có căn cứ | `ApplicationDbContext.cs:37-41` | Cần sửa: chưa có loại tất toán |  |
| BR38 | Tháng đầu và tháng cuối tính tiền phòng theo số ngày ở chia số ngày của tháng. | 6 | 6.1.1, 6.1.2 | Có căn cứ | Quyết định Q6 | Cần sửa: đang luôn tính đủ tháng |  |
| BR39 | Trong tháng tính lẻ, phí dịch vụ theo phòng và theo người cũng nhân cùng tỷ lệ. Điện, nước tính theo chỉ số. | 6 | 6.1.1, 6.1.2 | Đề xuất | Suy ra từ Q6 | Chưa có |  |
| BR40 | Hóa đơn chỉ chứa phát sinh của kỳ. Nợ kỳ trước in thành dòng riêng để khách biết, không cộng vào tổng hóa đơn. | 6 | 6.1.1, 6.1.6 | Có căn cứ | Quyết định Q8 | Khớp (sửa ở Đợt 0) | BR-07 |
| BR41 | Hạn thanh toán mặc định là 10 ngày sau ngày lập, sửa được. Còn nợ sau hạn là quá hạn. | 6 | 6.1.1, 6.3.2 | Có căn cứ | `InvoiceService.cs:134` | Cần sửa: có lưu nhưng chưa dùng |  |
| BR42 | Giảm trừ không được làm tổng hóa đơn âm. | 6 | 6.1.1 | Đề xuất | `InvoiceService.cs:120-123` không kiểm tra | Cần sửa |  |
| BR43 | Hóa đơn đã có tiền thu thì không hủy được. Hủy phải có lý do; tạm ứng đã trừ được cộng lại. | 6 | 6.1.3 | Có căn cứ | `InvoiceService.cs:228-239` | Cần sửa: chưa lưu lý do |  |
| BR44 | Hóa đơn sai sau khi đã thu: hủy khoản thu, hủy hóa đơn, rồi lập lại. Từ GĐ2 có thể ghi khoản điều chỉnh. | 6 | 6.2.4, 6.1.3, 6.1.4 | Có căn cứ | Quyết định Q10 | Chưa có |  |
| BR45 | Hợp đồng và hóa đơn giữ nguyên tên khách, mã phòng, giá tại thời điểm lập. Sửa hồ sơ phòng hoặc khách không làm đổi chứng từ cũ. | 4, 6 | 4.1.2, 6.1.1, 6.1.6 | Đề xuất | Đơn giá đã giữ: `InvoiceDetail.cs:14` | Cần sửa: tên khách và mã phòng đang đọc theo hồ sơ hiện tại (`InvoicePdfGenerator.cs:44-45`) |  |
| BR46 | Bản in là phiếu tính tiền nội bộ, không phải hóa đơn điện tử. | 6 | 6.1.6 | Có căn cứ | `InvoicePdfGenerator.cs:133` | Khớp |  |

### Thanh toán và công nợ

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR47 | Số tiền thu phải lớn hơn 0 và không vượt số còn thiếu. Được thu nhiều lần; trạng thái hóa đơn tự tính theo số đã thu. | 6 | 6.2.1, 6.2.3 | Có căn cứ | `PaymentService.cs:20-43` | Khớp |  |
| BR48 | Một lần trả cho nhiều hóa đơn thì trừ vào hóa đơn cũ nhất trước. | 6 | 6.2.1, 6.2.3, 6.3.1 | Có căn cứ | Quyết định Q8 | Cần sửa: mỗi khoản thu đang gắn đúng một hóa đơn (`Payment.cs:7`) |  |
| BR49 | Chuyển khoản do chủ nhà trọ tự kiểm tra tài khoản ngân hàng, nhập mã giao dịch rồi xác nhận. Hệ thống không kết nối ngân hàng. | 6 | 6.2.2, 6.2.3 | Có căn cứ | Quyết định Q15 | Cần sửa: chưa lưu hình thức và mã giao dịch |  |
| BR50 | Một mã giao dịch chỉ được ghi nhận một lần. Nếu một lần chuyển trả nhiều hóa đơn thì ghi một khoản thu rồi phân bổ. | 6 | 6.2.3 | Đề xuất | Tránh ghi một lần chuyển thành hai khoản | Chưa có |  |
| BR51 | Không thu tiền trên hóa đơn đã hủy. | 6 | 6.2.1, 6.2.3 | Đề xuất | Lỗi L4 | Khớp (sửa ở Đợt 0) |  |
| BR52 | Khoản thu ghi nhầm thì hủy kèm lý do, không xóa; công nợ được tính lại. | 6 | 6.2.4 | Có căn cứ | Quyết định Q10 | Chưa có |  |
| BR53 | Công nợ = tổng phát sinh trừ tổng đã thu của các hóa đơn chưa hủy. Mỗi khoản nợ chỉ tính một lần. | 6, 9 | 6.3.1, 9.1 | Có căn cứ | Quyết định Q8 | Khớp (sửa ở Đợt 0) |  |

### Thu chi và báo cáo

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR54 | Tiền cọc và tạm ứng lúc thu là tiền giữ hộ, không phải doanh thu. Tạm ứng thành doanh thu khi trừ vào hóa đơn; cọc thành thu nhập khi khách mất cọc. | 4, 7, 9 | 4.2.1, 7.4, 9.3.1 | Đề xuất | Tránh tính doanh thu hai lần | Chưa có |  |
| BR55 | Báo cáo tách hai số: doanh thu phát sinh (theo hóa đơn của kỳ) và tiền thực thu (theo ngày thu). | 9 | 9.1, 9.3.1 | Có căn cứ | Yêu cầu ban đầu, mục IV.7 | Cần sửa: đang trộn hai số (L11) |  |
| BR56 | Không lập phiếu thu cho tiền đã ghi qua hóa đơn, cọc hoặc tạm ứng. | 7 | 7.2, 7.4 | Có căn cứ | Yêu cầu ban đầu, mục IV.7 | Chưa có |  |
| BR57 | Lợi nhuận = doanh thu phát sinh − chi phí. Hoàn cọc không phải chi phí. | 7, 9 | 7.3, 9.3.2, 9.3.3 | Đề xuất | Đi kèm quy tắc về cọc | Chưa có |  |

### Sửa chữa, thông báo và chứng từ

| Mã | Nội dung | Phân hệ | Chức năng | Trạng thái | Căn cứ | So với mã nguồn | Mã cũ |
|---|---|---|---|---|---|---|---|
| BR58 | Mỗi lần sửa chữa phải ghi bên chịu phí. Chủ nhà trọ chịu thì lập phiếu chi; khách chịu thì đưa vào hóa đơn kỳ sau. | 6, 7, 8 | 8.1.3, 7.3, 6.1.1 | Đề xuất | Quy trình 8 | Chưa có. Trong MVP nhập ở mục phí khác |  |
| BR59 | Hệ thống chỉ soạn nội dung thông báo. Chủ nhà trọ tự gửi cho khách. | 8 | 8.3.1 | Có căn cứ | Quyết định Q13 | Chưa có |  |
| BR60 | Hợp đồng và chứng từ tiền không xóa, chỉ hủy hoặc kết thúc kèm lý do và thời điểm. Mọi thay đổi được ghi nhật ký. | 1, 4, 6, 7 | 1.3, 4.4.2, 6.1.3, 6.2.4, 7.2, 7.3 | Đề xuất | Tài liệu 05 mục 8 | Mã nguồn không có thao tác xóa; chưa có nhật ký |  |

## 3. Trả lời 17 tình huống bạn nêu

| Tình huống | Quy tắc |
|---|---|
| Một phòng có thể có nhiều người thuê hay không | BR10 |
| Một người có thể tham gia nhiều hợp đồng hay không | BR12 |
| Một phòng có nhiều hợp đồng hiệu lực cùng lúc hay không | BR11 |
| Điều kiện để phòng sang đang thuê | BR05, BR08 |
| Điều kiện để phòng trở về trống | BR06, BR25 |
| Hợp đồng hết hạn nhưng chưa thanh lý | BR21, BR20 |
| Thay đổi giá thuê giữa kỳ | BR23 |
| Thay đổi đơn giá điện nước | BR31 |
| Chỉ số điện nước bất thường | BR34, BR33 |
| Ghi sai chỉ số | BR35 |
| Hóa đơn đã thanh toán nhưng cần điều chỉnh | BR44, BR52 |
| Thanh toán một phần | BR47, BR48 |
| Khách trả phòng trước hạn | BR24 |
| Khấu trừ và hoàn trả tiền cọc | BR26, BR27 |
| Chuyển phòng giữa kỳ | BR28, BR38 |
| Công nợ khi thanh lý hợp đồng | BR26, BR27 |
| Dữ liệu lịch sử khi đổi thông tin phòng hoặc khách | BR45, BR09, BR13 |

## 4. Đề xuất nên xem lại trước

Các đề xuất khác chủ yếu để sửa lỗi hoặc giữ sổ sách đúng. Năm điều dưới đây là lựa chọn kinh doanh, nên bạn hoặc chủ nhà trọ cần xem.

| Mã | Nội dung | Vì sao nên xem |
|---|---|---|
| BR54 | Tiền cọc và tạm ứng lúc thu là tiền giữ hộ, không phải doanh thu. Tạm ứng thành doanh thu khi trừ vào hóa đơn; cọc thành thu nhập khi khách mất cọc. | Ảnh hưởng tới mọi con số doanh thu |
| BR39 | Trong tháng tính lẻ, phí dịch vụ theo phòng và theo người cũng nhân cùng tỷ lệ. Điện, nước tính theo chỉ số. | Q6 mới chốt cho tiền phòng, chưa nói tới phí dịch vụ |
| BR14 | Phí theo đầu người tính theo số người đang ở vào ngày chốt chỉ số của kỳ, gồm cả người đại diện. | Quyết định người đến hoặc đi giữa kỳ có bị tính phí không |
| BR23 | Giá thuê mới áp dụng từ kỳ hóa đơn đầu tiên bắt đầu sau ngày hiệu lực. Không tách hai giá trong một kỳ. | Quyết định tháng nào bắt đầu thu giá mới |
| BR34 | Tiêu thụ gấp 2 lần trung bình 3 kỳ trước, hoặc bằng 0 khi phòng có người ở, thì cảnh báo nhưng vẫn cho lưu. | Ngưỡng 2 lần là ước chừng, nên chỉnh theo thực tế |
