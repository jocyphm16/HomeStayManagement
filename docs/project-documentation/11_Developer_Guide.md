# 11. Hướng dẫn dành cho lập trình viên

| Mục | Nội dung |
|---|---|
| Mục đích | Giúp lập trình viên mới đọc hiểu mã nguồn, thêm hoặc sửa chức năng mà không phá nghiệp vụ đang có |
| Đối tượng đọc | Lập trình viên C#/ASP.NET Core |
| Phạm vi | Mã nguồn tại commit 7f225d6 (22/12/2026). Quy ước được rút ra từ chính mã nguồn; mục nào là **đề xuất** thì ghi rõ |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |

Tài liệu liên quan: [06. Kiến trúc](06_System_Architecture.md), [07. Cơ sở dữ liệu](07_Database_Documentation.md), [08. Cài đặt](08_Installation_and_Setup.md), [12. Kiểm thử](12_Testing_Documentation.md), `docs/design/DESIGN_SYSTEM.md`, `docs/business-analysis/06_Business_Rules.md` (mã BR).

## Mục lục

- [11.1. Cấu trúc mã nguồn](#111-cấu-trúc-mã-nguồn)
- [11.2. Quy ước đặt tên và viết mã](#112-quy-ước-đặt-tên-và-viết-mã)
- [11.3. Thêm một chức năng mới (ví dụ thật: Sửa chữa)](#113-thêm-một-chức-năng-mới-ví-dụ-thật-sửa-chữa)
- [11.4. Sửa chức năng hiện có và phân tích ảnh hưởng](#114-sửa-chức-năng-hiện-có-và-phân-tích-ảnh-hưởng)
- [11.5. Thay đổi cơ sở dữ liệu](#115-thay-đổi-cơ-sở-dữ-liệu)
- [11.6. Thay đổi giao diện](#116-thay-đổi-giao-diện)
- [11.7. Quản lý mã nguồn với Git](#117-quản-lý-mã-nguồn-với-git)
- [11.8. Danh sách kiểm tra trước khi giao](#118-danh-sách-kiểm-tra-trước-khi-giao)

## 11.1. Cấu trúc mã nguồn

```
NhaTroManagement/
├── Program.cs                 Cấu hình DI, cookie, văn hóa vi-VN, pipeline, gọi DatabaseSeeder
├── Controllers/               14 controller, mỗi phân hệ một controller
├── Services/
│   ├── Interfaces/            Hợp đồng dịch vụ (IOperationServices.cs gom Asset, Handover, Repair)
│   └── Implementations/       15 service: toàn bộ quy tắc nghiệp vụ
├── Repositories/
│   ├── Interfaces/            12 repository + IUnitOfWork
│   └── Implementations/       Truy vấn EF Core, UnitOfWork (giao dịch)
├── Data/
│   ├── ApplicationDbContext.cs   Ánh xạ bảng, khóa, chỉ mục
│   ├── DatabaseSeeder.cs         Migrate + dữ liệu bắt buộc khi khởi động
│   ├── DatabaseXmlRepository.cs  Lưu khóa DataProtection vào database
│   └── PostgresConnection.cs     Đọc chuỗi kết nối dạng URL hoặc key=value
├── Models/
│   ├── Entities/              21 thực thể + enum
│   └── ViewModels/            Dữ liệu cho view và form (lớp *Input)
├── Helpers/                   PDF (QuestPDF), QR VietQR, DisplayText, SignInCookie, TransactionCode
├── Views/                     Razor, mỗi controller một thư mục; Shared/_Layout, _Alerts
├── wwwroot/css/               tokens.css, layout.css, components.css, billing.css, dashboard.css
├── wwwroot/js/site.js         Hộp hỏi lại, lọc bảng, NhaTro.money
├── Migrations/                6 migration PostgreSQL
├── docs/                      business-analysis, design, HUONG_DAN_DEPLOY.md, project-documentation
└── Dockerfile
```

Luồng một yêu cầu: **Controller** nhận form, kiểm `ModelState` → gọi **Service** → Service đọc, ghi qua **Repository**, gói nhiều lần ghi trong `IUnitOfWork.InTransactionAsync` → Controller đặt `TempData` rồi chuyển hướng. Controller không gọi `ApplicationDbContext` trực tiếp.

## 11.2. Quy ước đặt tên và viết mã

Các quy ước dưới đây **đang được dùng** trong mã nguồn.

| Chủ đề | Quy ước | Ví dụ trong mã |
|---|---|---|
| Phương thức bất đồng bộ | Hậu tố `Async` | `CreateAsync`, `SaveResultAsync` |
| Kết quả nghiệp vụ | Trả tuple, không ném ngoại lệ cho lỗi người dùng | `Task<(bool Success, string? Error)>`, `Task<(int? RepairId, string? Error)>` |
| Thông báo lỗi | Tiếng Việt có dấu, nói rõ cách sửa | "Đã lập hóa đơn tháng … theo chỉ số này. Hủy hóa đơn đó trước rồi sửa" |
| Mẫu POST | Post/Redirect/Get; thông báo qua `TempData["Success"]`, `TempData["Error"]`, `TempData["Errors"]` (danh sách) | `RepairController.Assign` |
| Form | Lớp `{Tên}Input` hoặc `{Tên}ViewModel` trong `Models/ViewModels`, chú thích `[Display(Name = "...")]` và thông báo kiểm tra tiếng Việt | `RepairInput`, `RepairResultInput` |
| Form con | `[Bind(Prefix = "...")]` khi một trang có nhiều form | `Assign(int id, [Bind(Prefix = "Assign")] RepairAssignInput input)` |
| Chống giả mạo | Mọi `[HttpPost]` có `[ValidateAntiForgeryToken]` | Đã kiểm đủ ở 14 controller |
| Đăng nhập | Mặc định mọi trang cần đăng nhập (bộ lọc toàn cục); trang công khai đánh dấu `[AllowAnonymous]` | `AccountController.Login` |
| Chú thích | Tiếng Việt, ghi mã chức năng BFD hoặc mã BR | `// Sửa chữa (8.1) và lịch sử bảo trì (8.2)` |
| Hiển thị enum | Qua `Helpers/DisplayText.cs`, không viết chữ trong view | |
| Tiền | `decimal`, hiển thị `N0` theo vi-VN + "đ"; trong JS dùng `NhaTro.money(value)` | |
| Thời gian | `DateTime` không múi giờ, giờ Việt Nam (đặt `TZ` trên máy chủ) | Xem TD-15 |
| DI | `AddScoped` cho mọi repository, service (28 đăng ký trong `Program.cs`) | |

**Không nhất quán đã biết** (không tự sửa khi viết tài liệu, ghi ở TD-14): thư mục `Views/DashBoard` so với `DashboardController`; tệp `IRoomReposity.cs` chứa `IRoomRepository`; enum `InvoiceItemType` nằm trong `InvoiceStatus.cs`; giá trị `ContractRenewalStatus.Renewed` không được dùng; thư mục `Validators` khai báo trong `.csproj` nhưng rỗng; một số chú thích còn ký hiệu 🆕 ở các tệp hóa đơn.

## 11.3. Thêm một chức năng mới (ví dụ thật: Sửa chữa)

Chức năng Sửa chữa (mã 8.1, 8.2; yêu cầu CR-08) được thêm ngày 22/12/2026 theo đúng các bước dưới đây. Dùng nó làm mẫu.

| Bước | Việc | Tệp trong ví dụ Sửa chữa |
|---|---|---|
| 1 | Ghi yêu cầu, mã chức năng, quy tắc vào tài liệu BA và nhật ký thay đổi | `docs/business-analysis/00_Change_Log.md` (CR-08), `05_…`, `06_Business_Rules.md` |
| 2 | Thực thể + enum | `Models/Entities/Repair.cs` (`RepairKind`, `RepairStatus`, `RepairPayer`) |
| 3 | Cấu hình bảng: khóa ngoại `Restrict`, chỉ mục, độ dài | `ApplicationDbContext.OnModelCreating`, `DbSet<Repair> Repairs` |
| 4 | Migration | `Add-Migration AddAssetsHandoversRepairsPayments` |
| 5 | Repository: interface + cài đặt, chỉ truy vấn | `IRepairRepository`, `RepairRepository` (`GetUnbilledTenantChargesAsync`, `IsBilledAsync`) |
| 6 | Service: quy tắc nghiệp vụ, trả tuple, ghi trong giao dịch | `IRepairService` (trong `IOperationServices.cs`), `RepairService` |
| 7 | Đăng ký DI | `Program.cs`: `AddScoped<IRepairRepository, RepairRepository>()`, `AddScoped<IRepairService, RepairService>()` |
| 8 | ViewModel/Input có `Display`, kiểm tra | `RepairInput`, `RepairAssignInput`, `RepairResultInput`, `RepairDetailsViewModel` |
| 9 | Controller mỏng: kiểm `ModelState`, gọi service, `TempData`, chuyển hướng | `RepairController` |
| 10 | View theo Design System | `Views/Repair/Index`, `Details`, `Create`, `_Table`, `_ResultFields` |
| 11 | Nối vào chỗ dùng: menu, trang phòng, hóa đơn | `_Layout.cshtml` (menu Sửa chữa); `InvoiceService.PreparePreviewAsync` lấy chi phí khách chịu |
| 12 | Kiểm thử luồng chính và lỗi | Kịch bản trong lần chạy kiểm thử ngày 22/12/2026 (tài liệu 12) |
| 13 | Cập nhật tài liệu: trạng thái chức năng, RTM | Tài liệu 04, 15 |

Mẫu controller rút từ `RepairController.Cancel`:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Cancel(int id, string? reason)
{
    var (success, error) = await _repairService.CancelAsync(id, reason);
    if (success) TempData["Success"] = "Đã hủy việc sửa chữa.";
    else TempData["Error"] = error;
    return RedirectToAction(nameof(Details), new { id });
}
```

Mẫu ghi nhiều bảng trong một giao dịch: `await _unitOfWork.InTransactionAsync(async () => { … })`. `UnitOfWork` mở transaction, chạy công việc, commit; lỗi giữa chừng thì không ghi gì.

## 11.4. Sửa chức năng hiện có và phân tích ảnh hưởng

Trước khi sửa: tìm mã BFD và mã BR liên quan (tài liệu 15), đọc service tương ứng, tìm mọi nơi gọi (`Find All References`).

| Thay đổi | Ảnh hưởng tới | Cần kiểm tra lại |
|---|---|---|
| Cách tính **giá thuê** (đổi giá giữa hạn, gia hạn) | `ContractService` (Renew, Terms, bảng `ContractChanges`), `InvoiceService.CalculateInvoiceAmounts`, bản in hợp đồng, Dashboard | Giá áp dụng theo tháng bắt đầu vào hoặc sau ngày hiệu lực; hóa đơn cũ không đổi |
| **Chỉ số điện nước** | `MeterReadingService` (ghi, sửa, `MeterReadingAdjustments`), `InvoiceService` (preview, confirm), biên bản bàn giao (chỉ số lúc giao), trang phòng | Số cũ lấy từ lần ghi trước **của phòng**; không sửa khi đã lập hóa đơn; nước tính theo người thì không ghi số nước |
| **Cách tính nước** (CR-09) | `ServiceType.ChargeTypeOn`, `IsMeteredOn`; `ServiceTypeService.AddPriceAsync`; `MeterReadingService`, `InvoiceService.CalculateInvoiceAmounts`, `HandoverService`, `RoomService`; view Dịch vụ, Điện nước, Hóa đơn, Biên bản, Phòng, Hợp đồng; PDF hóa đơn, biên bản | Cách tính lấy theo ngày ghi chỉ số; hóa đơn cũ giữ nguyên; dòng nước theo người không có số cũ, số mới |
| **Đơn giá dịch vụ** | `ServiceTypeService`, `ServicePrices`, `InvoiceService` (giá theo ngày ghi chỉ số) | Không đổi hóa đơn đã lập; giá tương lai xóa được |
| **Tính hóa đơn** | `InvoiceService.PreparePreviewAsync`, `ConfirmBatchAsync`, `InvoicePdfGenerator`, `VietQrHelper`, Dashboard, Công nợ | Tạm ứng trừ dần (khách không gia hạn), sửa chữa khách chịu, phí khác, giảm trừ (TD-04) |
| **Thanh toán** | `PaymentService`, trạng thái hóa đơn, `TransactionCode` (chuẩn hóa mã giao dịch), Công nợ, Dashboard | Không vượt số còn thiếu; mã giao dịch không trùng; hủy thì tính lại |
| **Trạng thái hợp đồng** | `ContractService` (tạo, gia hạn, không gia hạn, trả phòng), phòng, dịch vụ đăng ký, người ở cùng, tiền cọc | Một phòng một hợp đồng hiệu lực; trả phòng đưa phòng về Trống |
| **Trạng thái phòng** | `RoomService`, `ContractService`, Dashboard, ghi chỉ số, lập hợp đồng | "Đang thuê" chỉ do hợp đồng đặt |
| **Tài khoản, đăng nhập** | `AuthService`, `SignInCookie` (bộ lọc đổi mật khẩu, SecurityStamp), `DatabaseSeeder` | Khóa sau 5 lần; đổi mật khẩu đăng xuất phiên khác |

## 11.5. Thay đổi cơ sở dữ liệu

1. Sửa thực thể và `ApplicationDbContext` (khóa ngoại để `Restrict` trừ khi chắc chắn cần xóa dây chuyền; xem DB-01 về hai khóa ngoại `Cascade` sẵn có).
2. Trong **Package Manager Console**: `Add-Migration TenThayDoi` (dòng lệnh: `dotnet ef migrations add TenThayDoi`, cần công cụ `dotnet-ef`).
3. Đọc lại tệp migration sinh ra. Nếu có dữ liệu cũ cần chuyển, viết `migrationBuilder.Sql(...)` như các migration hiện có (tài liệu 07 mục 7.1).
4. Không cần `Update-Database`: ứng dụng tự chạy `Database.Migrate()` khi khởi động, cả trên máy lẫn trên Render.
5. Chạy thử trên **bản sao** dữ liệu thật (tài liệu 10 mục 10.3) trước khi deploy.

Thao tác nguy hiểm, cần sao lưu và cân nhắc kỹ:

| Thao tác | Rủi ro |
|---|---|
| Xóa cột, xóa bảng, đổi tên cột (EF có thể sinh xóa + thêm) | ⚠ Mất dữ liệu cột đó |
| Đổi kiểu dữ liệu (ví dụ `numeric` sang `integer`) | ⚠ Mất phần lẻ, lỗi khi dữ liệu không đổi được |
| Thêm cột bắt buộc không có giá trị mặc định | Migration lỗi khi bảng đã có dòng |
| Thêm ràng buộc duy nhất | Migration lỗi nếu dữ liệu cũ đang trùng |
| `Remove-Migration` sau khi đã deploy | Lịch sử migration lệch với database thật |

Ứng dụng không tự hạ cấp migration. Quay lại bản cũ sau khi migration đã chạy: khôi phục bản sao lưu (tài liệu 10 mục 10.7).

## 11.6. Thay đổi giao diện

- Theo `docs/design/DESIGN_SYSTEM.md` ("Biển số phòng 2.0", bản 2 từ CR-11): màu, chữ Be Vietnam Pro, khoảng cách, bo góc lấy từ biến trong `wwwroot/css/tokens.css` (ví dụ `--enamel`, `--ink`, `--danger`, `--radius-panel`), không viết mã màu trực tiếp.
- Biểu tượng: thêm `<symbol>` lấy từ Lucide vào `Views/Shared/_Icons.cshtml`, gọi bằng `<svg class="icon"><use href="#i-tên"></use></svg>`. Thêm mục menu: sửa danh sách nhóm ở đầu `_Layout.cshtml`. Kiến trúc frontend và các bước kiểm tra: `docs/design/FRONTEND_ARCHITECTURE.md`.
- Thành phần có sẵn trong `components.css`: nút, ô nhập, bảng, nhãn trạng thái, thông báo, danh sách tên–giá trị, thẻ chọn, thao tác ít dùng, dòng đã hủy, hộp hỏi lại.
- Bảng nhiều cột thêm `table-stack` để thành dạng thẻ trên điện thoại; bảng rộng bọc `table-scroll`.
- Form làm việc không quay lại được: khai báo `data-confirm` (câu hỏi), `data-confirm-text` (hậu quả), `data-confirm-button` (chữ trên nút); `site.js` hiện hộp hỏi lại.
- Ô tìm kiếm lọc bảng: `<input data-filter="#id-bang">`.
- Thông báo dùng `_Alerts.cshtml` (đã có trong layout), không tự viết khối alert.
- Mục 11 của DESIGN_SYSTEM.md mô tả tệp và cách thêm trang mới; mục 9 về trợ năng (tương phản, nhãn ô nhập, focus).
- Sau khi sửa, xem ở khổ 1280 px và 390 px; ảnh mẫu ở `assets/screenshots/`.

## 11.7. Quản lý mã nguồn với Git

### Hiện trạng (có bằng chứng trong lịch sử Git)

| Commit | Ngày | Nội dung |
|---|---|---|
| `0832328`, `c7d7181` | 15/09/2026 | Mã gốc, bản SQL Server |
| `63fc517` | 22/12/2026 | Bỏ `appsettings.Development.json` khỏi kho |
| `6c73ee0` | 22/12/2026 | Toàn bộ thay đổi Đợt 0 đến Đợt 3 và CR-08 trong **một** commit |
| `7f225d6` | 22/12/2026 | "Doc chuoi ket noi linh hoat hon" (sửa `PostgresConnection.cs`) |

Chỉ có nhánh `main`, không có tag phiên bản. Người phát triển commit và push từ Visual Studio. Các thay đổi chi tiết theo đợt được ghi ở `docs/business-analysis/00_Change_Log.md`, không ở lịch sử Git (TD-19).

### Đề xuất (chưa áp dụng)

- Mỗi đợt hoặc mỗi yêu cầu thay đổi một nhánh `feature/…`, gộp vào `main` khi đã kiểm thử.
- Commit nhỏ, mỗi commit một việc; thông điệp tiếng Việt có dấu, có mã (ví dụ `CR-09: …`, `TD-04: …`).
- Gắn tag khi deploy (ví dụ `v1.0.0`) để dễ quay lại; ghi thay đổi tương ứng vào nhật ký.
- Không bao giờ đưa lên kho: `appsettings.Development.json`, `.env`, tệp sao lưu `.dump`, User Secrets.

## 11.8. Danh sách kiểm tra trước khi giao

- [ ] Build không có cảnh báo mới.
- [ ] Mọi `[HttpPost]` mới có `[ValidateAntiForgeryToken]`.
- [ ] Quy tắc nghiệp vụ nằm trong service, có chú thích mã BR.
- [ ] Thông báo lỗi tiếng Việt, nói cách sửa.
- [ ] Ghi nhiều bảng thì dùng `InTransactionAsync`.
- [ ] Migration đã đọc lại, thử trên bản sao dữ liệu.
- [ ] Giao diện theo Design System, xem trên điện thoại.
- [ ] Chạy lại kịch bản kiểm thử liên quan (tài liệu 12).
- [ ] Cập nhật tài liệu 00 (nhật ký), 04, 15.
