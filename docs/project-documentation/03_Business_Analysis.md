# 03. Phân tích nghiệp vụ

| Mục | Nội dung |
|---|---|
| Mục đích | Hệ thống hóa các bên liên quan, actor, quy trình nghiệp vụ đang được hỗ trợ, quy tắc nghiệp vụ, yêu cầu chức năng và phi chức năng, kèm trạng thái triển khai |
| Đối tượng đọc | BA, chủ dự án, lập trình viên cần hiểu nghiệp vụ trước khi sửa mã |
| Phạm vi | Nghiệp vụ của hệ thống ở commit `7f225d6` cộng thay đổi CR-09 (nước tính theo người). Quy trình chưa có trong mã chỉ được liệt kê ở mục 3.3.12 |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | [Tài liệu 03, 04, 06, 09 của BA](../business-analysis/) cho nghiệp vụ đã chốt; mã nguồn cho hiện trạng |

Tài liệu liên quan: [04. Danh mục chức năng](04_Functional_Decomposition.md), [05. Use Case](05_Use_Case_Specification.md), [15. Ma trận truy vết](15_Requirements_Traceability_Matrix.md).

Thuật ngữ: **BA** (Business Analyst) là người phân tích nghiệp vụ. **Actor** là đối tượng tương tác trực tiếp với hệ thống. **Stakeholder** là bên có quyền lợi hoặc chịu ảnh hưởng, kể cả không dùng hệ thống. **BR** (Business Rule) là quy tắc nghiệp vụ, **FR** (Functional Requirement) là yêu cầu chức năng, **NFR** (Non-functional Requirement) là yêu cầu phi chức năng như bảo mật, hiệu năng.

## Mục lục

