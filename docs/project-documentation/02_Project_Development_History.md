# 02. Quá trình phát triển dự án

| Mục | Nội dung |
|---|---|
| Mục đích | Tổng hợp những gì đã làm từ khi có mã nguồn ban đầu đến trạng thái hiện tại, kèm bằng chứng kiểm chứng được |
| Đối tượng đọc | Chủ dự án, giảng viên hoặc người nghiệm thu, lập trình viên tiếp quản |
| Phạm vi | Từ commit đầu tiên (15/09/2026) đến commit `7f225d6` (22/12/2026) và thay đổi CR-09 chưa commit |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | Lịch sử Git của kho `jocyphm16/HomeStayManagement`; tên và ngày của các migration; [tài liệu 00 của BA](../business-analysis/00_Change_Log.md) (nhật ký thay đổi yêu cầu có ngày giờ); [tài liệu 02 của BA](../business-analysis/02_Current_System_Analysis.md) (hiện trạng mã nguồn cũ và các lỗi đã sửa); [tài liệu 08 của BA](../business-analysis/08_Development_Roadmap.md) (đợt phát triển) |

Tài liệu liên quan: [01. Tổng quan](01_Project_Overview.md), [12. Kiểm thử](12_Testing_Documentation.md), [13. Đánh giá hiện trạng](13_System_Review_and_Technical_Debt.md).

## Mục lục

