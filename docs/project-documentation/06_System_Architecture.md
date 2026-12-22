# 06. Kiến trúc hệ thống

| Mục | Nội dung |
|---|---|
| Mục đích | Mô tả kiến trúc thực tế, cấu trúc thư mục, luồng xử lý của các nghiệp vụ chính và đánh giá kiến trúc |
| Đối tượng đọc | Lập trình viên tiếp quản, người bảo trì |
| Phạm vi | Ứng dụng web `NhaTroManagement` ở commit `7f225d6` |
| Phiên bản tài liệu | 1.2 (cập nhật theo CR-11) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | `Program.cs`, thư mục `Controllers`, `Services`, `Repositories`, `Data`, `Models`, `Views`, `wwwroot`, `Dockerfile` |

Tài liệu liên quan: [07. Cơ sở dữ liệu](07_Database_Documentation.md), [11. Hướng dẫn phát triển](11_Developer_Guide.md), [13. Đánh giá hiện trạng](13_System_Review_and_Technical_Debt.md).

## Mục lục

- [6.1. Kiến trúc tổng thể](#61-kiến-trúc-tổng-thể)
- [6.2. Cấu trúc thư mục](#62-cấu-trúc-thư-mục)
- [6.3. Luồng xử lý thực tế](#63-luồng-xử-lý-thực-tế)
- [6.4. Đánh giá kiến trúc](#64-đánh-giá-kiến-trúc)

## 6.1. Kiến trúc tổng thể

Ứng dụng là một **ASP.NET Core MVC monolith** (một ứng dụng web duy nhất, render HTML phía máy chủ), chia thành các lớp. Không có API riêng, không có ứng dụng frontend tách rời (React, Vue…). JavaScript chỉ dùng cho tiện ích nhỏ trên trang.

```mermaid
flowchart TB
    B[Trình duyệt<br/>HTML, CSS, JS nhỏ] -->|HTTPS| P[Proxy của Render<br/>gắn X-Forwarded-Proto]
    P -->|HTTP, cổng PORT| M
    subgraph APP[Ứng dụng NhaTroManagement - container Docker]
        M[Middleware<br/>Forwarded headers, HTTPS, Routing,<br/>Authentication, Authorization, Static assets] --> F[Bộ lọc toàn cục<br/>AuthorizeFilter, RequirePasswordChangeFilter]
        F --> C[Controllers<br/>14 lớp]
        C -->|ViewModel| V[Razor Views<br/>Layout, Partial]
        C --> S[Services<br/>15 lớp nghiệp vụ]
        S --> R[Repositories<br/>12 lớp + UnitOfWork]
        S --> H[Helpers<br/>PDF, VietQR, DisplayText]
        R --> DB[(ApplicationDbContext<br/>EF Core)]
        SEED[DatabaseSeeder<br/>Migrate + dữ liệu sẵn] --> DB
        DP[DatabaseXmlRepository<br/>khóa Data Protection] --> DB
    end
    DB -->|Npgsql, SSL| PG[(PostgreSQL<br/>Neon)]
```

| Thành phần | Trách nhiệm | Không làm |
|---|---|---|
| Controller (`Controllers/`) | Nhận request, kiểm tra `ModelState`, gọi Service, đặt thông báo `TempData["Success"]` hoặc `TempData["Error"]`, trả View hoặc chuyển hướng (mẫu Post-Redirect-Get) | Không truy cập `DbContext` trực tiếp, không tính tiền |
| ViewModel (`Models/ViewModels/`) | Dữ liệu cho View và dữ liệu form gửi lên; khai báo kiểm tra định dạng bằng thuộc tính (`[Required]`, `[Range]`, `[RegularExpression]`) | Không chứa logic nghiệp vụ |
| Service (`Services/`) | Quy tắc nghiệp vụ, tính toán, kiểm tra trạng thái; trả về bộ giá trị `(bool Success, string? Error)` hoặc `(T? Result, string? Error)` với thông báo tiếng Việt | Không trả HTML |
| Repository (`Repositories/`) | Truy vấn và lưu qua EF Core; quy định dữ liệu kèm theo khi nạp (`Include`) | Không chứa quy tắc nghiệp vụ |
| UnitOfWork (`Repositories/Implementations/UnitOfWork.cs`) | Bọc nhiều thao tác ghi trong một giao dịch database (`InTransactionAsync`) | |
| Entity (`Models/Entities/`) | Lớp ánh xạ bảng; một số phép tính đọc nhỏ gắn với dữ liệu (`Contract.RentPriceFor`, `OccupantCountOn`, `ServiceType.PriceOn`) | |
| `ApplicationDbContext` (`Data/`) | Khai báo bảng, index, khóa ngoại | |
| `DatabaseSeeder` (`Data/`) | Chạy migration và tạo dữ liệu bắt buộc mỗi lần khởi động | |
| Helpers (`Helpers/`) | Tạo PDF (QuestPDF), mã VietQR (QRCoder), định dạng hiển thị (`DisplayText`), cookie đăng nhập (`SignInCookie`), chuẩn hóa mã giao dịch | |

### Khởi động ứng dụng (`Program.cs`)

1. Đặt giấy phép QuestPDF Community; cố định văn hóa `vi-VN` cho mọi luồng (số tiền dạng 3.500.000 trên cả Windows và Linux).
2. Đăng ký `ApplicationDbContext` với `UseNpgsql(PostgresConnection.Normalize(...))`: chuỗi kết nối đọc từ `ConnectionStrings:DefaultConnection`, nhận cả dạng `Host=...;` lẫn dạng URL `postgresql://...`.
3. Data Protection lưu khóa vào bảng `DataProtectionKeys` qua `DatabaseXmlRepository`, tên ứng dụng `NhaTroManagement`.
4. MVC với hai bộ lọc toàn cục: `AuthorizeFilter` (mọi trang cần đăng nhập) và `RequirePasswordChangeFilter` (đang dùng mật khẩu ban đầu thì chỉ vào được trang đổi mật khẩu).
5. Cookie Authentication: trang đăng nhập `/Account/Login`, hết hạn sau 8 giờ, mỗi request kiểm tra `SecurityStamp` (`SignInCookie.ValidateAsync`) để đăng xuất các máy khác khi đổi mật khẩu.
6. Đăng ký 28 cặp interface và lớp, tất cả `Scoped` (một thể hiện mỗi request).
7. `DatabaseSeeder.Run`: `Migrate()`, tạo tài khoản chủ trọ, cơ sở, 3 dịch vụ mặc định nếu chưa có.
8. Pipeline: ngoài Development thì `UseExceptionHandler("/Home/Error")` và `UseHsts()`; rồi `UseHttpsRedirection`, `UseRouting`, `UseAuthentication`, `UseAuthorization`, `MapStaticAssets`; tuyến mặc định `{controller=Dashboard}/{action=Index}/{id?}`.

Middleware forwarded headers không khai báo trong `Program.cs`; nó được ASP.NET Core bật tự động nhờ biến môi trường `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` đặt trong `Dockerfile`, để ứng dụng biết request gốc là HTTPS khi đứng sau proxy của Render.

### Luồng request chung

```mermaid
sequenceDiagram
    participant U as Trình duyệt
    participant MW as Middleware + bộ lọc
    participant C as Controller
    participant S as Service
    participant R as Repository
    participant D as DbContext / PostgreSQL
    U->>MW: POST form (có mã chống giả mạo)
    MW->>MW: Kiểm cookie, SecurityStamp, MustChangePassword
    MW->>C: Gọi action, ModelState đã kiểm thuộc tính
    alt ModelState sai
        C-->>U: Trả lại View kèm lỗi từng ô
    else Hợp lệ
        C->>S: Gọi nghiệp vụ
        S->>R: Đọc dữ liệu liên quan
        R->>D: SELECT (Include)
        S->>S: Kiểm quy tắc nghiệp vụ
        alt Vi phạm
            S-->>C: (false, "thông báo")
            C-->>U: View với lỗi chung hoặc chuyển hướng kèm TempData["Error"]
        else Đạt
            S->>R: Ghi (trong InTransactionAsync nếu nhiều bước)
            R->>D: INSERT/UPDATE, COMMIT
            S-->>C: (true, null)
            C-->>U: 302 chuyển tới trang chi tiết, TempData["Success"]
        end
    end
```

Thông báo `TempData` được `Views/Shared/_Alerts.cshtml` hiển thị ở trang đích.

## 6.2. Cấu trúc thư mục

| Thư mục | Chức năng | Loại tệp, quy tắc đặt tên | Khi nào thêm tệp | Phụ thuộc |
|---|---|---|---|---|
| `Controllers/` | Điều phối request | `{Tên}Controller.cs`, tên số ít theo nghiệp vụ (`ContractController`, `ServiceController`) | Thêm nhóm màn hình mới | Interface trong `Services/Interfaces` |
| `Models/Entities/` | Bảng dữ liệu, enum trạng thái | Một lớp mỗi tệp, tên số ít; enum đặt cạnh lớp dùng nó hoặc tệp riêng | Thêm bảng | Không |
| `Models/ViewModels/` | Dữ liệu màn hình, form | `{Màn hình}ViewModel`, form gửi lên `{Việc}Input`; nhiều lớp cùng nhóm có thể chung tệp (`OperationViewModels.cs`, `ServiceViewModels.cs`) | Thêm màn hình, form | Entities |
| `Services/Interfaces`, `Services/Implementations` | Nghiệp vụ | `I{Tên}Service` và `{Tên}Service`; method bất đồng bộ có hậu tố `Async` | Thêm nhóm nghiệp vụ | Repository, Helpers |
| `Repositories/Interfaces`, `Repositories/Implementations` | Truy cập dữ liệu | `I{Tên}Repository` và `{Tên}Repository` | Thêm bảng cần truy vấn riêng | `ApplicationDbContext` |
| `Data/` | `ApplicationDbContext`, `DatabaseSeeder`, chuỗi kết nối, kho khóa Data Protection | | Hiếm khi | EF Core, Npgsql |
| `Migrations/` | Migration EF Core sinh tự động | `{yyyyMMddHHmmss}_{TenThayDoi}.cs`, `.Designer.cs`, `ApplicationDbContextModelSnapshot.cs` | Mỗi lần đổi cấu trúc bảng (tài liệu 11 mục 11.4) | |
| `Helpers/` | Tiện ích dùng chung | Lớp tĩnh hoặc bộ lọc | Logic dùng ở nhiều nơi không thuộc riêng nghiệp vụ nào | QuestPDF, QRCoder |
| `Views/{Controller}/` | Razor View | Tên action (`Index`, `Details`, `Edit`); partial bắt đầu bằng `_` | Thêm action có giao diện | ViewModel |
| `Views/Shared/` | `_Layout.cshtml` (khung, menu, thanh trên), `_Icons.cshtml` (logo, biểu tượng), `_Alerts.cshtml`, `_ValidationScriptsPartial.cshtml`, `Error.cshtml` | | Thành phần dùng chung nhiều trang | |
| `Views/_ViewImports.cshtml` | Namespace và `using static DisplayText` chung cho mọi View | | | |
| `wwwroot/css/` | Design System: `tokens.css` (biến màu, chữ, khoảng cách), `components.css` (nút, form, bảng, nhãn), `layout.css` (khung, menu), `dashboard.css`, `billing.css` (trang riêng) | | Chỉ thêm tệp khi có nhóm trang có kiểu riêng; ưu tiên dùng lớp sẵn có | |
| `wwwroot/js/site.js` | Hộp hỏi lại (`data-confirm`), khóa nút khi đang gửi, lọc bảng (`data-filter`), hàm định dạng tiền `NhaTro.money` | | Tiện ích dùng nhiều trang; script riêng một trang đặt trong `@section Scripts` của View đó | |
| `wwwroot/lib/` | Bootstrap, jQuery, jQuery Validation (chép sẵn, không dùng npm) | | Không thêm thư viện khi chưa thống nhất | |
| `wwwroot/fonts/barlow/` | Phông chữ kèm giấy phép | | | |
| `Properties/` | `launchSettings.json` cho Visual Studio | | | |
| `Validators/` | Khai báo trong `.csproj` nhưng **trống** | | Chưa dùng | |
| `docs/` | Tài liệu (không đưa vào image Docker, xem `.dockerignore`) | | | |

## 6.3. Luồng xử lý thực tế

### 6.3.1. Lập hợp đồng

| Bước | Thành phần | Chi tiết |
|---|---|---|
| 1 | `Views/Contract/Create.cshtml` | Form chọn phòng, người đứng tên, ngày, giá; mức cọc, tạm ứng điền sẵn |
| 2 | `ContractController.Create(ContractCreateViewModel model)` [POST] | Kiểm `ModelState`; gọi Service |
| 3 | `ContractService.CreateAsync(input)` | `_roomRepository.GetByIdAsync`, kiểm phòng trống và `_contractRepository.GetActiveByRoomIdAsync` trống; `_tenantRepository.GetByIdAsync`, kiểm CCCD và điện thoại; kiểm ngày; tạo `Contract`; với mỗi dịch vụ `AutoAddToNewContracts` từ `_serviceTypeRepository.GetAllAsync(room.PropertyId)` thêm `ServiceRegistration` |
| 4 | `IUnitOfWork.InTransactionAsync` | Trong một giao dịch: `_contractRepository.AddAsync(contract)`, `_roomRepository.UpdateStatusAsync(room.Id, RoomStatus.DangThue)` |
| 5 | Database | INSERT `Contracts`, `ServiceRegistrations`; UPDATE `Rooms`. Index `IX_Contracts_RoomId_Active` chặn hai hợp đồng hiệu lực cùng phòng ngay cả khi hai request đến cùng lúc |
| 6 | Response | `TempData["Success"]`, chuyển tới `Contract/Details/{id}` |

### 6.3.2. Lập hóa đơn định kỳ

| Bước | Thành phần | Chi tiết |
|---|---|---|
| 1 | `InvoiceController.Preview(period)` → `InvoiceService.PreparePreviewAsync(period)` | Với mỗi hợp đồng hiệu lực: bỏ qua nếu đã có hóa đơn kỳ đó (`_invoiceRepository.GetByContractAndPeriodAsync`), đánh dấu thiếu nếu chưa có chỉ số (`_meterReadingRepository.GetByContractAndPeriodAsync`); nếu đủ thì `CalculateInvoiceAmounts`, cộng sửa chữa khách chịu (`_repairRepository.GetUnbilledTenantChargesAsync`), tính nợ kỳ trước (`_invoiceRepository.GetUnpaidByContractIdAsync`) |
| 2 | `CalculateInvoiceAmounts` | Ngày chốt = `meterReading.RecordedAt.Date`. Điện: số dùng × `ServiceType.PriceOn(ngày chốt)`. Nước: như điện, hoặc số người ở (`Contract.OccupantCountOn`) × đơn giá nếu `ServiceType.IsMeteredOn(ngày chốt)` là false (CR-09). Dịch vụ: mỗi `ServiceRegistration` còn hiệu lực ngày chốt, số lượng theo cách tính (`OccupantCountOn` với theo người). Tiền phòng: `contract.RentPriceFor(tháng)`. Trừ tạm ứng nếu `NotRenewing` |
| 3 | `Views/Invoice/Preview.cshtml` | Bảng xem trước; ô Phí khác, Giảm trừ |
| 4 | `InvoiceController.Confirm(model)` [POST] | Chỉ lấy Phí khác, Giảm trừ từ form (`InvoiceAdjustmentInput`) |
| 5 | `InvoiceService.ConfirmBatchAsync(period, adjustments)` | Gọi lại `PreparePreviewAsync` (không tin số liệu từ trình duyệt). Với mỗi dòng đủ điều kiện, trong **một giao dịch riêng**: `_invoiceRepository.AddAsync`, sinh `InvoiceCode` rồi `UpdateAsync`; thêm dòng trừ tạm ứng vào sổ, `_contractRepository.UpdateAsync` |
| 6 | Database | INSERT `Invoices`, `InvoiceDetails` (đơn giá chép vào dòng; dòng sửa chữa mang `RepairId` nên lần sửa không bị tính lại ở kỳ sau), `HeldMoneyEntries` |
| 7 | Response | `TempData["Success"] = "Đã lập n hóa đơn …"`, chuyển tới `Invoice/Index?period=…` |

Lưu ý: mỗi hóa đơn một giao dịch, nên nếu lỗi giữa chừng thì các hóa đơn đã lập trước đó vẫn được giữ; lập lại sẽ chỉ lập các hóa đơn còn thiếu.

### 6.3.3. Ghi nhận thanh toán

| Bước | Thành phần | Chi tiết |
|---|---|---|
| 1 | `Views/Invoice/Details.cshtml` | Form `#thu-tien-form` gửi tới `Payment/Create`; ảnh QR tải từ `InvoiceController.QrImage` (`VietQrHelper.BuildPayload`, `GeneratePng`) |
| 2 | `PaymentController.Create(PaymentInput input)` [POST] | Gọi Service; đặt `TempData`; luôn chuyển về `Invoice/Details/{InvoiceId}` |
| 3 | `PaymentService.RecordPaymentAsync(input)` | Kiểm số tiền > 0; `_invoiceRepository.GetByIdAsync`; chặn hóa đơn đã hủy; không vượt `TotalAmount − PaidAmount`; ngày không ở tương lai; chuyển khoản phải có mã, chuẩn hóa bằng `TransactionCode.Normalize`, kiểm trùng `_paymentRepository.TransactionCodeExistsAsync` (cả mã đã dùng cho tiền cọc); cộng `PaidAmount`, `SetStatus` |
| 4 | `IUnitOfWork.InTransactionAsync` | `_paymentRepository.AddAsync(payment)`, `_invoiceRepository.UpdateAsync(invoice)` |
| 5 | Database | INSERT `Payments`, UPDATE `Invoices`. Index `IX_Payments_TransactionCode` chặn mã trùng ở mức database |
| 6 | Response | Trang hóa đơn với thông báo; QR tự cập nhật số tiền còn thiếu |

### 6.3.4. Ghi chỉ số (số cũ nối theo phòng)

`MeterReadingController.Index` [POST] → `MeterReadingService.SaveBatchAsync(model)`: với mỗi dòng có số mới, nạp lại hợp đồng, bỏ qua nếu đã ghi kỳ này, lấy số cũ bằng `_meterReadingRepository.GetLatestBeforeAsync(contract.RoomId, period, contract.Id)` (lần ghi gần nhất của **phòng** có kỳ nhỏ hơn, hoặc cùng kỳ nhưng của hợp đồng khác), kiểm số mới không nhỏ hơn số cũ, rồi `AddAsync`. Số cũ gửi từ trình duyệt bị bỏ qua, trừ lần ghi đầu tiên của phòng.

## 6.4. Đánh giá kiến trúc

### Ưu điểm

- Phân lớp rõ: Controller mỏng, nghiệp vụ tập trung ở Service, có interface nên thay thế, kiểm thử được.
- Quy tắc tiền quan trọng được bảo vệ hai lớp: Service kiểm tra và index duy nhất trong database (hợp đồng hiệu lực mỗi phòng, hóa đơn mỗi kỳ, mã giao dịch).
- Máy chủ luôn tính lại số tiền, không tin dữ liệu gửi từ trình duyệt.
- Các thao tác ghi nhiều bảng dùng giao dịch.
- Chạy được không cần bước thủ công: tự migration, tự tạo dữ liệu, khóa đăng nhập lưu trong database.
- Giao diện dùng chung Layout, Partial, Design System; không có framework frontend nặng.

### Hạn chế và nợ kỹ thuật

Mã vấn đề dùng chung với [tài liệu 13](13_System_Review_and_Technical_Debt.md).

| Mã | Mức | Vấn đề | Bằng chứng | Tác động | Đề xuất |
|---|---|---|---|---|---|
| TD-09 | Medium | Nhiều màn hình nạp **toàn bộ** hợp đồng kèm mọi dữ liệu liên quan rồi lọc trong bộ nhớ; lập hóa đơn truy vấn từng hợp đồng trong vòng lặp | `ContractRepository.WithDetails` + `GetAllAsync` được gọi ở `InvoiceService`, `DashboardService`, `RoomService`, `TenantService`, `ServiceTypeService`, `MeterReadingService`; `ServiceTypeService.EndRegistrationAsync` nạp mọi hợp đồng để tìm một đăng ký | Ổn với vài chục phòng; chậm dần khi dữ liệu nhiều năm | Thêm truy vấn có điều kiện ở Repository (theo trạng thái, theo kỳ), `AsNoTracking` cho trang chỉ đọc |
| TD-06 | Medium | Không có kiểm thử tự động trong kho mã | Không có dự án test; kịch bản đầu cuối nằm ngoài kho (tài liệu 12) | Sửa mã dễ làm hỏng nghiệp vụ tiền mà không biết | Đưa kịch bản kiểm thử vào kho; thêm kiểm thử đơn vị cho `InvoiceService`, `MeterReadingService` |
| TD-15 | Low | Logic phụ thuộc giờ hệ thống: 38 chỗ dùng `DateTime.Now` và 57 chỗ dùng `DateTime.Today` trực tiếp | Tìm `DateTime.Now`, `DateTime.Today` trong mã | Khó kiểm thử theo ngày; sai múi giờ nếu máy chủ không đặt `TZ` | Dùng `TimeProvider` của .NET khi cần kiểm thử theo ngày |
| TD-11 | Low | Không có log nghiệp vụ và nhật ký thao tác | Không có `ILogger` trong mã nghiệp vụ | Khó điều tra khi có sai lệch số liệu | Log ở các thao tác tiền; nhật ký thao tác thuộc 1.3 (GĐ2) |
| TD-13 | Low | Cảnh báo MVC1004 khi build: tham số `[Bind(Prefix = "Result")] RepairResultInput input` có thuộc tính tên `Result` | Log build trên Render; `RepairController.Result` | Hiện chạy đúng (12 trường hợp kiểm thử sửa chữa đạt: TC-069..077, TC-137, TC-138, TC-154), nhưng dễ gây gắn sai dữ liệu nếu đổi form | Đổi tên thuộc tính thành `WorkDone` hoặc đổi tiền tố |
| TD-14 | Low | Tên chưa thống nhất: thư mục `Views/DashBoard` so với `DashboardController`; tệp `IRoomReposity.cs`; enum `InvoiceItemType` nằm trong `InvoiceStatus.cs`; `ContractRenewalStatus.Renewed` khai báo nhưng không dùng; thư mục `Validators/` trống; chú thích có ký tự 🆕 | Cây thư mục | Khó tìm tệp | Đổi tên khi có dịp sửa các tệp đó |
| TD-10 | Low | Khóa ngoại `Contracts` → `Rooms`, `Tenants` là Cascade | Tài liệu 07, DB-01 | Xóa tay trong database có thể mất hợp đồng | Cấu hình Restrict |

**Mức độ liên kết:** Service phụ thuộc nhiều Repository (ví dụ `InvoiceService` dùng 7 repository và `IUnitOfWork`); chấp nhận được ở quy mô hiện tại. View phụ thuộc trực tiếp vào lớp Entity qua ViewModel (ví dụ `ContractDetailsViewModel` chứa `Contract`), nên đổi Entity có thể ảnh hưởng View.

**Khả năng bảo trì:** tốt nhờ chú thích tiếng Việt kèm mã quy tắc (BRxx) ngay trong mã, tên method rõ nghĩa, thông báo lỗi tập trung ở Service.

**Khả năng mở rộng:** thêm chức năng theo cùng khuôn (Entity, Repository, Service, Controller, View) dễ dàng (tài liệu 11). Nhiều cơ sở đã có nền dữ liệu (`PropertyId`). Thêm vai trò người dùng sẽ cần thay bộ lọc phân quyền toàn cục.
