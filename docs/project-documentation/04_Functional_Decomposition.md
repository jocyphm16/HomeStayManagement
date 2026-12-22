# 04. Danh mục chức năng và BFD

| Mục | Nội dung |
|---|---|
| Mục đích | Đối chiếu từng chức năng trong BFD đã chốt với mã nguồn hiện tại, để truy vết từ nghiệp vụ đến Controller, View và Model |
| Đối tượng đọc | BA, lập trình viên, người nghiệm thu |
| Phạm vi | 9 phân hệ, 70 chức năng lá của BFD bản v1.4 |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | BFD: [tài liệu 05 của BA](../business-analysis/05_Functional_Decomposition.md). Hiện trạng: mã nguồn nhánh `main` commit `7f225d6` |

Tài liệu liên quan: [03. Phân tích nghiệp vụ](03_Business_Analysis.md) (yêu cầu FR theo từng chức năng), [15. Ma trận truy vết](15_Requirements_Traceability_Matrix.md), [tài liệu 08 của BA](../business-analysis/08_Development_Roadmap.md) (chức năng theo đợt).

## Mục lục

- [4.1. BFD đã chốt](#41-bfd-đã-chốt)
- [4.2. Tổng hợp hiện trạng](#42-tổng-hợp-hiện-trạng)
- [4.3. Mô tả từng chức năng](#43-mô-tả-từng-chức-năng)
- [4.4. Bảng đối chiếu chức năng với mã nguồn](#44-bảng-đối-chiếu-chức-năng-với-mã-nguồn)
- [4.5. Hiện trạng khác với tài liệu 05](#45-hiện-trạng-khác-với-tài-liệu-05)
- [4.6. Điểm cần lưu ý và đề xuất](#46-điểm-cần-lưu-ý-và-đề-xuất)

## 4.1. BFD đã chốt

BFD được xây dựng và chốt trong các ngày 21–22/12/2026, ghi vết ở [tài liệu 00](../business-analysis/00_Change_Log.md): bản v1.0 có 10 phân hệ, 81 chức năng lá; bản v1.1 bỏ hướng SaaS và cổng người thuê (CR-02, CR-03) còn **9 phân hệ, 70 chức năng lá**; từ v1.2 đến v1.8 cấu trúc không đổi. Tài liệu này giữ nguyên mã chức năng, không đánh lại.

Quy ước: cấp 1 là phân hệ, cấp 2 là nhóm hoặc chức năng, cấp 3 là chức năng lá. Actor duy nhất là **chủ nhà trọ (CT)**. GĐ1 là MVP, GĐ2 là giai đoạn nâng cao.

Sơ đồ (sửa bằng draw.io, ảnh PNG để xem nhanh):

| Sơ đồ | Bản sửa được | Ảnh |
|---|---|---|
| BFD đầy đủ một trang | [BFD_Day_du.drawio](../business-analysis/diagrams/BFD_Day_du.drawio) | [PNG](../business-analysis/diagrams/png/BFD_Day_du.png) |
| BFD tổng thể (cấp 1) | [BFD_00_Tong_the.drawio](../business-analysis/diagrams/BFD_00_Tong_the.drawio) | [PNG](../business-analysis/diagrams/png/BFD_00_Tong_the.png) |
| BFD từng phân hệ | `BFD_01_Tai_khoan` đến `BFD_09_Bao_cao_thong_ke` trong [diagrams](../business-analysis/diagrams/) | thư mục [png](../business-analysis/diagrams/png/) |
| BFD dạng văn bản Mermaid | [BFD_Mermaid.md](../business-analysis/diagrams/BFD_Mermaid.md) | |

![BFD tổng thể](../business-analysis/diagrams/png/BFD_00_Tong_the.png)

Lưu ý: ký hiệu hiện trạng (●, ◐, ○) trên các sơ đồ và trong tài liệu 05 phản ánh mã nguồn **trước** Đợt 0, không phải hiện tại. Hiện trạng đúng xem mục 4.2 và 4.4 dưới đây.

## 4.2. Tổng hợp hiện trạng

Trạng thái: **Đã có** là có màn hình và xử lý trong mã, đã chạy kiểm thử tự động (tài liệu 12); **Một phần** là có nhưng thiếu quy tắc đã chốt; **Chưa có** là chưa có mã.

| Phân hệ | Số chức năng lá | Đã có | Một phần | Chưa có |
|---|---|---|---|---|
| 1. Quản lý tài khoản | 3 | 2 | 0 | 1 |
| 2. Quản lý cơ sở và phòng trọ | 9 | 6 | 0 | 3 |
| 3. Quản lý khách thuê | 5 | 3 | 0 | 2 |
| 4. Quản lý hợp đồng thuê | 14 | 10 | 2 | 2 |
| 5. Quản lý điện, nước và dịch vụ | 8 | 6 | 1 | 1 |
| 6. Quản lý hóa đơn và thanh toán | 13 | 10 | 1 | 2 |
| 7. Quản lý thu chi | 4 | 0 | 0 | 4 |
| 8. Quản lý vận hành và bảo trì | 6 | 4 | 0 | 2 |
| 9. Báo cáo và thống kê | 8 | 0 | 1 | 7 |
| **Tổng** | **70** | **41** | **5** | **24** |

| Giai đoạn | Số chức năng lá | Đã có | Một phần | Chưa có |
|---|---|---|---|---|
| GĐ1 | 39 | 34 | 4 | 1 |
| GĐ2 | 31 | 7 | 1 | 23 |

Chức năng GĐ1 (MVP) còn thiếu hoặc mới làm một phần: 4.2.3 Hoàn trả, khấu trừ tiền cọc (một phần); 4.4.2 Thanh lý hợp đồng (một phần); 6.1.1 Lập hóa đơn định kỳ (một phần); 6.1.2 Lập hóa đơn tất toán (chưa có); 9.1 Theo dõi tổng quan (một phần). Đây là phạm vi của Đợt 4 và Đợt 5 trong lộ trình.

Chức năng GĐ2 đã làm sớm: 2.3.1 Khai báo tài sản, thiết bị; 2.3.2 Kiểm kê tình trạng tài sản; 4.4.1 Lập biên bản bàn giao phòng; 5.2.3 Cảnh báo chỉ số bất thường; 8.1.1 Ghi nhận yêu cầu sửa chữa; 8.1.2 Giao việc cho thợ; 8.1.3 Cập nhật tiến độ và kết quả; 8.2 Tra cứu lịch sử bảo trì. Phần lớn làm theo CR-08 (đồ đạc, bàn giao, sửa chữa), riêng 5.2.3 là gợi ý có sẵn trong màn hình ghi chỉ số.

## 4.3. Mô tả từng chức năng

Mỗi bảng ứng với một phân hệ. Cột "Dữ liệu" là bảng database được đọc hoặc ghi; tên cột, ý nghĩa xem [07. Cơ sở dữ liệu](07_Database_Documentation.md). Cột "Ưu tiên" theo MoSCoW (Must: MVP Đợt 0–5; Should: làm sớm hoặc GĐ2 Đợt 6–8; Could: GĐ2 Đợt 9–10), là đề xuất của tài liệu này dựa trên thứ tự đợt đã chốt.

### 1. Quản lý tài khoản

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 1.1 | Đăng nhập, đăng xuất | 1 Quản lý tài khoản | Xác nhận chủ nhà trọ trước khi vào hệ thống | Users | GĐ1, Đợt 1 | Must | Đã có | Khóa 15 phút sau 5 lần sai; đăng nhập không phân biệt hoa thường tên |
| 1.2 | Cập nhật hồ sơ và mật khẩu | 1 Quản lý tài khoản | Sửa thông tin cá nhân, đổi mật khẩu, lấy lại mật khẩu khi quên | Users | GĐ1, Đợt 1 | Must | Đã có | Bắt đổi mật khẩu lần đầu; mã khôi phục dùng một lần |
| 1.3 | Theo dõi nhật ký thao tác | 1 Quản lý tài khoản | Tra cứu đã thay đổi gì, lúc nào | — | GĐ2, Đợt 6 | Should | Chưa có | GĐ2, Đợt 6 |

### 2. Quản lý cơ sở và phòng trọ

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 2.1.1 | Cập nhật thông tin cơ sở | 2.1 Quản lý cơ sở | Tên, điện thoại, địa chỉ in trên chứng từ | Properties | GĐ1, Đợt 1 | Must | Đã có | Chỉ một cơ sở, tạo sẵn |
| 2.1.2 | Thiết lập tài khoản nhận tiền | 2.1 Quản lý cơ sở | Ngân hàng, số tài khoản dùng để tạo mã QR | Properties | GĐ1, Đợt 1 | Must | Đã có | Danh sách ngân hàng ở Helpers/VietQrBankList.cs |
| 2.1.3 | Mở, ngừng hoạt động cơ sở | 2.1 Quản lý cơ sở | Thêm cơ sở mới, ngừng cơ sở không còn kinh doanh | — | GĐ2, Đợt 6 | Should | Chưa có | GĐ2, Đợt 6 |
| 2.1.4 | Quản lý tòa nhà, tầng | 2.1 Quản lý cơ sở | Chia cơ sở thành tòa, tầng để lọc và ghi chỉ số theo tuyến | — | GĐ2, Đợt 6 | Should | Chưa có | GĐ2, Đợt 6 |
| 2.2.1 | Quản lý loại phòng | 2.2 Quản lý phòng | Nhóm phòng cùng tiêu chuẩn và mức giá | — | GĐ2, Đợt 6 | Should | Chưa có | GĐ2, Đợt 6 |
| 2.2.2 | Quản lý hồ sơ phòng | 2.2 Quản lý phòng | Thêm, sửa, ngừng sử dụng phòng; gồm diện tích và giá niêm yết | Rooms | GĐ1, Đợt 1 | Must | Đã có |  |
| 2.2.3 | Theo dõi trạng thái phòng | 2.2 Quản lý phòng | Trống, đang thuê, đang sửa chữa | Rooms | GĐ1, Đợt 1 | Must | Đã có | Đang thuê do hợp đồng quyết định (BR07) |
| 2.3.1 | Khai báo tài sản, thiết bị | 2.3 Quản lý tài sản trong phòng | Danh sách đồ đạc, thiết bị theo phòng, kèm giá trị đền bù | RoomAssets | GĐ2, Đợt 2b | Should | Đã có | Làm sớm theo CR-08 |
| 2.3.2 | Kiểm kê tình trạng tài sản | 2.3 Quản lý tài sản trong phòng | Ghi nhận còn, hỏng, mất tại một thời điểm | Handovers, HandoverItems, RoomAssets | GĐ2, Đợt 2b | Should | Đã có | Kiểm kê qua biên bản nhận, trả phòng; làm sớm theo CR-08 |

### 3. Quản lý khách thuê

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 3.1.1 | Quản lý thông tin khách thuê | 3.1 Quản lý hồ sơ khách thuê | Họ tên, điện thoại, số CCCD, liên hệ khẩn cấp | Tenants | GĐ1, Đợt 2 | Must | Đã có | Cảnh báo trùng CCCD |
| 3.1.2 | Lưu trữ giấy tờ tùy thân | 3.1 Quản lý hồ sơ khách thuê | Ảnh giấy tờ, ngày cấp, nơi cấp | — | GĐ2, Đợt 7 | Should | Chưa có | Chỉ lưu số CCCD, chưa lưu ảnh giấy tờ; GĐ2, Đợt 7 |
| 3.2.1 | Đăng ký người ở cùng | 3.2 Quản lý người ở cùng | Thêm người ở vào hợp đồng, kèm ngày bắt đầu ở | ContractOccupants, Tenants | GĐ1, Đợt 2 | Must | Đã có |  |
| 3.2.2 | Kết thúc ở cùng | 3.2 Quản lý người ở cùng | Ghi ngày rời đi, giữ lại lịch sử | ContractOccupants | GĐ1, Đợt 2 | Must | Đã có | Ghi ngày đi, không xóa |
| 3.3 | Theo dõi khai báo tạm trú | 3 Quản lý khách thuê | Tình trạng khai báo và thời hạn tạm trú của từng người ở | — | GĐ2, Đợt 7 | Should | Chưa có | GĐ2, Đợt 7 |

### 4. Quản lý hợp đồng thuê

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 4.1.1 | Ghi nhận giữ chỗ phòng | 4.1 Lập hợp đồng | Giữ phòng cho khách trước khi ký, có thể kèm tiền giữ chỗ | — | GĐ2, Đợt 7 | Should | Chưa có | GĐ2, Đợt 7 |
| 4.1.2 | Lập hợp đồng thuê | 4.1 Lập hợp đồng | Chọn phòng, khách, thời hạn, giá thuê, cọc và tạm ứng | Contracts, ServiceRegistrations, Rooms | GĐ1, Đợt 2 | Must | Đã có |  |
| 4.1.3 | Xuất hợp đồng PDF | 4.1 Lập hợp đồng | In hợp đồng để hai bên ký | Contracts, Properties, ServiceTypes | GĐ1, Đợt 2 | Must | Đã có |  |
| 4.2.1 | Ghi nhận thu cọc và tạm ứng | 4.2 Quản lý tiền cọc và tạm ứng | Số tiền, ngày thu, hình thức thu khi ký hợp đồng | HeldMoneyEntries | GĐ1, Đợt 2 | Must | Đã có | Không ghi vượt mức thỏa thuận |
| 4.2.2 | Theo dõi số dư cọc và tạm ứng | 4.2 Quản lý tiền cọc và tạm ứng | Còn giữ bao nhiêu, đã trừ vào kỳ nào | HeldMoneyEntries | GĐ1, Đợt 2 | Must | Đã có | Số dư tính từ sổ |
| 4.2.3 | Hoàn trả, khấu trừ tiền cọc | 4.2 Quản lý tiền cọc và tạm ứng | Quyết toán cọc và tạm ứng khi kết thúc hợp đồng | Contracts, HeldMoneyEntries | GĐ1, Đợt 5 | Must | Một phần | Tính tiền hoàn (BR26); chưa xét mất cọc khi trả trước hạn (BR24), chưa ghi hóa đơn đã cấn trừ (BR27); Đợt 5 |
| 4.3.1 | Theo dõi hợp đồng sắp hết hạn | 4.3 Gia hạn và thay đổi hợp đồng | Danh sách hợp đồng còn từ 30 ngày trở xuống và hợp đồng đã quá hạn | Contracts | GĐ1, Đợt 2 | Must | Đã có | Mốc 30 ngày: DisplayText.ExpiryWarningDays |
| 4.3.2 | Gia hạn hợp đồng | 4.3 Gia hạn và thay đổi hợp đồng | Đổi ngày kết thúc và giá thuê, giữ nguyên cọc và tạm ứng | Contracts, ContractChanges | GĐ1, Đợt 2 | Must | Đã có |  |
| 4.3.3 | Xác nhận không gia hạn | 4.3 Gia hạn và thay đổi hợp đồng | Chốt khách sẽ rời đi, bắt đầu trừ tạm ứng vào tiền phòng | Contracts | GĐ1, Đợt 2 | Must | Đã có |  |
| 4.3.4 | Cập nhật điều khoản hợp đồng | 4.3 Gia hạn và thay đổi hợp đồng | Sửa sai hoặc ghi phụ lục khi hai bên thỏa thuận lại | Contracts, ContractChanges | GĐ1, Đợt 2 | Must | Đã có | Đổi giá thuê, mức cọc |
| 4.3.5 | Chuyển phòng | 4.3 Gia hạn và thay đổi hợp đồng | Chuyển khách sang phòng khác, mang theo cọc và công nợ | — | GĐ2, Đợt 7 | Should | Chưa có | GĐ2, Đợt 7 |
| 4.4.1 | Lập biên bản bàn giao phòng | 4.4 Bàn giao và thanh lý hợp đồng | Tình trạng phòng, tài sản, chỉ số khi nhận và khi trả phòng | Handovers, HandoverItems | GĐ2, Đợt 2b | Should | Đã có | Làm sớm theo CR-08; in PDF bằng HandoverPdfGenerator |
| 4.4.2 | Thanh lý hợp đồng | 4.4 Bàn giao và thanh lý hợp đồng | Chốt công nợ, kết thúc hợp đồng, trả phòng về trạng thái trống | Contracts, HeldMoneyEntries, Rooms | GĐ1, Đợt 5 | Must | Một phần | Chưa chốt chỉ số, chưa có hóa đơn cuối (L3, BR25); Đợt 5 |
| 4.5 | Tra cứu lịch sử thuê | 4 Quản lý hợp đồng thuê | Ai đã thuê phòng nào, từ khi nào đến khi nào | Contracts, ContractOccupants | GĐ1, Đợt 2 | Must | Đã có |  |

### 5. Quản lý điện, nước và dịch vụ

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 5.1.1 | Quản lý danh mục dịch vụ | 5.1 Quản lý dịch vụ và đơn giá | Khai báo dịch vụ và cách tính phí | ServiceTypes | GĐ1, Đợt 3 | Must | Đã có |  |
| 5.1.2 | Thiết lập đơn giá | 5.1 Quản lý dịch vụ và đơn giá | Đơn giá điện, nước, dịch vụ kèm ngày bắt đầu áp dụng | ServicePrices | GĐ1, Đợt 3 | Must | Đã có | Nước có cách tính theo đồng hồ hoặc theo người kèm ngày áp dụng (CR-09) |
| 5.1.3 | Đăng ký dịch vụ cho phòng | 5.1 Quản lý dịch vụ và đơn giá | Phòng nào dùng dịch vụ gì, số lượng bao nhiêu | ServiceRegistrations | GĐ1, Đợt 3 | Must | Đã có | Đăng ký theo hợp đồng |
| 5.2.1 | Ghi chỉ số định kỳ | 5.2 Quản lý chỉ số điện, nước | Nhập số điện, nước mới của tất cả phòng đang thuê trong kỳ | MeterReadings | GĐ1, Đợt 3 | Must | Đã có | Số cũ nối theo phòng (BR32); không hỏi số nước khi nước tính theo người (CR-09) |
| 5.2.2 | Điều chỉnh chỉ số ghi sai | 5.2 Quản lý chỉ số điện, nước | Sửa chỉ số khi chưa lập hóa đơn; đã lập thì phải hủy hóa đơn trước | MeterReadings, MeterReadingAdjustments | GĐ1, Đợt 3 | Must | Đã có |  |
| 5.2.3 | Cảnh báo chỉ số bất thường | 5.2 Quản lý chỉ số điện, nước | Báo khi mức tiêu thụ lệch nhiều so với các kỳ trước | MeterReadings | GĐ2, Đợt 8 | Should | Một phần | Chỉ nhắc khi số dùng gấp đôi tháng trước lúc đang gõ; chưa theo trung bình 3 kỳ (BR34); GĐ2, Đợt 8 |
| 5.2.4 | Ghi nhận thay đồng hồ | 5.2 Quản lý chỉ số điện, nước | Chốt số đồng hồ cũ và nhận số đầu của đồng hồ mới | — | GĐ2, Đợt 8 | Should | Chưa có | GĐ2, Đợt 8. Có cách làm tạm, xem tài liệu 08 của BA |
| 5.2.5 | Tra cứu lịch sử chỉ số | 5.2 Quản lý chỉ số điện, nước | Chỉ số và mức tiêu thụ qua các kỳ | MeterReadings, MeterReadingAdjustments | GĐ1, Đợt 3 | Must | Đã có |  |

### 6. Quản lý hóa đơn và thanh toán

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 6.1.1 | Lập hóa đơn định kỳ | 6.1 Quản lý hóa đơn | Tổng hợp tiền phòng, điện, nước, dịch vụ, phí khác, giảm trừ | Invoices, InvoiceDetails, HeldMoneyEntries | GĐ1, Đợt 4 | Must | Một phần | Chưa tính tháng đầu theo số ngày ở (BR38, BR39); Đợt 4 |
| 6.1.2 | Lập hóa đơn tất toán | 6.1 Quản lý hóa đơn | Hóa đơn cuối khi khách trả phòng giữa kỳ | — | GĐ1, Đợt 5 | Must | Chưa có | Đợt 5 |
| 6.1.3 | Hủy hóa đơn | 6.1 Quản lý hóa đơn | Hủy hóa đơn lập nhầm khi chưa thu tiền | Invoices, HeldMoneyEntries | GĐ1, Đợt 4 | Must | Đã có | Chưa bắt ghi lý do (BR43) |
| 6.1.4 | Điều chỉnh hóa đơn đã thu | 6.1 Quản lý hóa đơn | Ghi khoản chênh lệch thay vì sửa hóa đơn cũ | — | GĐ2, Đợt 9 | Could | Chưa có | GĐ2, Đợt 9 |
| 6.1.5 | Tra cứu hóa đơn | 6.1 Quản lý hóa đơn | Danh sách, chi tiết và trạng thái hóa đơn | Invoices, InvoiceDetails, Payments | GĐ1, Đợt 4 | Must | Đã có |  |
| 6.1.6 | Xuất hóa đơn PDF | 6.1 Quản lý hóa đơn | In hoặc gửi phiếu tính tiền cho khách | Invoices, InvoiceDetails | GĐ1, Đợt 4 | Must | Đã có |  |
| 6.2.1 | Ghi nhận thu tiền mặt | 6.2 Quản lý thanh toán | Thu đủ hoặc thu một phần bằng tiền mặt | Payments, Invoices | GĐ1, Đợt 4 | Must | Đã có |  |
| 6.2.2 | Tạo mã QR thanh toán | 6.2 Quản lý thanh toán | Mã chuyển khoản điền sẵn số tiền còn thiếu và mã hóa đơn | Properties, Invoices | GĐ1, Đợt 4 | Must | Đã có | Helpers/VietQrHelper.cs, thư viện QRCoder |
| 6.2.3 | Xác nhận chuyển khoản | 6.2 Quản lý thanh toán | Chủ nhà trọ tự kiểm tra tài khoản ngân hàng, nhập mã giao dịch và số tiền rồi xác nhận | Payments | GĐ1, Đợt 4 | Must | Đã có | Mã giao dịch bắt buộc, không trùng; chưa phân bổ một lần chuyển cho nhiều hóa đơn (BR48, BR50) |
| 6.2.4 | Hủy khoản thu ghi nhầm | 6.2 Quản lý thanh toán | Hủy khoản thu kèm lý do, trả lại công nợ | Payments, Invoices | GĐ1, Đợt 4 | Must | Đã có |  |
| 6.2.5 | Tra cứu lịch sử thanh toán | 6.2 Quản lý thanh toán | Các lần nộp tiền theo hóa đơn, phòng, khách | Payments | GĐ1, Đợt 4 | Must | Đã có |  |
| 6.3.1 | Theo dõi công nợ | 6.3 Quản lý công nợ | Số tiền còn nợ theo phòng, khách | Invoices | GĐ1, Đợt 4 | Must | Đã có |  |
| 6.3.2 | Theo dõi hóa đơn quá hạn | 6.3 Quản lý công nợ | Hóa đơn chưa thu đủ sau hạn thanh toán | Invoices | GĐ1, Đợt 4 | Must | Đã có | Trễ hạn tính theo DueDate |

### 7. Quản lý thu chi

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 7.1 | Quản lý danh mục thu chi | 7 Quản lý thu chi | Phân loại khoản thu, chi (vận hành, sửa chữa, thuế…) | — | GĐ2, Đợt 9 | Could | Chưa có | GĐ2, Đợt 9 |
| 7.2 | Lập phiếu thu | 7 Quản lý thu chi | Khoản thu ngoài hóa đơn và ngoài tiền cọc | — | GĐ2, Đợt 9 | Could | Chưa có | GĐ2, Đợt 9 |
| 7.3 | Lập phiếu chi | 7 Quản lý thu chi | Chi vận hành, sửa chữa, hoàn cọc | — | GĐ2, Đợt 9 | Could | Chưa có | GĐ2, Đợt 9 |
| 7.4 | Theo dõi sổ quỹ | 7 Quản lý thu chi | Tiền vào, ra và số dư theo tiền mặt, tài khoản | — | GĐ2, Đợt 9 | Could | Chưa có | GĐ2, Đợt 9 |

### 8. Quản lý vận hành và bảo trì

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 8.1.1 | Ghi nhận yêu cầu sửa chữa | 8.1 Quản lý sửa chữa | Ghi lại sự cố do khách báo hoặc tự phát hiện | Repairs | GĐ2, Đợt 2b | Should | Đã có | Làm sớm theo CR-08 |
| 8.1.2 | Giao việc cho thợ | 8.1 Quản lý sửa chữa | Chọn thợ, hẹn ngày sửa, chi phí dự kiến | Repairs | GĐ2, Đợt 2b | Should | Đã có | Làm sớm theo CR-08; không có danh sách thợ riêng |
| 8.1.3 | Cập nhật tiến độ và kết quả | 8.1 Quản lý sửa chữa | Đang làm, hoàn thành, chi phí, bên chịu phí | Repairs, RoomAssets, InvoiceDetails | GĐ2, Đợt 2b | Should | Đã có | Khách chịu thì vào hóa đơn kế tiếp; chủ trọ chịu chưa có phiếu chi (7.3) |
| 8.2 | Tra cứu lịch sử bảo trì | 8 Quản lý vận hành và bảo trì | Các lần sửa chữa theo phòng, theo thiết bị | Repairs | GĐ2, Đợt 2b | Should | Đã có | Làm sớm theo CR-08 |
| 8.3.1 | Soạn thông báo cho khách thuê | 8.3 Quản lý thông báo | Soạn sẵn nội dung nhắc nợ, thông báo chung để in hoặc tự gửi | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |
| 8.3.2 | Thiết lập nhắc việc | 8.3 Quản lý thông báo | Tự nhắc chủ nhà trọ: đến kỳ ghi số, hóa đơn quá hạn, hợp đồng sắp hết hạn | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |

### 9. Báo cáo và thống kê

| Mã | Chức năng | Chức năng cha | Mục đích, mô tả nghiệp vụ | Dữ liệu | GĐ, đợt | Ưu tiên | Trạng thái | Ghi chú hiện trạng |
|---|---|---|---|---|---|---|---|---|
| 9.1 | Theo dõi tổng quan | 9 Báo cáo và thống kê | Tình trạng phòng, công nợ, việc cần xử lý trong ngày | Rooms, Contracts, Invoices | GĐ1, Đợt 5 | Must | Một phần | "Tiền tháng" là số đã thu của hóa đơn kỳ này, chưa tách thực thu theo ngày (L11, BR55); Đợt 5 |
| 9.2.1 | Thống kê tỷ lệ lấp đầy | 9.2 Thống kê vận hành | Tỷ lệ phòng có khách theo thời gian | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |
| 9.2.2 | Thống kê khách thuê và hợp đồng | 9.2 Thống kê vận hành | Khách mới, khách rời đi, hợp đồng theo trạng thái | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |
| 9.2.3 | Thống kê tiêu thụ điện, nước | 9.2 Thống kê vận hành | Mức dùng theo phòng, theo kỳ | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |
| 9.3.1 | Thống kê doanh thu | 9.3 Thống kê tài chính | Doanh thu phát sinh và tiền thực thu, trình bày tách riêng | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |
| 9.3.2 | Thống kê chi phí | 9.3 Thống kê tài chính | Theo loại chi, cơ sở, thời gian | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |
| 9.3.3 | Thống kê lợi nhuận | 9.3 Thống kê tài chính | Doanh thu trừ chi phí | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |
| 9.3.4 | Thống kê công nợ | 9.3 Thống kê tài chính | Nợ theo thời gian quá hạn, theo cơ sở | — | GĐ2, Đợt 10 | Could | Chưa có | GĐ2, Đợt 10 |

## 4.4. Bảng đối chiếu chức năng với mã nguồn

Controller nằm ở `Controllers/`, View ở `Views/`, Model (lớp thực thể) ở `Models/Entities/`. Tên action ghi theo method thật trong Controller. Chức năng chưa có thì để trống.

| Mã BFD | Chức năng | Actor | Trạng thái | Controller | View | Model |
|---|---|---|---|---|---|---|
| 1.1 | Đăng nhập, đăng xuất | CT | Đã có | `AccountController.Login, Logout` | Account/Login | User |
| 1.2 | Cập nhật hồ sơ và mật khẩu | CT | Đã có | `AccountController.Index, ChangePassword, ForgotPassword, NewRecoveryCode, RecoveryCode` | Account/Index, ChangePassword, ForgotPassword, RecoveryCode | User |
| 1.3 | Theo dõi nhật ký thao tác | CT | Chưa có |  |  |  |
| 2.1.1 | Cập nhật thông tin cơ sở | CT | Đã có | `SettingsController.Index` | Settings/Index | Property |
| 2.1.2 | Thiết lập tài khoản nhận tiền | CT | Đã có | `SettingsController.Index` | Settings/Index | Property |
| 2.1.3 | Mở, ngừng hoạt động cơ sở | CT | Chưa có |  |  |  |
| 2.1.4 | Quản lý tòa nhà, tầng | CT | Chưa có |  |  |  |
| 2.2.1 | Quản lý loại phòng | CT | Chưa có |  |  |  |
| 2.2.2 | Quản lý hồ sơ phòng | CT | Đã có | `RoomController.Index, Details, Create, Edit, Retire, Restore, Delete` | Room/Index, Details, Create, Edit | Room |
| 2.2.3 | Theo dõi trạng thái phòng | CT | Đã có | `RoomController.Edit; ContractService.CreateAsync, TerminateAsync` | Room/Index, Edit; DashBoard/Index | Room |
| 2.3.1 | Khai báo tài sản, thiết bị | CT | Đã có | `AssetController.Create, Edit, Remove` | Asset/Edit; Room/Details | RoomAsset |
| 2.3.2 | Kiểm kê tình trạng tài sản | CT | Đã có | `ContractController.Handover` | Contract/Handover | Handover, HandoverItem, RoomAsset |
| 3.1.1 | Quản lý thông tin khách thuê | CT | Đã có | `TenantController.Index, Details, Create, Edit` | Tenant/Index, Details, Create, Edit, _Form | Tenant |
| 3.1.2 | Lưu trữ giấy tờ tùy thân | CT | Chưa có |  |  |  |
| 3.2.1 | Đăng ký người ở cùng | CT | Đã có | `ContractController.AddOccupant` | Contract/AddOccupant, Details | ContractOccupant, Tenant |
| 3.2.2 | Kết thúc ở cùng | CT | Đã có | `ContractController.EditOccupant` | Contract/EditOccupant | ContractOccupant |
| 3.3 | Theo dõi khai báo tạm trú | CT | Chưa có |  |  |  |
| 4.1.1 | Ghi nhận giữ chỗ phòng | CT | Chưa có |  |  |  |
| 4.1.2 | Lập hợp đồng thuê | CT | Đã có | `ContractController.Create` | Contract/Create | Contract, ServiceRegistration |
| 4.1.3 | Xuất hợp đồng PDF | CT | Đã có | `ContractController.Print` | (PDF) Helpers/ContractPdfGenerator.cs | Contract, Property, ServiceType |
| 4.2.1 | Ghi nhận thu cọc và tạm ứng | CT | Đã có | `ContractController.Collect, CancelHeld` | Contract/Details | HeldMoneyEntry |
| 4.2.2 | Theo dõi số dư cọc và tạm ứng | CT | Đã có | `ContractController.Details` | Contract/Details | Contract, HeldMoneyEntry |
| 4.2.3 | Hoàn trả, khấu trừ tiền cọc | CT | Một phần | `ContractController.Terminate` | Contract/Details | Contract, HeldMoneyEntry |
| 4.3.1 | Theo dõi hợp đồng sắp hết hạn | CT | Đã có | `ContractController.Index; DashboardController.Index` | Contract/Index; DashBoard/Index | Contract |
| 4.3.2 | Gia hạn hợp đồng | CT | Đã có | `ContractController.Renew` | Contract/Renew | Contract, ContractChange |
| 4.3.3 | Xác nhận không gia hạn | CT | Đã có | `ContractController.ConfirmNotRenewing` | Contract/Details | Contract |
| 4.3.4 | Cập nhật điều khoản hợp đồng | CT | Đã có | `ContractController.Terms` | Contract/Terms | Contract, ContractChange |
| 4.3.5 | Chuyển phòng | CT | Chưa có |  |  |  |
| 4.4.1 | Lập biên bản bàn giao phòng | CT | Đã có | `ContractController.Handover, HandoverPrint` | Contract/Handover | Handover, HandoverItem |
| 4.4.2 | Thanh lý hợp đồng | CT | Một phần | `ContractController.Terminate` | Contract/Details | Contract |
| 4.5 | Tra cứu lịch sử thuê | CT | Đã có | `RoomController.Details; TenantController.Details` | Room/Details, Tenant/Details | Contract |
| 5.1.1 | Quản lý danh mục dịch vụ | CT | Đã có | `ServiceController.Index, Create, Edit, Save, Details, Stop, Restart, Delete` | Service/Index, Edit, Details | ServiceType |
| 5.1.2 | Thiết lập đơn giá | CT | Đã có | `ServiceController.AddPrice, DeletePrice` | Service/Details | ServicePrice |
| 5.1.3 | Đăng ký dịch vụ cho phòng | CT | Đã có | `ContractController.AddService, EndService; ServiceController.Register` | Contract/Details, Service/Details | ServiceRegistration |
| 5.2.1 | Ghi chỉ số định kỳ | CT | Đã có | `MeterReadingController.Index` | MeterReading/Index | MeterReading |
| 5.2.2 | Điều chỉnh chỉ số ghi sai | CT | Đã có | `MeterReadingController.Edit` | MeterReading/Edit | MeterReading, MeterReadingAdjustment |
| 5.2.3 | Cảnh báo chỉ số bất thường | CT | Một phần | `MeterReadingController.Index` | MeterReading/Index (script trong trang) | MeterReading |
| 5.2.4 | Ghi nhận thay đồng hồ | CT | Chưa có |  |  |  |
| 5.2.5 | Tra cứu lịch sử chỉ số | CT | Đã có | `RoomController.Details; MeterReadingController.Index` | Room/Details, MeterReading/Index | MeterReading |
| 6.1.1 | Lập hóa đơn định kỳ | CT | Một phần | `InvoiceController.Preview, Confirm` | Invoice/Preview | Invoice, InvoiceDetail |
| 6.1.2 | Lập hóa đơn tất toán | CT | Chưa có |  |  |  |
| 6.1.3 | Hủy hóa đơn | CT | Đã có | `InvoiceController.Cancel` | Invoice/Details | Invoice |
| 6.1.4 | Điều chỉnh hóa đơn đã thu | CT | Chưa có |  |  |  |
| 6.1.5 | Tra cứu hóa đơn | CT | Đã có | `InvoiceController.Index, Details` | Invoice/Index, Details | Invoice |
| 6.1.6 | Xuất hóa đơn PDF | CT | Đã có | `InvoiceController.ExportPdf` | (PDF) Helpers/InvoicePdfGenerator.cs | Invoice |
| 6.2.1 | Ghi nhận thu tiền mặt | CT | Đã có | `PaymentController.Create` | Invoice/Details | Payment |
| 6.2.2 | Tạo mã QR thanh toán | CT | Đã có | `InvoiceController.QrImage` | Invoice/Details | Property, Invoice |
| 6.2.3 | Xác nhận chuyển khoản | CT | Đã có | `PaymentController.Create` | Invoice/Details | Payment |
| 6.2.4 | Hủy khoản thu ghi nhầm | CT | Đã có | `PaymentController.Cancel` | Invoice/Details | Payment |
| 6.2.5 | Tra cứu lịch sử thanh toán | CT | Đã có | `PaymentController.Index` | Payment/Index | Payment |
| 6.3.1 | Theo dõi công nợ | CT | Đã có | `DebtController.Index` | Debt/Index | Invoice |
| 6.3.2 | Theo dõi hóa đơn quá hạn | CT | Đã có | `DebtController.Index; DashboardController.Index` | Debt/Index, DashBoard/Index | Invoice |
| 7.1 | Quản lý danh mục thu chi | CT | Chưa có |  |  |  |
| 7.2 | Lập phiếu thu | CT | Chưa có |  |  |  |
| 7.3 | Lập phiếu chi | CT | Chưa có |  |  |  |
| 7.4 | Theo dõi sổ quỹ | CT | Chưa có |  |  |  |
| 8.1.1 | Ghi nhận yêu cầu sửa chữa | CT | Đã có | `RepairController.Create` | Repair/Create | Repair |
| 8.1.2 | Giao việc cho thợ | CT | Đã có | `RepairController.Assign` | Repair/Details | Repair |
| 8.1.3 | Cập nhật tiến độ và kết quả | CT | Đã có | `RepairController.Result, Cancel` | Repair/Details, _ResultFields | Repair, RoomAsset |
| 8.2 | Tra cứu lịch sử bảo trì | CT | Đã có | `RepairController.Index; RoomController.Details` | Repair/Index, _Table; Room/Details | Repair |
| 8.3.1 | Soạn thông báo cho khách thuê | CT | Chưa có |  |  |  |
| 8.3.2 | Thiết lập nhắc việc | CT | Chưa có |  |  |  |
| 9.1 | Theo dõi tổng quan | CT | Một phần | `DashboardController.Index` | DashBoard/Index, _RoomBay | DashboardViewModel |
| 9.2.1 | Thống kê tỷ lệ lấp đầy | CT | Chưa có |  |  |  |
| 9.2.2 | Thống kê khách thuê và hợp đồng | CT | Chưa có |  |  |  |
| 9.2.3 | Thống kê tiêu thụ điện, nước | CT | Chưa có |  |  |  |
| 9.3.1 | Thống kê doanh thu | CT | Chưa có |  |  |  |
| 9.3.2 | Thống kê chi phí | CT | Chưa có |  |  |  |
| 9.3.3 | Thống kê lợi nhuận | CT | Chưa có |  |  |  |
| 9.3.4 | Thống kê công nợ | CT | Chưa có |  |  |  |

## 4.5. Hiện trạng khác với tài liệu 05

Tài liệu 05 ghi hiện trạng của mã nguồn cũ (SQL Server, trước Đợt 0). Các chức năng dưới đây đã đổi trạng thái sau Đợt 0 đến Đợt 3 và CR-08:

| Mã | Chức năng | Tài liệu 05 | Hiện tại | Đợt | Ghi chú |
|---|---|---|---|---|---|
| 1.2 | Cập nhật hồ sơ và mật khẩu | Chưa có | Đã có | 1 |  |
| 2.1.1 | Cập nhật thông tin cơ sở | Một phần | Đã có | 1 |  |
| 2.2.3 | Theo dõi trạng thái phòng | Một phần | Đã có | 1 |  |
| 2.3.1 | Khai báo tài sản, thiết bị | Chưa có | Đã có | 2b |  |
| 2.3.2 | Kiểm kê tình trạng tài sản | Chưa có | Đã có | 2b |  |
| 3.1.1 | Quản lý thông tin khách thuê | Một phần | Đã có | 2 |  |
| 3.1.2 | Lưu trữ giấy tờ tùy thân | Một phần | Chưa có | 7 | Tài liệu 05 tính một phần vì đã có ô số CCCD. Chức năng này là lưu ảnh giấy tờ, ngày cấp, nơi cấp nên tài liệu này xếp chưa có |
| 3.2.1 | Đăng ký người ở cùng | Chưa có | Đã có | 2 |  |
| 3.2.2 | Kết thúc ở cùng | Chưa có | Đã có | 2 |  |
| 4.1.3 | Xuất hợp đồng PDF | Chưa có | Đã có | 2 |  |
| 4.2.1 | Ghi nhận thu cọc và tạm ứng | Một phần | Đã có | 2 |  |
| 4.2.2 | Theo dõi số dư cọc và tạm ứng | Một phần | Đã có | 2 |  |
| 4.3.1 | Theo dõi hợp đồng sắp hết hạn | Một phần | Đã có | 2 |  |
| 4.3.4 | Cập nhật điều khoản hợp đồng | Chưa có | Đã có | 2 |  |
| 4.4.1 | Lập biên bản bàn giao phòng | Chưa có | Đã có | 2b |  |
| 4.5 | Tra cứu lịch sử thuê | Một phần | Đã có | 2 |  |
| 5.1.1 | Quản lý danh mục dịch vụ | Chưa có | Đã có | 3 |  |
| 5.1.2 | Thiết lập đơn giá | Một phần | Đã có | 3 |  |
| 5.1.3 | Đăng ký dịch vụ cho phòng | Chưa có (đề xuất thêm) | Đã có | 3 |  |
| 5.2.2 | Điều chỉnh chỉ số ghi sai | Chưa có | Đã có | 3 |  |
| 5.2.5 | Tra cứu lịch sử chỉ số | Một phần | Đã có | 3 |  |
| 6.1.1 | Lập hóa đơn định kỳ | Đã có | Một phần | 4 | Không phải lùi lại: quy tắc tính tháng đầu theo số ngày ở (BR38) được chốt sau khi tài liệu 05 đánh giá, mã chưa làm |
| 6.2.3 | Xác nhận chuyển khoản | Một phần | Đã có | 4 |  |
| 6.2.4 | Hủy khoản thu ghi nhầm | Chưa có (đề xuất thêm) | Đã có | 4 |  |
| 6.2.5 | Tra cứu lịch sử thanh toán | Một phần | Đã có | 4 |  |
| 6.3.1 | Theo dõi công nợ | Một phần | Đã có | 4 |  |
| 6.3.2 | Theo dõi hóa đơn quá hạn | Một phần | Đã có | 4 |  |
| 8.1.1 | Ghi nhận yêu cầu sửa chữa | Chưa có | Đã có | 2b |  |
| 8.1.2 | Giao việc cho thợ | Chưa có | Đã có | 2b |  |
| 8.1.3 | Cập nhật tiến độ và kết quả | Chưa có | Đã có | 2b |  |
| 8.2 | Tra cứu lịch sử bảo trì | Chưa có | Đã có | 2b |  |

## 4.6. Điểm cần lưu ý và đề xuất

Các điểm dưới đây là đề xuất của tài liệu này, **chưa** thay đổi BFD. Muốn áp dụng thì ghi thay đổi vào tài liệu 00 trước.

| Mã | Điểm cần lưu ý | Đề xuất |
|---|---|---|
| 5.1.3 | Tên chức năng là "Đăng ký dịch vụ cho phòng", nhưng khi làm Đợt 3 đã chốt đăng ký theo **hợp đồng** (tài liệu 08 mục 7), vì khách đổi thì dịch vụ đổi theo | Đổi tên thành "Đăng ký dịch vụ cho hợp đồng" ở lần cập nhật BFD tới; mã giữ nguyên |
| 2.3.2 | Kiểm kê tình trạng tài sản không có màn hình riêng, mà làm qua biên bản nhận, trả phòng (4.4.1) và khi sửa chữa xong | Giữ cách làm này; ghi chú trên BFD rằng 2.3.2 thực hiện trong 4.4.1 |
| 5.2.3 | Màn hình ghi chỉ số đã nhắc khi số dùng gấp đôi tháng trước, chưa đúng quy tắc BR34 (trung bình 3 kỳ, bằng 0 khi có người ở) | Hoàn thiện ở Đợt 8, hoặc chỉnh BR34 theo cách đang làm nếu chủ nhà trọ thấy đủ |
| 6.2.3 | Mỗi lần ghi chuyển khoản gắn một hóa đơn; một lần chuyển trả nhiều kỳ phải ghi nhiều lần với cùng mã giao dịch thì bị chặn vì trùng mã | Làm phân bổ theo BR48, BR50 ở Đợt 4 như đã định |
| 1.2 | Chức năng gồm cả lấy lại mật khẩu bằng mã khôi phục, chưa ghi rõ trong mô tả BFD | Bổ sung mô tả |