- [3.1. Stakeholder](#31-stakeholder)
- [3.2. Actor](#32-actor)
- [3.3. Business Process (quy trình nghiệp vụ)](#33-business-process-quy-trình-nghiệp-vụ)
- [3.4. Business Rules (quy tắc nghiệp vụ)](#34-business-rules-quy-tắc-nghiệp-vụ)
- [3.5. Functional Requirements (yêu cầu chức năng)](#35-functional-requirements-yêu-cầu-chức-năng)
- [3.6. Non-functional Requirements (yêu cầu phi chức năng)](#36-non-functional-requirements-yêu-cầu-phi-chức-năng)

## 3.1. Stakeholder

| Bên liên quan | Quan tâm | Ảnh hưởng tới hệ thống | Dùng hệ thống |
|---|---|---|---|
| Chủ nhà trọ (chủ dự án) | Thu đúng, đủ tiền; biết ai nợ; ít thao tác | Quyết định phạm vi, chốt các câu hỏi Q1–Q15 | Có, là người dùng duy nhất |
| Khách thuê (người đứng tên) | Hóa đơn rõ ràng, đúng; được hoàn cọc đúng | Cung cấp CCCD, điện thoại; nhận hợp đồng, phiếu tính tiền, mã QR | Không |
| Người ở cùng | Được ghi nhận đúng thời gian ở (ảnh hưởng phí theo người) | Cung cấp thông tin cá nhân nếu có | Không |
| Thợ sửa chữa | Lịch hẹn, chi phí | Được ghi tên, điện thoại, chi phí | Không |
| Ngân hàng của chủ trọ | | Nơi tiền chuyển khoản về; hệ thống không kết nối | Không |
| Nhà cung cấp hạ tầng (Render, Neon) | | Giới hạn gói miễn phí: máy chủ ngủ khi không dùng, dung lượng, thời hạn khôi phục dữ liệu | Không |
| Lập trình viên bảo trì | Mã dễ đọc, có tài liệu, có cách kiểm thử | Sửa, mở rộng hệ thống | Gián tiếp |
| Cơ quan quản lý (thuế, công an) | Hóa đơn điện tử, khai báo tạm trú | Ngoài phạm vi: phiếu in là phiếu nội bộ; khai báo tạm trú chỉ theo dõi (GĐ2) | Không |

## 3.2. Actor

| Actor | Loại | Trách nhiệm | Bằng chứng |
|---|---|---|---|
| Chủ nhà trọ (CT) | Actor chính, duy nhất đăng nhập | Nhập và quản lý mọi dữ liệu; tự kiểm tra tiền chuyển khoản trên ứng dụng ngân hàng rồi xác nhận trong hệ thống; in, gửi chứng từ cho khách | Bảng `Users`; `AuthorizeFilter` toàn cục trong `Program.cs` |
| Hệ thống (tự động) | Actor phụ, không phải người | Tự tạo tài khoản, cơ sở và dịch vụ mặc định khi khởi động; tự chạy migration; tự tính số cũ của chỉ số, tiền hóa đơn, công nợ, số tiền hoàn | `DatabaseSeeder.Run`; các Service |
| Khách thuê, người ở cùng, thợ | Không phải actor (không tương tác trực tiếp) | Là dữ liệu được quản lý | Bảng `Tenants`, `ContractOccupants`, cột thợ trong `Repairs` |

Hệ thống không có phân quyền nhiều mức. Ràng buộc "được làm gì" thể hiện qua trạng thái dữ liệu (ví dụ không thu tiền trên hóa đơn đã hủy), không qua vai trò.

## 3.3. Business Process (quy trình nghiệp vụ)

Các quy trình dưới đây **đang được hệ thống hỗ trợ** và có bằng chứng trong mã. Bước thao tác trên màn hình xem [05. Use Case](05_Use_Case_Specification.md) và [09. Hướng dẫn sử dụng](09_User_Manual.md). Sơ đồ quy trình đầy đủ theo thiết kế (kể cả phần chưa làm) ở [tài liệu 04 của BA](../business-analysis/04_Business_Processes.md).

### 3.3.1. Quản lý cơ sở

| Mục | Nội dung |
|---|---|
| Mục tiêu | Có thông tin chủ trọ và tài khoản nhận tiền để in chứng từ và tạo mã QR |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Đã đăng nhập. Cơ sở "Nhà trọ của tôi" được tạo sẵn khi ứng dụng chạy lần đầu |
| Đầu vào | Tên cơ sở, địa chỉ, tên và điện thoại chủ trọ, ngân hàng, số tài khoản, tên chủ tài khoản |
| Các bước | 1. Mở Cấu hình. 2. Sửa thông tin. 3. Lưu cấu hình |
| Quy tắc | Tài khoản nhận tiền phải đủ ba ô hoặc bỏ trống cả ba (`PropertyService.UpdateAsync`); số tài khoản chỉ gồm chữ và số |
| Ngoại lệ | Thiếu một trong ba ô tài khoản: báo lỗi, không lưu |
| Đầu ra | Thông tin in trên hợp đồng, biên bản, phiếu tính tiền; mã QR trên hóa đơn còn nợ |
| Kết thúc | Lưu thành công |
| Chức năng, dữ liệu | 2.1.1, 2.1.2; bảng `Properties` |

Chỉ có một cơ sở. Thêm cơ sở thứ hai (2.1.3) thuộc GĐ2.

### 3.3.2. Quản lý phòng trọ

| Mục | Nội dung |
|---|---|
| Mục tiêu | Có danh sách phòng với diện tích, giá niêm yết, trạng thái đúng thực tế |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Đã đăng nhập |
| Đầu vào | Mã phòng, diện tích, giá thuê niêm yết; trạng thái Trống hoặc Đang sửa chữa |
| Các bước | Thêm phòng; sửa phòng; ngừng sử dụng hoặc dùng lại; xóa phòng nhập nhầm |
| Quy tắc | BR04 mã không trùng; BR07 không đổi tay sang hoặc ra khỏi Đang thuê; BR09 phòng đã từng thuê không xóa, chỉ ngừng sử dụng |
| Ngoại lệ | Phòng đang có khách thì không ngừng sử dụng, không xóa |
| Đầu ra | Phòng hiện ở danh sách, sơ đồ phòng trên Tổng quan, danh sách chọn khi lập hợp đồng |
| Kết thúc | Lưu thành công |
| Chức năng, dữ liệu | 2.2.2, 2.2.3; bảng `Rooms` |

Kèm theo là **khai báo đồ đạc trong phòng** (2.3.1): tên món, số lượng, tình trạng, tiền đền mỗi cái; dùng cho biên bản bàn giao và sửa chữa.

### 3.3.3. Tiếp nhận khách thuê mới

| Mục | Nội dung |
|---|---|
| Mục tiêu | Khách vào ở có hợp đồng, tiền cọc và tạm ứng được ghi, tình trạng phòng được ghi nhận |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Có phòng trống |
| Đầu vào | Hồ sơ người đứng tên (họ tên, điện thoại, CCCD); ngày bắt đầu, ngày hết hạn; giá thuê; mức cọc, tạm ứng; tiền khách thực nộp; người ở cùng; tình trạng đồ đạc lúc nhận |
| Các bước | 1. Thêm khách (hoặc chọn hồ sơ có sẵn). 2. Lập hợp đồng: mức cọc 1 tháng, tạm ứng 2 tháng được điền sẵn. 3. In hợp đồng PDF để ký. 4. Ghi tiền cọc, tạm ứng khi khách nộp (tiền mặt hoặc chuyển khoản có mã). 5. Thêm người ở cùng. 6. Lập biên bản nhận phòng |
| Quy tắc | BR08, BR10, BR11, BR16, BR17, BR18; BR05 phòng sang Đang thuê ngay; dịch vụ đánh dấu "tự thêm" tự đăng ký cho hợp đồng |
| Ngoại lệ | Phòng không còn trống; người đứng tên thiếu CCCD hoặc điện thoại; ngày hết hạn không sau ngày bắt đầu; ghi tiền vượt mức thỏa thuận; mã giao dịch đã dùng |
| Đầu ra | Hợp đồng hiệu lực; sổ cọc, tạm ứng có dòng thu; biên bản nhận phòng |
| Kết thúc | Hợp đồng lập xong. Các bước 4–6 có thể làm sau |
| Chức năng, dữ liệu | 3.1.1, 3.2.1, 4.1.2, 4.1.3, 4.2.1, 4.4.1, 5.1.3; bảng `Tenants`, `Contracts`, `HeldMoneyEntries`, `ContractOccupants`, `Handovers`, `ServiceRegistrations` |

### 3.3.4. Quản lý hợp đồng trong thời gian thuê

| Mục | Nội dung |
|---|---|
| Mục tiêu | Theo dõi thời hạn, cập nhật thỏa thuận, giữ lịch sử |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Hợp đồng hiệu lực |
| Các bước | Gia hạn (ngày mới, giá mới nếu có, ngày hiệu lực của giá); đổi giá, mức cọc kèm nội dung thỏa thuận; thêm người ở cùng, ghi ngày đi; thêm, thôi dùng dịch vụ |
| Quy tắc | BR20 nhắc từ 30 ngày; BR21 quá hạn vẫn hiệu lực; BR22 gia hạn giữ cọc; BR23 giá mới từ tháng hiệu lực; BR13 người ở cùng không xóa |
| Ngoại lệ | Ngày mới không sau ngày cũ; không có gì thay đổi; ngày đến trước ngày bắt đầu hợp đồng; ngày đi trước ngày đến |
| Đầu ra | Lịch sử "Gia hạn và thay đổi" trên trang hợp đồng; hóa đơn các tháng sau tính theo giá, số người, dịch vụ mới |
| Chức năng, dữ liệu | 4.3.1–4.3.4, 3.2.1, 3.2.2, 5.1.3; bảng `ContractChanges`, `ContractOccupants`, `ServiceRegistrations` |

### 3.3.5. Quản lý dịch vụ và đơn giá

| Mục | Nội dung |
|---|---|
| Mục tiêu | Khai báo các khoản thu ngoài tiền phòng và giá của từng khoản theo thời gian |
| Actor | Chủ nhà trọ |
| Đầu vào | Tên, cách tính (theo phòng, theo người, theo số lượng), đơn vị, đơn giá, ngày áp dụng, có tự thêm vào hợp đồng mới hay không. Riêng nước: cách tính theo đồng hồ hoặc theo người, ghi kèm từng mức giá (CR-09) |
| Các bước | Thêm dịch vụ; đổi giá bằng một mức giá mới kèm ngày áp dụng; ngừng hoặc dùng lại dịch vụ; xóa dịch vụ nhập nhầm |
| Quy tắc | BR29 giá khởi tạo (nước 100.000đ mỗi người, CR-09); BR30 ba cách tính; BR31 giá theo ngày chốt chỉ số; điện, nước không ngừng, không xóa; dịch vụ đã có hợp đồng dùng không đổi cách tính, không xóa; nước đổi cách tính bằng một mức giá mới kèm ngày áp dụng |
| Ngoại lệ | Trùng tên; thiếu đơn giá; trùng ngày áp dụng; xóa mức giá đã áp dụng |
| Đầu ra | Bảng giá theo ngày; hóa đơn lập sau dùng đúng giá |
| Chức năng, dữ liệu | 5.1.1, 5.1.2, 5.1.3; bảng `ServiceTypes`, `ServicePrices`, `ServiceRegistrations` |

### 3.3.6. Ghi chỉ số điện nước

| Mục | Nội dung |
|---|---|
| Mục tiêu | Có chỉ số mỗi kỳ của mọi phòng đang thuê để lập hóa đơn |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Có hợp đồng hiệu lực |
| Đầu vào | Kỳ (tháng); số điện mới từng phòng; số nước mới chỉ khi nước tính theo đồng hồ (CR-09); số cũ chỉ ở lần ghi đầu tiên của phòng |
| Các bước | 1. Mở Điện nước, chọn tháng. 2. Nhập số mới (có thể nhập một phần số phòng). 3. Lưu chỉ số. 4. Nếu ghi sai: bấm Sửa, nhập số đúng và lý do |
| Quy tắc | BR32 số cũ nối theo phòng; BR33 số mới không nhỏ hơn số cũ; BR35 sửa chỉ số; ngày ghi là ngày chốt (BR14, BR31) |
| Ngoại lệ | Số mới nhỏ hơn số cũ; sửa lần ghi không phải gần nhất; kỳ đã có hóa đơn (phải hủy hóa đơn trước) |
| Đầu ra | Lần ghi chỉ số; lịch sử ở trang phòng |
| Chức năng, dữ liệu | 5.2.1, 5.2.2, 5.2.5; bảng `MeterReadings`, `MeterReadingAdjustments` |

### 3.3.7. Lập hóa đơn định kỳ

| Mục | Nội dung |
|---|---|
| Mục tiêu | Mỗi hợp đồng một hóa đơn mỗi kỳ, đúng số tiền |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Hợp đồng hiệu lực đã có chỉ số của kỳ, chưa có hóa đơn kỳ đó |
| Đầu vào | Kỳ; phí khác, giảm trừ nhập tay kèm ghi chú (nếu có) |
| Các bước | 1. Mở Hóa đơn, chọn Lập hóa đơn. 2. Xem trước từng phòng: tiền phòng, điện, nước, từng dịch vụ, sửa chữa khách chịu, nợ kỳ trước. 3. Nhập phí khác, giảm trừ nếu có. 4. Bấm lập |
| Quy tắc | BR36, BR37, BR40, BR41, BR19 (trừ tạm ứng khi không gia hạn), BR23, BR30, BR31, BR14, BR58 (sửa chữa khách chịu). Máy chủ tính lại mọi số, chỉ nhận phí khác và giảm trừ từ màn hình |
| Ngoại lệ | Phòng thiếu chỉ số: không lập; phòng đã có hóa đơn kỳ đó: bỏ qua |
| Đầu ra | Hóa đơn trạng thái chưa thu, mã `HD{yyyyMM}-{phòng}-{số}`, hạn 10 ngày; PDF; mã QR |
| Chức năng, dữ liệu | 6.1.1, 6.1.5, 6.1.6, 6.2.2; bảng `Invoices`, `InvoiceDetails`, `HeldMoneyEntries` |

Chưa có: tính tháng đầu theo số ngày ở (BR38, BR39), Đợt 4.

### 3.3.8. Thanh toán

| Mục | Nội dung |
|---|---|
| Mục tiêu | Ghi nhận tiền khách trả, đúng hình thức, không trùng |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Hóa đơn chưa hủy, còn nợ |
| Đầu vào | Hình thức (tiền mặt, chuyển khoản), số tiền, ngày nhận, mã giao dịch nếu chuyển khoản, ghi chú |
| Các bước | 1. Gửi khách phiếu PDF hoặc ảnh QR. 2. Khách trả. 3. Với chuyển khoản: chủ trọ tự kiểm tra trên ứng dụng ngân hàng, chép mã giao dịch. 4. Ghi nhận đã thu trên trang hóa đơn. 5. Ghi nhầm thì hủy khoản thu kèm lý do |
| Quy tắc | BR47, BR49, BR50, BR51, BR52 |
| Ngoại lệ | Số tiền vượt số còn thiếu; ngày ở tương lai; thiếu mã giao dịch; mã đã dùng ở khoản thu hoặc tiền cọc khác |
| Đầu ra | Khoản thu; trạng thái hóa đơn thu một phần hoặc đã thu đủ; lịch sử thu theo tháng |
| Chức năng, dữ liệu | 6.2.1, 6.2.3, 6.2.4, 6.2.5; bảng `Payments`, `Invoices` |

Chưa có: một lần trả cho nhiều hóa đơn (BR48), Đợt 4.

### 3.3.9. Quản lý công nợ

| Mục | Nội dung |
|---|---|
| Mục tiêu | Biết ai còn nợ, bao nhiêu, trễ bao lâu |
| Actor | Chủ nhà trọ |
| Các bước | Mở Công nợ hoặc xem Tổng quan; bấm Thu tiền để đến hóa đơn |
| Quy tắc | BR53 công nợ = phát sinh trừ đã thu của hóa đơn chưa hủy; quá hạn theo `DueDate` |
| Đầu ra | Danh sách theo phòng, các tháng còn nợ, trễ nhất bao nhiêu ngày, tổng nợ |
| Chức năng, dữ liệu | 6.3.1, 6.3.2, 9.1; bảng `Invoices` (tính, không lưu riêng) |

### 3.3.10. Trả phòng và thanh lý hợp đồng (một phần)

| Mục | Nội dung |
|---|---|
| Mục tiêu | Kết thúc hợp đồng, quyết toán cọc và tạm ứng, trả phòng về trống |
| Actor | Chủ nhà trọ |
| Điều kiện bắt đầu | Hợp đồng hiệu lực. Thường đã xác nhận không gia hạn để tạm ứng được trừ dần vào tiền phòng |
| Các bước | 1. Khách không gia hạn. 2. Lập biên bản trả phòng: so từng món với lúc nhận, ghi hỏng mất do khách, tiền đền. 3. Xem mục "Nếu trả phòng hôm nay" trên trang hợp đồng. 4. Bấm Trả phòng và xác nhận |
| Quy tắc | BR26 tiền hoàn = cọc + tạm ứng còn dư − nợ − tiền đền; BR06 phòng về trống |
| Đầu ra | Hợp đồng kết thúc; dòng tất toán trong sổ cọc; số tiền hoàn hoặc khách trả thêm được lưu |
| Chức năng, dữ liệu | 4.3.3, 4.4.1, 4.2.3, 4.4.2; bảng `Contracts`, `HeldMoneyEntries`, `Handovers`, `Rooms` |

**Còn thiếu** (Đợt 5): chốt chỉ số và hóa đơn tất toán (BR25), mất cọc khi trả trước hạn không báo (BR24), ghi các hóa đơn đã cấn trừ là đã thanh toán (BR27). Vì vậy sau khi trả phòng, các hóa đơn nợ vẫn hiện trong Công nợ kèm ghi chú "(đã trả phòng)" (lỗi L3).

### 3.3.11. Xử lý sửa chữa

| Mục | Nội dung |
|---|---|
| Mục tiêu | Biết phòng nào sửa gì, ai làm, tốn bao nhiêu, ai chịu |
| Actor | Chủ nhà trọ |
| Đầu vào | Phòng, món đồ (nếu có), việc cần làm, ai báo, ngày báo; thợ, ngày hẹn, chi phí dự kiến; kết quả, chi phí thực tế, bên chịu |
| Các bước | 1. Ghi sửa chữa (hoặc lắp thêm đồ). 2. Lưu lịch hẹn thợ (tùy chọn). 3. Ghi kết quả: Đã làm xong. 4. Hủy việc nếu không làm nữa |
| Quy tắc | BR58: khách chịu thì cộng vào hóa đơn kế tiếp một lần; chi phí đã vào hóa đơn thì không sửa kết quả; sửa xong thì món đồ về tình trạng tốt; lắp thêm thì món mới vào danh sách đồ |
| Ngoại lệ | Ngày báo, ngày xong ở tương lai; lắp thêm thiếu tên đồ; phòng trống mà chọn khách chịu |
| Đầu ra | Sổ sửa chữa theo phòng và theo món đồ; dòng "Sửa chữa" trên hóa đơn |
| Chức năng, dữ liệu | 8.1.1–8.1.3, 8.2; bảng `Repairs`, `RoomAssets`, `InvoiceDetails` |

### 3.3.12. Quy trình chưa được hỗ trợ

| Quy trình | Tình trạng | Ghi chú |
|---|---|---|
| Chuyển phòng | Chưa có (4.3.5, GĐ2) | Cách tạm: trả phòng cũ, lập hợp đồng mới |
| Quản lý thu chi, sổ quỹ | Chưa có (phân hệ 7, GĐ2) | Chi phí sửa chữa chủ trọ chịu chỉ nằm ở phiếu sửa chữa |
| Báo cáo và thống kê | Chưa có (9.2, 9.3, GĐ2) | Chỉ có Tổng quan (9.1) và lịch sử thu theo tháng (6.2.5) |
| Quản lý nhiều cơ sở | Chưa có (2.1.3, GĐ2) | Dữ liệu đã có khái niệm cơ sở |
| Giữ chỗ, khai báo tạm trú, thông báo, nhắc việc | Chưa có (GĐ2) | |

## 3.4. Business Rules (quy tắc nghiệp vụ)

Giữ nguyên mã BR01–BR60 của [tài liệu 06 của BA](../business-analysis/06_Business_Rules.md), không đánh lại. Cột "Căn cứ" cho biết quy tắc có căn cứ từ mã nguồn cũ hoặc quyết định của chủ dự án, hay là đề xuất được chấp nhận. Cột "Trạng thái" đánh giá lại theo mã nguồn hiện tại; cột "So với mã nguồn" của tài liệu 06 là đánh giá trên mã cũ, đã lỗi thời.

Tổng hợp: 37 quy tắc đã triển khai, 11 một phần, 12 chưa triển khai.


### Phạm vi và tài khoản

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR01 | Chỉ chủ nhà trọ dùng hệ thống. Không cấp tài khoản cho nhân viên hay người thuê. | 1.1 | Có căn cứ | Chỉ bảng `Users`, không có vai trò; `AuthorizeFilter` toàn cục trong `Program.cs` | Đã triển khai |
| BR02 | Phải đổi mật khẩu mặc định ở lần đăng nhập đầu và phải có cách lấy lại mật khẩu khi quên. | 1.2 | Đề xuất | `User.MustChangePassword`, `RequirePasswordChangeFilter` (Helpers/SignInCookie.cs); mã khôi phục `AuthService.ResetPasswordAsync` | Đã triển khai |

### Cơ sở và phòng

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR03 | Mọi phòng, đơn giá và tài khoản nhận tiền đều thuộc một cơ sở. | 2.1.1, 2.1.2, 2.2.2, 5.1.2 | Đề xuất | `Rooms.PropertyId`, `ServiceTypes.PropertyId`; tài khoản nhận tiền ở `Properties`. Hiện chỉ một cơ sở | Đã triển khai |
| BR04 | Mã phòng không trùng trong cùng một cơ sở. | 2.2.2 | Có căn cứ | Index duy nhất `IX_Rooms_PropertyId_RoomCode`; `RoomService.CreateAsync`, `UpdateAsync` | Đã triển khai |
| BR05 | Phòng chuyển sang đang thuê ngay khi lập hợp đồng thành công, kể cả khi ngày bắt đầu ở tương lai, để không cho thuê trùng. | 2.2.3, 4.1.2 | Có căn cứ | `ContractService.CreateAsync` đổi phòng sang `DangThue` trong cùng giao dịch | Đã triển khai |
| BR06 | Phòng về trạng thái trống khi thanh lý hợp đồng xong. | 2.2.3, 4.4.2 | Có căn cứ | `ContractService.TerminateAsync` đổi phòng về `Trong` | Đã triển khai |
| BR07 | Chỉ được đổi tay giữa trống và đang sửa chữa. Không đổi tay sang hoặc ra khỏi đang thuê. | 2.2.3 | Đề xuất | `RoomService.UpdateAsync` bỏ qua trạng thái Đang thuê gửi lên (sửa L8) | Đã triển khai |
| BR08 | Chỉ lập hợp đồng cho phòng đang trống; phòng đang sửa chữa không lập được. | 4.1.2 | Có căn cứ | `ContractService.CreateAsync`: "Phòng … không còn trống" | Đã triển khai |
| BR09 | Phòng đã từng có hợp đồng thì không xóa, chỉ ngừng sử dụng. | 2.2.2 | Đề xuất | `RoomService.DeleteAsync`, `RetireAsync`; `RoomStatus.NgungSuDung` | Đã triển khai |

### Khách thuê và người ở cùng

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR10 | Một phòng có nhiều người ở được: một người đại diện đứng tên hợp đồng, còn lại là người ở cùng. | 3.2.1, 4.1.2 | Có căn cứ | `Contracts.TenantId` (đại diện), bảng `ContractOccupants` | Đã triển khai |
| BR11 | Một phòng chỉ có một hợp đồng hiệu lực tại một thời điểm. | 4.1.2 | Có căn cứ | Index duy nhất có điều kiện `IX_Contracts_RoomId_Active` | Đã triển khai |
| BR12 | Một người được đứng tên nhiều hợp đồng, ở nhiều phòng hoặc nhiều thời kỳ. | 4.1.2, 4.5 | Có căn cứ | Không có ràng buộc giới hạn số hợp đồng của một khách | Đã triển khai |
| BR13 | Người ở cùng có ngày đến và ngày đi. Rời đi thì ghi ngày đi, không xóa. | 3.2.1, 3.2.2 | Đề xuất | `ContractOccupant.MoveOutDate`, `IsPresentOn`; `OccupantService.UpdateDatesAsync` | Đã triển khai |
| BR14 | Phí theo đầu người tính theo số người đang ở vào ngày chốt chỉ số của kỳ, gồm cả người đại diện. Áp dụng cả cho tiền nước khi nước tính theo người (CR-09). | 5.1.3, 6.1.1 | Đề xuất | `Contract.OccupantCountOn` gồm người đứng tên; `InvoiceService.CalculateInvoiceAmounts` lấy theo ngày chốt, dùng cho cả dịch vụ theo người và tiền nước theo người (CR-09) | Đã triển khai |
| BR15 | Khách thuê phải có họ tên và số điện thoại; số điện thoại bắt đầu bằng 0, dài 10 đến 11 số. | 3.1.1 | Có căn cứ | `TenantViewModel.PhonePattern` `^0\d{9,10}$`; người đứng tên bắt buộc điện thoại (`TenantService.SaveAsync`) | Đã triển khai |
| BR16 | Người đứng tên hợp đồng phải có số CCCD. Trùng số CCCD với hồ sơ đã có thì cảnh báo. | 3.1.1, 4.1.2 | Đề xuất | `ContractService.CreateAsync` chặn người đứng tên thiếu CCCD; `TenantService.SaveAsync` trả về hồ sơ trùng CCCD | Đã triển khai |

### Hợp đồng, cọc và tạm ứng

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR17 | Ngày kết thúc phải sau ngày bắt đầu. Để trống ngày kết thúc là hợp đồng không thời hạn. | 4.1.2 | Đề xuất | `ContractService.CreateAsync`: "Ngày hết hạn phải sau ngày bắt đầu"; `EndDate` cho phép trống | Đã triển khai |
| BR18 | Khi ký, mặc định thu 1 tháng cọc và 2 tháng tạm ứng; sửa được trên từng hợp đồng. | 4.1.2, 4.2.1 | Có căn cứ | `ContractController.Create` điền sẵn 1 tháng cọc, 2 tháng tạm ứng; sửa được trên form | Đã triển khai |
| BR19 | Tạm ứng chỉ trừ vào tiền phòng sau khi xác nhận khách không gia hạn; mỗi kỳ trừ tối đa bằng tiền phòng của kỳ đó. | 4.3.3, 6.1.1 | Có căn cứ | `InvoiceService.CalculateInvoiceAmounts`: chỉ trừ khi `NotRenewing`, tối đa bằng tiền phòng kỳ | Đã triển khai |
| BR20 | Nhắc hợp đồng còn từ 30 ngày trở xuống và mọi hợp đồng đã quá hạn. | 4.3.1 | Có căn cứ | `DisplayText.ExpiryWarningDays = 30`; `DashboardService`; tab "Sắp hết, quá hạn" ở trang Hợp đồng | Đã triển khai |
| BR21 | Hợp đồng hết hạn mà chưa gia hạn hoặc thanh lý thì vẫn hiệu lực theo giá cũ, được đánh dấu quá hạn và vẫn lập hóa đơn. | 4.3.1, 6.1.1 | Có căn cứ | Hợp đồng quá hạn vẫn `Active`, vẫn có trong xem trước hóa đơn; hiện nhãn quá hạn (sửa L6) | Đã triển khai |
| BR22 | Gia hạn: ngày kết thúc mới phải sau ngày cũ; cọc và tạm ứng giữ nguyên; lưu lại từng lần gia hạn. | 4.3.2 | Có căn cứ | `ContractService.RenewAsync` ghi `ContractChanges`; cọc, tạm ứng giữ nguyên | Đã triển khai |
| BR23 | Giá thuê mới áp dụng từ kỳ hóa đơn đầu tiên bắt đầu sau ngày hiệu lực. Không tách hai giá trong một kỳ. | 4.3.2, 4.3.4, 6.1.1 | Đề xuất | `Contract.RentPriceFor`; `ContractService.SetNewRent` (sửa L12) | Đã triển khai |
| BR24 | Khách trả phòng trước hạn: báo trước ít nhất 30 ngày thì hoàn đủ cọc; không báo thì mất cọc. Cả hai trường hợp đều hoàn tạm ứng còn dư. | 4.2.3, 4.4.2 | Có căn cứ | Điều khoản có in trong hợp đồng PDF (`ContractPdfGenerator`) nhưng `TerminateAsync` luôn hoàn đủ cọc. Đợt 5 | Chưa triển khai |
| BR25 | Chỉ thanh lý được khi đã chốt chỉ số và đã lập hóa đơn tất toán. | 4.4.2, 6.1.2 | Đề xuất | `TerminateAsync` không kiểm tra chỉ số, không có hóa đơn tất toán (L3). Đợt 5 | Chưa triển khai |
| BR26 | Số tiền hoàn = cọc được hoàn + tạm ứng còn dư − công nợ − tiền đền bù. Kết quả âm thì phần thiếu được giữ lại thành công nợ để theo dõi tiếp. | 4.2.3, 4.4.2, 6.3.1 | Có căn cứ | `TerminateAsync` tính đúng công thức và lưu `RefundAmount`, trừ tiền đền từ biên bản trả phòng. Số âm chưa thành công nợ được theo dõi | Một phần |
| BR27 | Sau khi cấn trừ, các hóa đơn đã được trừ vào cọc hoặc tạm ứng phải được ghi là đã thanh toán. | 4.2.3, 6.3.1 | Đề xuất | Hóa đơn nợ đã cấn trừ vẫn ở trạng thái chưa thu (L3). Đợt 5 | Chưa triển khai |
| BR28 | Chuyển phòng giữa kỳ: phòng cũ chốt chỉ số và tất toán theo ngày ở; cọc, tạm ứng, công nợ chuyển sang hợp đồng mới; chênh lệch cọc thu thêm hoặc hoàn lại. Không coi là trả phòng trước hạn. | 4.3.5 | Đề xuất | Chưa có chuyển phòng (4.3.5, GĐ2) | Chưa triển khai |

### Điện, nước và dịch vụ

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR29 | Giá khởi tạo: điện 3.800đ/số, nước 100.000đ mỗi người mỗi tháng (CR-09; trước đó 15.000đ/số), dịch vụ 150.000đ/phòng/tháng. Chủ nhà trọ sửa được. | 5.1.2 | Có căn cứ | `DatabaseSeeder.SeedServices`: nước 100.000đ mỗi người (CR-09); dữ liệu cũ chuyển bằng migration `WaterChargeByPerson` | Đã triển khai |
| BR30 | Dịch vụ có ba cách tính: theo đồng hồ, theo phòng, theo người hoặc số lượng. Điện luôn theo đồng hồ; nước theo đồng hồ hoặc theo người, đổi theo ngày áp dụng của đơn giá (CR-09). | 5.1.1, 5.1.3 | Có căn cứ | `ServiceChargeType`; `InvoiceService.CalculateInvoiceAmounts`; nước theo `ServicePrices.ChargeType` và `ServiceType.IsMeteredOn` (CR-09) | Đã triển khai |
| BR31 | Đơn giá có ngày áp dụng. Hóa đơn dùng đơn giá có hiệu lực vào ngày chốt chỉ số; đổi giá không làm đổi hóa đơn đã lập. | 5.1.2, 6.1.1 | Đề xuất | `ServiceType.PriceOn(ngày chốt)`; đơn giá chép vào `InvoiceDetails.UnitPrice` | Đã triển khai |
| BR32 | Chỉ số gắn với phòng. Số cũ của kỳ này là số mới của kỳ liền trước, kể cả khi đổi khách; chỉ khác khi thay đồng hồ. Khi nước tính theo người thì không ghi số nước, số nước của phòng giữ nguyên (CR-09). | 5.2.1 | Đề xuất | `MeterReadingRepository.GetLatestBeforeAsync(roomId, period, contractId)` (sửa L9). Trường hợp thay đồng hồ chưa có (5.2.4) | Đã triển khai |
| BR33 | Mỗi kỳ ghi một lần cho mỗi phòng. Số mới không nhỏ hơn số cũ, trừ khi thay đồng hồ. | 5.2.1, 5.2.4 | Có căn cứ | Số mới không nhỏ hơn số cũ: `MeterReadingService.SaveBatchAsync`, `AdjustAsync`. Một lần ghi mỗi kỳ được bảo đảm theo hợp đồng (`IX_MeterReadings_ContractId_Period`), chưa chặn theo phòng | Một phần |
| BR34 | Tiêu thụ gấp 2 lần trung bình 3 kỳ trước, hoặc bằng 0 khi phòng có người ở, thì cảnh báo nhưng vẫn cho lưu. | 5.2.3 | Đề xuất | Trang ghi chỉ số nhắc khi số dùng gấp đôi tháng trước (script trong `Views/MeterReading/Index.cshtml`); chưa theo trung bình 3 kỳ | Một phần |
| BR35 | Chỉ số sai: chưa lập hóa đơn thì sửa trực tiếp; đã lập thì phải hủy hóa đơn trước. Chỉ sửa kỳ gần nhất; lưu số trước khi sửa và lý do. | 5.2.2 | Đề xuất | `MeterReadingService.AdjustAsync`, `CheckAdjustAsync`; bảng `MeterReadingAdjustments` | Đã triển khai |

### Hóa đơn

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR36 | Phải có chỉ số của kỳ thì mới lập được hóa đơn. | 6.1.1 | Có căn cứ | `InvoiceService.PreparePreviewAsync`: dòng thiếu chỉ số không lập được | Đã triển khai |
| BR37 | Mỗi hợp đồng có một hóa đơn định kỳ mỗi kỳ, không tính hóa đơn đã hủy. Hóa đơn tất toán là loại riêng. | 6.1.1, 6.1.2 | Có căn cứ | Index `IX_Invoices_ContractId_Period` bỏ qua hóa đơn hủy. Chưa có loại hóa đơn tất toán | Một phần |
| BR38 | Tháng đầu và tháng cuối tính tiền phòng theo số ngày ở chia số ngày của tháng. | 6.1.1, 6.1.2 | Có căn cứ | Luôn tính đủ tháng. Đợt 4 | Chưa triển khai |
| BR39 | Trong tháng tính lẻ, phí dịch vụ theo phòng và theo người cũng nhân cùng tỷ lệ. Điện, nước tính theo chỉ số. | 6.1.1, 6.1.2 | Đề xuất | Đợt 4 | Chưa triển khai |
| BR40 | Hóa đơn chỉ chứa phát sinh của kỳ. Nợ kỳ trước in thành dòng riêng để khách biết, không cộng vào tổng hóa đơn. | 6.1.1, 6.1.6 | Có căn cứ | `InvoiceService.PreparePreviewAsync`: `PreviousDebtAmount` không cộng vào tổng (sửa L1) | Đã triển khai |
| BR41 | Hạn thanh toán mặc định là 10 ngày sau ngày lập, sửa được. Còn nợ sau hạn là quá hạn. | 6.1.1, 6.3.2 | Có căn cứ | `DueDate = DateTime.Now.AddDays(10)`; chưa sửa được hạn trên từng hóa đơn | Một phần |
| BR42 | Giảm trừ không được làm tổng hóa đơn âm. | 6.1.1 | Đề xuất | `ConfirmBatchAsync` không chặn giảm trừ lớn hơn tổng, không chặn số âm (vấn đề TD-04, tài liệu 13) | Chưa triển khai |
| BR43 | Hóa đơn đã có tiền thu thì không hủy được. Hủy phải có lý do; tạm ứng đã trừ được cộng lại. | 6.1.3 | Có căn cứ | `InvoiceService.CancelAsync` chặn hóa đơn đã thu, trả lại tạm ứng; chưa bắt ghi lý do hủy | Một phần |
| BR44 | Hóa đơn sai sau khi đã thu: hủy khoản thu, hủy hóa đơn, rồi lập lại. Từ GĐ2 có thể ghi khoản điều chỉnh. | 6.2.4, 6.1.3, 6.1.4 | Có căn cứ | Hủy khoản thu (`PaymentService.CancelAsync`), hủy hóa đơn, lập lại cùng kỳ. Phần điều chỉnh thuộc GĐ2 | Đã triển khai |
| BR45 | Hợp đồng và hóa đơn giữ nguyên tên khách, mã phòng, giá tại thời điểm lập. Sửa hồ sơ phòng hoặc khách không làm đổi chứng từ cũ. | 4.1.2, 6.1.1, 6.1.6 | Đề xuất | Biên bản chép tên đồ (`HandoverItem.AssetName`); hóa đơn chép đơn giá. Hóa đơn và hợp đồng chưa chép tên khách, mã phòng (DB-02) | Một phần |
| BR46 | Bản in là phiếu tính tiền nội bộ, không phải hóa đơn điện tử. | 6.1.6 | Có căn cứ | PDF hóa đơn ghi "phiếu tính tiền nội bộ, không phải hóa đơn điện tử" (`InvoicePdfGenerator`) | Đã triển khai |

### Thanh toán và công nợ

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR47 | Số tiền thu phải lớn hơn 0 và không vượt số còn thiếu. Được thu nhiều lần; trạng thái hóa đơn tự tính theo số đã thu. | 6.2.1, 6.2.3 | Có căn cứ | `PaymentService.RecordPaymentAsync`; `SetStatus` tính lại trạng thái | Đã triển khai |
| BR48 | Một lần trả cho nhiều hóa đơn thì trừ vào hóa đơn cũ nhất trước. | 6.2.1, 6.2.3, 6.3.1 | Có căn cứ | Mỗi khoản thu gắn một hóa đơn. Đợt 4 | Chưa triển khai |
| BR49 | Chuyển khoản do chủ nhà trọ tự kiểm tra tài khoản ngân hàng, nhập mã giao dịch rồi xác nhận. Hệ thống không kết nối ngân hàng. | 6.2.2, 6.2.3 | Có căn cứ | `PaymentService`, `HeldMoneyService` bắt nhập mã giao dịch khi chuyển khoản; không kết nối ngân hàng | Đã triển khai |
| BR50 | Một mã giao dịch chỉ được ghi nhận một lần. Nếu một lần chuyển trả nhiều hóa đơn thì ghi một khoản thu rồi phân bổ. | 6.2.3 | Đề xuất | Mã không trùng: index `IX_Payments_TransactionCode`, kiểm tra chéo với tiền cọc. Phân bổ một mã cho nhiều hóa đơn chưa có | Một phần |
| BR51 | Không thu tiền trên hóa đơn đã hủy. | 6.2.1, 6.2.3 | Đề xuất | `PaymentService.RecordPaymentAsync` chặn hóa đơn đã hủy; giao diện ẩn ô thu tiền và QR (sửa L4) | Đã triển khai |
| BR52 | Khoản thu ghi nhầm thì hủy kèm lý do, không xóa; công nợ được tính lại. | 6.2.4 | Có căn cứ | `PaymentService.CancelAsync`: bắt lý do, không xóa | Đã triển khai |
| BR53 | Công nợ = tổng phát sinh trừ tổng đã thu của các hóa đơn chưa hủy. Mỗi khoản nợ chỉ tính một lần. | 6.3.1, 9.1 | Có căn cứ | `InvoiceService.GetDebtorsAsync`, `DashboardService` (sửa L1) | Đã triển khai |

### Thu chi và báo cáo

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR54 | Tiền cọc và tạm ứng lúc thu là tiền giữ hộ, không phải doanh thu. Tạm ứng thành doanh thu khi trừ vào hóa đơn; cọc thành thu nhập khi khách mất cọc. | 4.2.1, 7.4, 9.3.1 | Đề xuất | Sổ `HeldMoneyEntries` tách khỏi hóa đơn. Chưa có báo cáo doanh thu để áp dụng phần "thành doanh thu khi…" | Một phần |
| BR55 | Báo cáo tách hai số: doanh thu phát sinh (theo hóa đơn của kỳ) và tiền thực thu (theo ngày thu). | 9.1, 9.3.1 | Có căn cứ | Tổng quan chỉ có số đã thu của hóa đơn kỳ này (L11). Đợt 5, GĐ2 | Chưa triển khai |
| BR56 | Không lập phiếu thu cho tiền đã ghi qua hóa đơn, cọc hoặc tạm ứng. | 7.2, 7.4 | Có căn cứ | Chưa có phiếu thu (7.2, GĐ2) | Chưa triển khai |
| BR57 | Lợi nhuận = doanh thu phát sinh − chi phí. Hoàn cọc không phải chi phí. | 7.3, 9.3.2, 9.3.3 | Đề xuất | Chưa có báo cáo lợi nhuận (GĐ2) | Chưa triển khai |

### Sửa chữa, thông báo và chứng từ

| Mã | Quy tắc | Phân hệ (chức năng) | Căn cứ | Bằng chứng trong mã | Trạng thái |
|---|---|---|---|---|---|
| BR58 | Mỗi lần sửa chữa phải ghi bên chịu phí. Chủ nhà trọ chịu thì lập phiếu chi; khách chịu thì đưa vào hóa đơn kỳ sau. | 8.1.3, 7.3, 6.1.1 | Đề xuất | Bắt chọn bên chịu khi làm xong; khách chịu thì vào hóa đơn kế tiếp (`RepairRepository.GetUnbilledTenantChargesAsync`). Chủ trọ chịu chưa có phiếu chi (7.3) | Một phần |
| BR59 | Hệ thống chỉ soạn nội dung thông báo. Chủ nhà trọ tự gửi cho khách. | 8.3.1 | Có căn cứ | Chưa có thông báo (8.3.1, GĐ2) | Chưa triển khai |
| BR60 | Hợp đồng và chứng từ tiền không xóa, chỉ hủy hoặc kết thúc kèm lý do và thời điểm. Mọi thay đổi được ghi nhật ký. | 1.3, 4.4.2, 6.1.3, 6.2.4, 7.2, 7.3 | Đề xuất | Hợp đồng, hóa đơn, khoản thu, tiền cọc không xóa, chỉ hủy kèm lý do. Chưa có nhật ký thao tác (1.3) | Một phần |

## 3.5. Functional Requirements (yêu cầu chức năng)

Mỗi chức năng lá của BFD là một yêu cầu chức năng, đánh số FR01–FR70 theo thứ tự mã BFD (FR01 là 1.1, FR70 là 9.3.4). Actor của mọi yêu cầu là chủ nhà trọ (CT). Mức ưu tiên theo MoSCoW: **Must** là MVP (GĐ1, Đợt 0–5); **Should** là GĐ2 đã làm sớm hoặc Đợt 6–8; **Could** là Đợt 9–10. Cách xếp ưu tiên là đề xuất của tài liệu này, dựa trên thứ tự đợt đã chốt ở tài liệu 08 của BA.

Điều kiện và kết quả của các yêu cầu GĐ2 chưa làm chỉ ghi ở mức BFD, vì chưa được đặc tả chi tiết.

| ID | Mã BFD | Tên | Mô tả | Ưu tiên | Điều kiện | Kết quả | Trạng thái |
|---|---|---|---|---|---|---|---|
| FR01 | 1.1 | Đăng nhập, đăng xuất | Xác nhận chủ nhà trọ trước khi vào hệ thống | Must | Có tài khoản; không bị tạm khóa | Vào trang Tổng quan; sai 5 lần thì khóa 15 phút | Đã có |
| FR02 | 1.2 | Cập nhật hồ sơ và mật khẩu | Sửa thông tin cá nhân, đổi mật khẩu, lấy lại mật khẩu khi quên | Must | Đã đăng nhập (đổi mật khẩu) hoặc có mã khôi phục (quên mật khẩu) | Mật khẩu mới có hiệu lực, các máy khác bị đăng xuất, cấp mã khôi phục mới | Đã có |
| FR03 | 1.3 | Theo dõi nhật ký thao tác | Tra cứu đã thay đổi gì, lúc nào | Should | — | — | Chưa có |
| FR04 | 2.1.1 | Cập nhật thông tin cơ sở | Tên, điện thoại, địa chỉ in trên chứng từ | Must | Đã đăng nhập | Tên, địa chỉ, chủ trọ in trên chứng từ | Đã có |
| FR05 | 2.1.2 | Thiết lập tài khoản nhận tiền | Ngân hàng, số tài khoản dùng để tạo mã QR | Must | Nhập đủ ngân hàng, số tài khoản, tên chủ tài khoản | Hóa đơn còn nợ có mã VietQR | Đã có |
| FR06 | 2.1.3 | Mở, ngừng hoạt động cơ sở | Thêm cơ sở mới, ngừng cơ sở không còn kinh doanh | Should | — | — | Chưa có |
| FR07 | 2.1.4 | Quản lý tòa nhà, tầng | Chia cơ sở thành tòa, tầng để lọc và ghi chỉ số theo tuyến | Should | — | — | Chưa có |
| FR08 | 2.2.1 | Quản lý loại phòng | Nhóm phòng cùng tiêu chuẩn và mức giá | Should | — | — | Chưa có |
| FR09 | 2.2.2 | Quản lý hồ sơ phòng | Thêm, sửa, ngừng sử dụng phòng; gồm diện tích và giá niêm yết | Must | Mã phòng chưa có trong cơ sở | Phòng mới ở trạng thái trống; phòng đã từng thuê chỉ ngừng sử dụng | Đã có |
| FR10 | 2.2.3 | Theo dõi trạng thái phòng | Trống, đang thuê, đang sửa chữa | Must | Phòng không có hợp đồng hiệu lực (để đổi tay) | Trống hoặc đang sửa chữa; Đang thuê do hợp đồng đặt | Đã có |
| FR11 | 2.3.1 | Khai báo tài sản, thiết bị | Danh sách đồ đạc, thiết bị theo phòng, kèm giá trị đền bù | Should | Phòng tồn tại | Món đồ có số lượng, tình trạng, tiền đền | Đã có |
| FR12 | 2.3.2 | Kiểm kê tình trạng tài sản | Ghi nhận còn, hỏng, mất tại một thời điểm | Should | Lập trong biên bản nhận, trả phòng | Tình trạng từng món được cập nhật | Đã có |
| FR13 | 3.1.1 | Quản lý thông tin khách thuê | Họ tên, điện thoại, số CCCD, liên hệ khẩn cấp | Must | Họ tên; người đứng tên cần điện thoại, CCCD | Hồ sơ khách; trùng CCCD thì cảnh báo trước khi lưu | Đã có |
| FR14 | 3.1.2 | Lưu trữ giấy tờ tùy thân | Ảnh giấy tờ, ngày cấp, nơi cấp | Should | — | — | Chưa có |
| FR15 | 3.2.1 | Đăng ký người ở cùng | Thêm người ở vào hợp đồng, kèm ngày bắt đầu ở | Must | Hợp đồng hiệu lực; ngày đến không trước ngày bắt đầu | Người ở cùng được đếm vào số người từ ngày đến | Đã có |
| FR16 | 3.2.2 | Kết thúc ở cùng | Ghi ngày rời đi, giữ lại lịch sử | Must | Ngày đi không trước ngày đến | Giữ lịch sử, không còn được đếm sau ngày đi | Đã có |
| FR17 | 3.3 | Theo dõi khai báo tạm trú | Tình trạng khai báo và thời hạn tạm trú của từng người ở | Should | — | — | Chưa có |
| FR18 | 4.1.1 | Ghi nhận giữ chỗ phòng | Giữ phòng cho khách trước khi ký, có thể kèm tiền giữ chỗ | Should | — | — | Chưa có |
| FR19 | 4.1.2 | Lập hợp đồng thuê | Chọn phòng, khách, thời hạn, giá thuê, cọc và tạm ứng | Must | Phòng trống; khách có CCCD và điện thoại; ngày hết hạn sau ngày bắt đầu | Hợp đồng hiệu lực, phòng sang Đang thuê, tự đăng ký dịch vụ mặc định | Đã có |
| FR20 | 4.1.3 | Xuất hợp đồng PDF | In hợp đồng để hai bên ký | Must | Hợp đồng tồn tại | Tệp PDF có hai bên, người ở cùng, giá, dịch vụ, điều khoản | Đã có |
| FR21 | 4.2.1 | Ghi nhận thu cọc và tạm ứng | Số tiền, ngày thu, hình thức thu khi ký hợp đồng | Must | Hợp đồng hiệu lực; không vượt mức thỏa thuận; chuyển khoản có mã | Dòng thu trong sổ cọc, tạm ứng | Đã có |
| FR22 | 4.2.2 | Theo dõi số dư cọc và tạm ứng | Còn giữ bao nhiêu, đã trừ vào kỳ nào | Must | Hợp đồng tồn tại | Số đã nhận, còn thiếu, đang giữ của từng quỹ | Đã có |
| FR23 | 4.2.3 | Hoàn trả, khấu trừ tiền cọc | Quyết toán cọc và tạm ứng khi kết thúc hợp đồng | Must | Trả phòng | Số tiền hoàn hoặc khách trả thêm (chưa xét mất cọc) | Một phần |
| FR24 | 4.3.1 | Theo dõi hợp đồng sắp hết hạn | Danh sách hợp đồng còn từ 30 ngày trở xuống và hợp đồng đã quá hạn | Must | Có hợp đồng còn từ 30 ngày trở xuống hoặc quá hạn | Hiện ở Tổng quan và tab Sắp hết, quá hạn | Đã có |
| FR25 | 4.3.2 | Gia hạn hợp đồng | Đổi ngày kết thúc và giá thuê, giữ nguyên cọc và tạm ứng | Must | Hợp đồng hiệu lực; ngày mới sau ngày cũ | Ngày hết hạn mới, lịch sử gia hạn, giá mới từ tháng hiệu lực | Đã có |
| FR26 | 4.3.3 | Xác nhận không gia hạn | Chốt khách sẽ rời đi, bắt đầu trừ tạm ứng vào tiền phòng | Must | Hợp đồng hiệu lực, chưa xác nhận trước đó | Tạm ứng bắt đầu trừ vào tiền phòng, không thu thêm tạm ứng | Đã có |
| FR27 | 4.3.4 | Cập nhật điều khoản hợp đồng | Sửa sai hoặc ghi phụ lục khi hai bên thỏa thuận lại | Must | Có ít nhất một điều khoản thay đổi; có nội dung thỏa thuận | Lịch sử thay đổi; giá mới từ tháng hiệu lực | Đã có |
| FR28 | 4.3.5 | Chuyển phòng | Chuyển khách sang phòng khác, mang theo cọc và công nợ | Should | — | — | Chưa có |
| FR29 | 4.4.1 | Lập biên bản bàn giao phòng | Tình trạng phòng, tài sản, chỉ số khi nhận và khi trả phòng | Should | Hợp đồng hiệu lực; ngày không ở tương lai | Biên bản có kiểm từng món; trả phòng tính tiền đền; in PDF | Đã có |
| FR30 | 4.4.2 | Thanh lý hợp đồng | Chốt công nợ, kết thúc hợp đồng, trả phòng về trạng thái trống | Must | Hợp đồng hiệu lực | Hợp đồng kết thúc, phòng trống, cọc và tạm ứng tất toán (chưa có hóa đơn cuối) | Một phần |
| FR31 | 4.5 | Tra cứu lịch sử thuê | Ai đã thuê phòng nào, từ khi nào đến khi nào | Must | Phòng hoặc khách có hợp đồng | Danh sách hợp đồng theo thời gian | Đã có |
| FR32 | 5.1.1 | Quản lý danh mục dịch vụ | Khai báo dịch vụ và cách tính phí | Must | Tên chưa có; có đơn giá ban đầu | Dịch vụ dùng được khi đăng ký cho hợp đồng | Đã có |
| FR33 | 5.1.2 | Thiết lập đơn giá | Đơn giá điện, nước, dịch vụ kèm ngày bắt đầu áp dụng | Must | Mỗi ngày áp dụng một mức giá | Hóa đơn có ngày chốt từ ngày áp dụng dùng giá mới | Đã có |
| FR34 | 5.1.3 | Đăng ký dịch vụ cho phòng | Phòng nào dùng dịch vụ gì, số lượng bao nhiêu | Must | Hợp đồng hiệu lực; dịch vụ đang dùng được; chưa đăng ký trùng | Dịch vụ được tính vào hóa đơn kể từ ngày bắt đầu | Đã có |
| FR35 | 5.2.1 | Ghi chỉ số định kỳ | Nhập số điện, nước mới của tất cả phòng đang thuê trong kỳ | Must | Có hợp đồng hiệu lực; số mới không nhỏ hơn số cũ | Một lần ghi mỗi hợp đồng mỗi kỳ, số cũ nối theo phòng; không ghi số nước khi nước tính theo người (CR-09) | Đã có |
| FR36 | 5.2.2 | Điều chỉnh chỉ số ghi sai | Sửa chỉ số khi chưa lập hóa đơn; đã lập thì phải hủy hóa đơn trước | Must | Lần ghi gần nhất của phòng; kỳ chưa có hóa đơn hiệu lực; có lý do | Chỉ số mới, lưu số trước khi sửa | Đã có |
| FR37 | 5.2.3 | Cảnh báo chỉ số bất thường | Báo khi mức tiêu thụ lệch nhiều so với các kỳ trước | Should | Đang nhập số mới | Nhắc trên màn hình khi dùng gấp đôi tháng trước | Một phần |
| FR38 | 5.2.4 | Ghi nhận thay đồng hồ | Chốt số đồng hồ cũ và nhận số đầu của đồng hồ mới | Should | — | — | Chưa có |
| FR39 | 5.2.5 | Tra cứu lịch sử chỉ số | Chỉ số và mức tiêu thụ qua các kỳ | Must | Phòng có lần ghi | 12 lần ghi gần nhất ở trang phòng, 6 tháng ở trang Điện nước | Đã có |
| FR40 | 6.1.1 | Lập hóa đơn định kỳ | Tổng hợp tiền phòng, điện, nước, dịch vụ, phí khác, giảm trừ | Must | Hợp đồng hiệu lực có chỉ số của kỳ, chưa có hóa đơn kỳ đó | Hóa đơn chưa thu; nước theo đồng hồ hoặc theo số người (CR-09); trừ tạm ứng nếu không gia hạn; cộng sửa chữa khách chịu | Một phần |
| FR41 | 6.1.2 | Lập hóa đơn tất toán | Hóa đơn cuối khi khách trả phòng giữa kỳ | Must | Khách trả phòng giữa kỳ | (Chưa có) Hóa đơn cuối theo số ngày ở | Chưa có |
| FR42 | 6.1.3 | Hủy hóa đơn | Hủy hóa đơn lập nhầm khi chưa thu tiền | Must | Hóa đơn chưa thu đồng nào | Hóa đơn hủy, tạm ứng đã trừ được trả lại, lập lại được kỳ đó | Đã có |
| FR43 | 6.1.4 | Điều chỉnh hóa đơn đã thu | Ghi khoản chênh lệch thay vì sửa hóa đơn cũ | Could | — | — | Chưa có |
| FR44 | 6.1.5 | Tra cứu hóa đơn | Danh sách, chi tiết và trạng thái hóa đơn | Must | Có hóa đơn | Sổ hóa đơn theo tháng và trang chi tiết | Đã có |
| FR45 | 6.1.6 | Xuất hóa đơn PDF | In hoặc gửi phiếu tính tiền cho khách | Must | Hóa đơn tồn tại | Tệp PDF phiếu tính tiền; hóa đơn hủy ghi rõ đã hủy | Đã có |
| FR46 | 6.2.1 | Ghi nhận thu tiền mặt | Thu đủ hoặc thu một phần bằng tiền mặt | Must | Hóa đơn chưa hủy; số tiền lớn hơn 0, không vượt số còn thiếu; ngày không ở tương lai | Khoản thu; hóa đơn chuyển thu một phần hoặc đã thu đủ | Đã có |
| FR47 | 6.2.2 | Tạo mã QR thanh toán | Mã chuyển khoản điền sẵn số tiền còn thiếu và mã hóa đơn | Must | Đã có tài khoản nhận tiền; hóa đơn còn nợ | Ảnh QR có số tiền còn thiếu và mã hóa đơn | Đã có |
| FR48 | 6.2.3 | Xác nhận chuyển khoản | Chủ nhà trọ tự kiểm tra tài khoản ngân hàng, nhập mã giao dịch và số tiền rồi xác nhận | Must | Như 6.2.1, cộng mã giao dịch chưa dùng | Khoản thu chuyển khoản có mã giao dịch | Đã có |
| FR49 | 6.2.4 | Hủy khoản thu ghi nhầm | Hủy khoản thu kèm lý do, trả lại công nợ | Must | Khoản thu chưa hủy; có lý do | Khoản thu hủy, hóa đơn tính lại số đã thu | Đã có |
| FR50 | 6.2.5 | Tra cứu lịch sử thanh toán | Các lần nộp tiền theo hóa đơn, phòng, khách | Must | Có khoản thu trong tháng | Danh sách theo ngày thu, tách tiền mặt và chuyển khoản | Đã có |
| FR51 | 6.3.1 | Theo dõi công nợ | Số tiền còn nợ theo phòng, khách | Must | Có hóa đơn chưa thu đủ | Danh sách nợ theo phòng, tổng nợ | Đã có |
| FR52 | 6.3.2 | Theo dõi hóa đơn quá hạn | Hóa đơn chưa thu đủ sau hạn thanh toán | Must | Hóa đơn quá hạn thanh toán | Nhãn trễ hạn theo số ngày | Đã có |
| FR53 | 7.1 | Quản lý danh mục thu chi | Phân loại khoản thu, chi (vận hành, sửa chữa, thuế…) | Could | — | — | Chưa có |
| FR54 | 7.2 | Lập phiếu thu | Khoản thu ngoài hóa đơn và ngoài tiền cọc | Could | — | — | Chưa có |
| FR55 | 7.3 | Lập phiếu chi | Chi vận hành, sửa chữa, hoàn cọc | Could | — | — | Chưa có |
| FR56 | 7.4 | Theo dõi sổ quỹ | Tiền vào, ra và số dư theo tiền mặt, tài khoản | Could | — | — | Chưa có |
| FR57 | 8.1.1 | Ghi nhận yêu cầu sửa chữa | Ghi lại sự cố do khách báo hoặc tự phát hiện | Should | Phòng tồn tại; ngày báo không ở tương lai | Việc ở trạng thái chưa làm | Đã có |
| FR58 | 8.1.2 | Giao việc cho thợ | Chọn thợ, hẹn ngày sửa, chi phí dự kiến | Should | Việc chưa xong, chưa hủy; có ít nhất một thông tin hẹn | Việc chuyển sang đang làm | Đã có |
| FR59 | 8.1.3 | Cập nhật tiến độ và kết quả | Đang làm, hoàn thành, chi phí, bên chịu phí | Should | Việc chưa hủy; chi phí chưa vào hóa đơn | Đã xong; món đồ về tốt hoặc thêm món mới; khách chịu thì vào hóa đơn kế tiếp | Đã có |
| FR60 | 8.2 | Tra cứu lịch sử bảo trì | Các lần sửa chữa theo phòng, theo thiết bị | Should | Có việc sửa chữa | Danh sách lọc theo phòng, tình trạng | Đã có |
| FR61 | 8.3.1 | Soạn thông báo cho khách thuê | Soạn sẵn nội dung nhắc nợ, thông báo chung để in hoặc tự gửi | Could | — | — | Chưa có |
| FR62 | 8.3.2 | Thiết lập nhắc việc | Tự nhắc chủ nhà trọ: đến kỳ ghi số, hóa đơn quá hạn, hợp đồng sắp hết hạn | Could | — | — | Chưa có |
| FR63 | 9.1 | Theo dõi tổng quan | Tình trạng phòng, công nợ, việc cần xử lý trong ngày | Must | Đã đăng nhập | Số phòng theo trạng thái, việc cần làm, tiền tháng, thời hạn hợp đồng | Một phần |
| FR64 | 9.2.1 | Thống kê tỷ lệ lấp đầy | Tỷ lệ phòng có khách theo thời gian | Could | — | — | Chưa có |
| FR65 | 9.2.2 | Thống kê khách thuê và hợp đồng | Khách mới, khách rời đi, hợp đồng theo trạng thái | Could | — | — | Chưa có |
| FR66 | 9.2.3 | Thống kê tiêu thụ điện, nước | Mức dùng theo phòng, theo kỳ | Could | — | — | Chưa có |
| FR67 | 9.3.1 | Thống kê doanh thu | Doanh thu phát sinh và tiền thực thu, trình bày tách riêng | Could | — | — | Chưa có |
| FR68 | 9.3.2 | Thống kê chi phí | Theo loại chi, cơ sở, thời gian | Could | — | — | Chưa có |
| FR69 | 9.3.3 | Thống kê lợi nhuận | Doanh thu trừ chi phí | Could | — | — | Chưa có |
| FR70 | 9.3.4 | Thống kê công nợ | Nợ theo thời gian quá hạn, theo cơ sở | Could | — | — | Chưa có |

## 3.6. Non-functional Requirements (yêu cầu phi chức năng)

Chưa có tài liệu NFR được chốt từ trước (mã NFR-04 được nhắc trong mã cũ nhưng tài liệu gốc không còn). Bảng dưới đánh giá theo những gì **kiểm chứng được**; mục nào chưa đo thì ghi rõ, không tự khẳng định đạt chuẩn.

| Mã | Nhóm | Yêu cầu | Đánh giá | Bằng chứng, giới hạn |
|---|---|---|---|---|
| NFR01 | Hiệu năng | Trang mở nhanh với quy mô vài phòng đến vài chục phòng | Đáp ứng một phần | Chưa đo thời gian phản hồi. Mỗi trang nạp toàn bộ hợp đồng kèm dữ liệu liên quan (`ContractRepository.WithDetails`), ổn với quy mô nhỏ nhưng sẽ chậm khi dữ liệu lớn (TD-09, tài liệu 13) |
| NFR02 | Hiệu năng | Chạy trong giới hạn bộ nhớ của gói miễn phí (512 MB) | Đáp ứng trong kiểm thử | Kiểm thử TC-172: 186 MB sau toàn bộ kịch bản |
| NFR03 | Bảo mật | Không có mật khẩu mặc định khi chạy trên mạng | Đáp ứng | `DatabaseSeeder.SeedOwner` dừng nếu thiếu `AdminPassword` ở môi trường không phải Development (sửa L13) |
| NFR04 | Bảo mật | Mật khẩu băm, chống đoán mật khẩu | Đáp ứng | `PasswordHasher`; khóa 15 phút sau 5 lần sai (`AuthService`), là mức đề xuất |
| NFR05 | Bảo mật | Chống giả mạo form (CSRF) | Đáp ứng | `[ValidateAntiForgeryToken]` trên các action POST |
| NFR06 | Bảo mật | Cookie an toàn sau proxy HTTPS | Đáp ứng | `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` trong Dockerfile; kiểm thử TC-004 |
| NFR07 | Bảo mật | Không để bí mật trong mã nguồn | Đáp ứng | Chuỗi kết nối, mật khẩu admin đọc từ biến môi trường; `appsettings.Development.json` đã gỡ khỏi kho (commit `63fc517`) và có trong `.gitignore`. Lịch sử Git cũ vẫn có bản `appsettings.Development.json` của SQL Server LocalDB, không chứa mật khẩu |
| NFR08 | Phân quyền | Mọi trang yêu cầu đăng nhập | Đáp ứng | `AuthorizeFilter` toàn cục; kiểm thử TC-001 |
| NFR09 | Toàn vẹn dữ liệu | Nghiệp vụ tiền ghi trong một giao dịch | Đáp ứng phần lớn | `IUnitOfWork.InTransactionAsync` cho lập hợp đồng, trả phòng, lập và hủy hóa đơn, thu và hủy khoản thu (sửa L14) |
| NFR10 | Toàn vẹn dữ liệu | Không tin số liệu tính toán gửi từ trình duyệt | Đáp ứng | `InvoiceService.ConfirmBatchAsync` tính lại toàn bộ; `MeterReadingService.SaveBatchAsync` lấy lại số cũ từ database |
| NFR11 | Toàn vẹn dữ liệu | Chứng từ không bị xóa | Đáp ứng | Xem tài liệu 07 mục 7.5 |
| NFR12 | Khả năng sử dụng | Giao diện tiếng Việt có dấu, thao tác ít bước | Đáp ứng | Mọi View; Design System |
| NFR13 | Khả năng sử dụng | Đọc được, thao tác được bằng bàn phím | Đáp ứng một phần | Đo độ tương phản chữ trên các trang chính: thấp nhất 6,28:1 (đạt mức AA 4,5:1). Chưa kiểm tra đầy đủ bằng trình đọc màn hình |
| NFR14 | Responsive | Dùng được trên điện thoại | Đáp ứng trong kiểm tra | Chụp màn hình ở 390 px và 1280 px (ảnh trong tài liệu 09); bảng chuyển dạng thẻ trên màn hình hẹp (`.table-stack`) |
| NFR15 | Khả năng bảo trì | Mã chia lớp rõ, có tài liệu | Đáp ứng | Tài liệu 06, 11 |
| NFR16 | Khả năng bảo trì | Có kiểm thử tự động chạy lại được | **Chưa đáp ứng trong kho mã** | Kịch bản 186 mục nằm ngoài kho (tài liệu 12) |
| NFR17 | Khả năng mở rộng | Thêm cơ sở, thêm vai trò về sau | Đáp ứng một phần | Dữ liệu có `PropertyId`; chưa có vai trò |
| NFR18 | Sao lưu, phục hồi | Sao lưu định kỳ, khôi phục được | **Chưa đáp ứng tự động** | Ứng dụng không tự sao lưu; dựa vào `pg_dump` thủ công và khả năng khôi phục giới hạn của Neon (tài liệu 10) |
| NFR19 | Tính sẵn sàng | Truy cập được khi cần | Đáp ứng có giới hạn | Gói Free của Render cho máy chủ ngủ sau 15 phút không dùng; lần mở kế tiếp chờ khoảng 1 phút. Không có cam kết thời gian hoạt động |
| NFR20 | Múi giờ | Ngày giờ theo giờ Việt Nam ở mọi nơi chạy | Đáp ứng khi cấu hình đúng | `TZ=Asia/Ho_Chi_Minh` trong Dockerfile; kiểm thử TC-166 |
| NFR21 | Nhật ký | Ghi lỗi và thao tác | Chưa đáp ứng | Chỉ có log mặc định của ASP.NET Core ra console; mã nghiệp vụ không dùng `ILogger`; chưa có nhật ký thao tác (1.3) |