- [Giới hạn xác minh](#giới-hạn-xác-minh)
- [Dòng thời gian](#dòng-thời-gian)
- [Từng giai đoạn](#từng-giai-đoạn)
- [Bảng tổng hợp](#bảng-tổng-hợp)

## Giới hạn xác minh

Đọc phần này trước khi dùng tài liệu làm báo cáo:

1. **Giai đoạn trước 21/12/2026 gần như không có tài liệu.** Lịch sử Git chỉ có 2 commit ngày 15/09/2026 ("first commit" và "Add project source and gitignore"), đưa lên toàn bộ mã nguồn cùng lúc. Các migration SQL Server trong commit đó đề ngày 30/08/2026. Không còn tài liệu khảo sát, yêu cầu hay thiết kế của giai đoạn này: mã nguồn cũ có nhắc các mã BR-01, BR-03, BR-04, BR-07, FR-12, NFR-04 nhưng tệp tài liệu gốc không còn (câu Q12 trong [tài liệu 09 của BA](../business-analysis/09_Open_Questions.md)). Vì vậy với giai đoạn này chỉ xác nhận được **kết quả** (mã nguồn có gì), không xác nhận được **quá trình** (ai làm, làm khi nào, theo phương pháp nào).
2. **Giai đoạn 21–22/12/2026** được làm cùng trợ lý AI, ghi vết ở tài liệu 00 với ngày giờ của từng phiên bản. Mã nguồn của giai đoạn này được đưa lên GitHub thành 3 commit ngày 22/12/2026 (`63fc517`, `6c73ee0`, `7f225d6`), không tách theo từng đợt. Các đợt được xác nhận qua tài liệu 08, tên migration và kiểm thử tự động.
3. Không có số giờ công, người thực hiện cụ thể hay biên bản họp. Tài liệu không ghi các thông tin này.

## Dòng thời gian

| Thời điểm | Sự kiện | Bằng chứng |
|---|---|---|
| 30/08/2026 | Các migration SQL Server đầu tiên: người dùng, phòng, khách, hợp đồng, cấu hình, chỉ số, hóa đơn, thanh toán, trạng thái gia hạn, hủy hóa đơn, QR | Tên 11 migration `20260830...` trong commit `c7d7181` |
| 15/09/2026 | Đưa mã nguồn lên GitHub | Commit `0832328`, `c7d7181` |
| 21/12/2026 | Phân tích hiện trạng mã nguồn, phát hiện lỗi L1–L14; vẽ BFD, DFD; chốt 15 câu hỏi; thu hẹp phạm vi còn chủ nhà trọ (v1.0–v1.3) | Tài liệu 00 mục 1, tài liệu 02, 05, 09, 10 |
| 21/12/2026 | Chuyển sang PostgreSQL (CR-06) | Migration `20261221171852_InitialPostgres` |
| 21–22/12/2026 | Đợt 0 sửa lỗi gấp; thiết kế lại giao diện (CR-07); Đợt 1 tài khoản và cơ sở | Tài liệu 00 v1.4–v1.6; migration `20261221181120_AddPropertyAndAccountSecurity` |
| 22/12/2026 | Đợt 2 hợp đồng, người ở cùng, cọc và tạm ứng | Migration `20261222001354_AddContractHistoryAndHeldMoney` |
| 22/12/2026 | CR-08 đồ đạc, bàn giao, sửa chữa, thu chuyển khoản có mã | Migration `20261222011300_AddAssetsHandoversRepairsPayments`; tài liệu 00 v1.7 |
| 22/12/2026 | Đợt 3 điện, nước, dịch vụ | Migration `20261222015526_AddServicesAndMeterAdjustments`; tài liệu 00 v1.8 |
| 22/12/2026 16:43 | CR-09 tiền nước tính theo người, 100.000đ mỗi người mỗi tháng (chưa commit) | Migration `20261222095129_WaterChargeByPerson`; tài liệu 00 v1.9 |
| 22/12/2026 | Đưa lên GitHub, dựng trên Render, database trên Neon; sửa cách đọc chuỗi kết nối | Commit `63fc517`, `6c73ee0`, `7f225d6`; log dựng Render do chủ dự án gửi |

## Từng giai đoạn

### 1. Khảo sát và xác định bài toán

- **Trạng thái:** Đã làm cho giai đoạn 21/12/2026. Giai đoạn đầu (trước 15/09/2026): không đủ bằng chứng.
- **Mục tiêu:** Hiểu mã nguồn đang có làm được gì, sai ở đâu, trước khi thiết kế tiếp.
- **Công việc:** Đọc toàn bộ Controller, Service, Repository, Entity, View, migration và cấu hình; lập bảng hiện trạng chức năng kèm dòng mã; liệt kê lỗi nghiệp vụ.
- **Phương pháp:** Đọc mã và truy vết từng nghiệp vụ, đối chiếu số liệu bằng ví dụ tính tay (ví dụ lỗi L1 cộng trùng công nợ).
- **Đầu vào:** Mã nguồn commit `c7d7181` cùng phần sửa dở chưa commit (chuyển PostgreSQL dở dang, lỗi L2).
- **Kết quả:** [Tài liệu 02 của BA](../business-analysis/02_Current_System_Analysis.md): bảng hiện trạng, 14 lỗi L1–L14 có mức độ và vị trí mã.
- **Quyết định quan trọng:** Sửa các lỗi làm sai số tiền (L1, L4) trước khi thêm chức năng.

### 2. Thu thập yêu cầu nghiệp vụ

- **Trạng thái:** Đã làm, dưới dạng câu hỏi và quyết định.
- **Công việc:** Lập 15 câu hỏi mà mã nguồn không trả lời được (cho thuê theo giường, cách tính dịch vụ, tiền giữ chỗ, tính tiền tháng lẻ, trả phòng trước hạn, chọn database…). Chủ dự án chốt ngày 21/12/2026.
- **Kết quả:** [Tài liệu 09 của BA](../business-analysis/09_Open_Questions.md) (Q1–Q15), [tài liệu 06](../business-analysis/06_Business_Rules.md) (BR01–BR60, mỗi quy tắc ghi "có căn cứ" hay "đề xuất").
- **Còn tồn tại:** Nhiều quy tắc là đề xuất mặc định được chấp nhận, chưa kiểm chứng với vận hành thật (ví dụ khóa 15 phút sau 5 lần sai, BR34 cảnh báo chỉ số).

### 3. Xác định đối tượng sử dụng

- **Trạng thái:** Đã làm.
- **Kết quả:** Ban đầu dự kiến 4 đối tượng (chủ nhà trọ, nhân viên, người thuê, quản trị nền tảng). Ngày 21/12/2026 chốt chỉ chủ nhà trọ dùng hệ thống (CR-02, CR-03). [Tài liệu 03 của BA](../business-analysis/03_Actors_and_Roles.md).
- **Quyết định:** Không làm phân quyền nhiều vai trò; mọi trang yêu cầu đăng nhập.

### 4. Phân tích nghiệp vụ

- **Trạng thái:** Đã làm.
- **Kết quả:** 9 quy trình nghiệp vụ ([tài liệu 04 của BA](../business-analysis/04_Business_Processes.md)), 60 quy tắc nghiệp vụ, thuật ngữ thống nhất ([tài liệu 01 của BA](../business-analysis/01_Project_Overview.md) mục 4).
- **Quyết định:** Xác nhận chuyển khoản thủ công, không kết nối ngân hàng (CR-04), vì rủi ro bảo mật.

### 5. Xây dựng BFD

- **Trạng thái:** Đã làm và đã chốt.
- **Công cụ:** draw.io; bản Mermaid dạng văn bản.
- **Kết quả:** BFD tổng thể, 9 BFD phân hệ, BFD đầy đủ một trang; 70 chức năng lá có mã cố định ([tài liệu 05 của BA](../business-analysis/05_Functional_Decomposition.md), thư mục `docs/business-analysis/diagrams`).
- **Quyết định:** Không có cấp 4; thêm, sửa, ngừng gộp trong một chức năng "Quản lý…".

### 6. Xây dựng Use Case

- **Trạng thái:** **Chưa làm** trong các giai đoạn trước. Lập lần đầu trong bộ tài liệu này: [05. Đặc tả Use Case](05_Use_Case_Specification.md), dựa trên mã nguồn hiện tại.

### 7. Xây dựng DFD

- **Trạng thái:** Đã làm.
- **Kết quả:** DFD mức ngữ cảnh, mức 0, mức 1 cho 9 phân hệ, mức 2 cho các chức năng chính; 9 kho dữ liệu D1–D9 ([tài liệu 10 của BA](../business-analysis/10_DFD_Description.md)). Các đợt phát triển sau đó bám theo luồng dữ liệu của DFD (ví dụ 5.1.3 ghi "Dịch vụ đã đăng ký" vào D6).

### 8. Thiết kế cơ sở dữ liệu

- **Trạng thái:** Đã làm theo kiểu Code First: thiết kế nằm trong lớp thực thể và migration, không có tài liệu thiết kế riêng trước đây. ERD và từ điển dữ liệu lập lần đầu trong bộ tài liệu này: [07. Cơ sở dữ liệu](07_Database_Documentation.md).
- **Quyết định:** Chuyển SQL Server sang PostgreSQL (CR-06); mỗi đợt một migration, có bước chuyển dữ liệu cũ (tài liệu 08 của BA mục 4); không xóa chứng từ, chỉ hủy kèm lý do.

### 9. Thiết kế kiến trúc hệ thống

- **Trạng thái:** Kiến trúc nhiều lớp Controller, Service, Repository **có từ mã nguồn ban đầu** (commit `c7d7181` đã có 9 interface Service, 7 interface Repository). Giai đoạn 21–22/12/2026 giữ nguyên kiến trúc, thêm `IUnitOfWork` để gộp các bước ghi tiền thành một giao dịch (sửa L14).
- **Kết quả:** [06. Kiến trúc](06_System_Architecture.md).

### 10. Thiết kế giao diện

- **Trạng thái:** Đã làm (CR-07).
- **Phương pháp:** Dựng 3 hướng thiết kế cho màn hình Tổng quan, chủ dự án chọn hướng B; lập Design System "Biển số phòng" rồi áp cho mọi màn hình; kiểm tra trên máy tính (1280 px) và điện thoại (390 px), đo độ tương phản chữ.
- **Kết quả:** [`docs/design/DESIGN_SYSTEM.md`](../design/DESIGN_SYSTEM.md), trang mẫu thành phần [`docs/design/thanh-phan.html`](../design/thanh-phan.html), 5 tệp CSS trong `wwwroot/css`.

### 11–13. Xây dựng backend, frontend và tích hợp

Làm theo đợt, mỗi đợt một nhóm chức năng của BFD (tài liệu 08 của BA):

| Đợt | Nội dung | Chức năng BFD | Lỗi đã sửa | Migration |
|---|---|---|---|---|
| 0 | Sửa gấp trên mã hiện có, chuyển PostgreSQL | | L1, L2, L4, L5, L6, L13 (phần chạy trên mạng) | `InitialPostgres` |
| 1 | Tài khoản, cơ sở, phòng | 1.1, 1.2, 2.1.1, 2.1.2, 2.2.2, 2.2.3 | L8, L13 | `AddPropertyAndAccountSecurity` |
| 2 | Khách thuê, hợp đồng, cọc và tạm ứng | 3.1.1, 3.2.1, 3.2.2, 4.1.2, 4.1.3, 4.2.1, 4.2.2, 4.3.1–4.3.4, 4.5 | L7, L12 | `AddContractHistoryAndHeldMoney` |
| 2b (CR-08) | Đồ đạc, bàn giao, sửa chữa, thu chuyển khoản | 2.3.1, 2.3.2, 4.4.1, 8.1.1–8.1.3, 8.2; làm sớm 6.2.2–6.2.5 | | `AddAssetsHandoversRepairsPayments` |
| 3 | Điện, nước, dịch vụ | 5.1.1–5.1.3, 5.2.1, 5.2.2, 5.2.5 | L9, L10 | `AddServicesAndMeterAdjustments` |
| CR-09 | Tiền nước tính theo người | Thay đổi trong 5.1.2, 5.2.1, 6.1.1; không thêm chức năng | | `WaterChargeByPerson` |

Tích hợp bên ngoài: mã VietQR (thư viện QRCoder, `VietQrHelper`), PDF (QuestPDF). Không tích hợp ngân hàng.

**Quyết định thiết kế quan trọng** (đầy đủ ở tài liệu 08 của BA mục 7): chỉ số nối theo phòng; ngày chốt chỉ số là ngày ghi; đơn giá theo ngày áp dụng; dịch vụ đăng ký theo hợp đồng; giá thuê mới áp dụng từ tháng hiệu lực; sổ tiền cọc và tạm ứng tách khỏi doanh thu; khoản thu, hóa đơn chỉ hủy, không xóa.

**Còn tồn tại:** Đợt 4 và Đợt 5 chưa làm; lỗi L3, L11 còn mở, L14 đã làm phần lớn; xem [13. Đánh giá hiện trạng](13_System_Review_and_Technical_Debt.md).

### 14. Kiểm thử

- **Trạng thái:** Đã làm kiểm thử tự động đầu cuối và kiểm tra giao diện; chưa có kiểm thử đơn vị trong kho mã; chưa có nghiệm thu với người dùng thật.
- **Phương pháp:** Một kịch bản Python chạy ứng dụng thật trên PostgreSQL với cấu hình giống máy chủ (chế độ Production, SSL, chuỗi kết nối dạng URL), đi qua các nghiệp vụ bằng HTTP và đối chiếu số liệu trong database. Lần chạy ngày 22/12/2026 15:40: **172 mục đạt, 0 mục hỏng**. Sau CR-09, lần chạy 16:55: **186 mục đạt, 0 mục hỏng**. Kịch bản này nằm trong môi trường làm việc của trợ lý AI, **không có trong kho mã**.
- **Kết quả:** [12. Kiểm thử và nghiệm thu](12_Testing_Documentation.md).

### 15. Triển khai và hoàn thiện

- **Trạng thái:** Đang triển khai.
- **Công việc ngày 22/12/2026:** viết Dockerfile và hướng dẫn ([`docs/HUONG_DAN_DEPLOY.md`](../HUONG_DAN_DEPLOY.md)); gỡ `appsettings.Development.json` khỏi kho công khai vì chứa mật khẩu database trên máy cá nhân; đẩy mã lên nhánh `main`; tạo project Neon `fragrant-forest-20398403` vùng Singapore; tạo dịch vụ web trên Render.
- **Kết quả đã biết:** Bản dựng Docker trên Render thành công (log: restore, publish, xuất image). Ứng dụng dừng khi khởi động vì biến `ConnectionStrings__DefaultConnection` có giá trị không bắt đầu bằng `postgresql://`. Đã hướng dẫn sửa biến và sửa `Data/PostgresConnection.cs` để chấp nhận chuỗi chép kèm `psql`, dấu nháy, `DATABASE_URL=` (commit `7f225d6`).
- **Chưa xác minh:** Ứng dụng đã chạy thành công trên Render hay chưa; địa chỉ web công khai.

## Bảng tổng hợp

| Giai đoạn | Công việc | Kết quả | Trạng thái | Bằng chứng |
|---|---|---|---|---|
| 1. Khảo sát | Đọc mã, lập hiện trạng, tìm lỗi | 14 lỗi L1–L14 | Đã làm (21/12/2026) | Tài liệu 02 của BA |
| 2. Yêu cầu | Câu hỏi, quy tắc nghiệp vụ | Q1–Q15, BR01–BR60 | Đã làm | Tài liệu 06, 09 của BA |
| 3. Đối tượng | Chốt người dùng | Chỉ chủ nhà trọ | Đã làm | Tài liệu 03 của BA; CR-02, CR-03 |
| 4. Phân tích | Quy trình, thuật ngữ | 9 quy trình | Đã làm | Tài liệu 04 của BA |
| 5. BFD | Phân rã chức năng | 9 phân hệ, 70 chức năng lá | Đã làm, đã chốt | Tài liệu 05, sơ đồ draw.io |
| 6. Use Case | Đặc tả | 16 use case | Lập trong bộ tài liệu này | Tài liệu 05 (bộ này) |
| 7. DFD | Luồng dữ liệu | Ngữ cảnh, mức 0, 1, 2 | Đã làm | Tài liệu 10 của BA |
| 8. CSDL | Code First, migration | 21 bảng, 6 migration PostgreSQL | Đã làm; tài liệu ERD lập trong bộ này | `Migrations/`; tài liệu 07 (bộ này) |
| 9. Kiến trúc | Nhiều lớp, giao dịch | Controller, Service, Repository, UnitOfWork | Có từ đầu, đã bổ sung | Commit `c7d7181`; `Repositories/Implementations/UnitOfWork.cs` |
| 10. Giao diện | Design System, thiết kế lại | Hướng B "Biển số phòng" | Đã làm | `docs/design/` |
| 11–13. Xây dựng | Đợt 0, 1, 2, 2b, 3 | 41 chức năng đủ, 5 một phần | Đã làm phần MVP đến Đợt 3 | Tài liệu 04 (bộ này) |
| 14. Kiểm thử | Kiểm thử tự động đầu cuối | 186/186 đạt | Đã làm; chưa có UAT | Tài liệu 12 (bộ này) |
| 15. Triển khai | Docker, Render, Neon | Dựng image thành công | Đang làm, chưa xác minh chạy | Log Render; commit `7f225d6` |
