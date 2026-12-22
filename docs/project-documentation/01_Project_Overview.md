# 01. Tổng quan dự án

| Mục | Nội dung |
|---|---|
| Mục đích | Giới thiệu hệ thống, mục tiêu, người dùng, phạm vi đã làm và chưa làm, công nghệ thực tế |
| Đối tượng đọc | Mọi người mới tiếp cận dự án: chủ dự án, BA, lập trình viên, người nghiệm thu |
| Phạm vi | Toàn bộ hệ thống NhaTroManagement ở trạng thái mã nguồn ngày 22/12/2026 |
| Phiên bản tài liệu | 1.2 (cập nhật theo CR-11) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | Mã nguồn nhánh `main` commit `7f225d6` (kho `jocyphm16/HomeStayManagement`); bộ tài liệu BA trong `docs/business-analysis` |

Tài liệu liên quan: [tài liệu 01 của BA](../business-analysis/01_Project_Overview.md) (phạm vi và thuật ngữ đã chốt), [02. Quá trình phát triển](02_Project_Development_History.md), [04. Danh mục chức năng](04_Functional_Decomposition.md), [14. Lộ trình](14_Future_Development_Roadmap.md).

## 1.1. Giới thiệu dự án

**Tên hệ thống:** NhaTroManagement, hệ thống quản lý nhà trọ. Kho mã nguồn trên GitHub mang tên `HomeStayManagement`; tên dự án .NET, namespace và tên tệp `NhaTroManagement.csproj` đều là `NhaTroManagement`.

**Bối cảnh hình thành.** Dự án bắt đầu từ một ứng dụng ASP.NET Core MVC dùng SQL Server, được đưa lên GitHub ngày 15/09/2026 (commit `0832328` và `c7d7181`), với các migration đầu tiên đề ngày 30/08/2026. Bản này đã có phòng, khách, hợp đồng, ghi điện nước, lập hóa đơn, thu tiền, mã QR và PDF. Từ ngày 21/12/2026 dự án được phân tích lại theo phương pháp BA (BFD, DFD, quy tắc nghiệp vụ), phát hiện 14 lỗi nghiệp vụ (L1 đến L14, [tài liệu 02 của BA](../business-analysis/02_Current_System_Analysis.md) mục 5), rồi được sửa và mở rộng theo từng đợt. Chi tiết ở [02. Quá trình phát triển](02_Project_Development_History.md).

**Vấn đề thực tế được giải quyết.** Chủ nhà trọ nhỏ thường ghi chép bằng sổ tay hoặc bảng tính. Các khó khăn cụ thể mà hệ thống nhắm tới, mỗi khó khăn đều có chức năng tương ứng trong mã:

| Khó khăn khi quản lý thủ công | Hệ thống xử lý bằng | Nơi trong mã |
|---|---|---|
| Tính tiền điện nước dễ nhầm số cũ, nhất là khi đổi khách | Số cũ tự nối từ lần ghi gần nhất của phòng, kể cả của khách trước (BR32) | `MeterReadingRepository.GetLatestBeforeAsync` |
| Đổi giá điện, giá thuê làm lẫn hóa đơn cũ và mới | Đơn giá có ngày áp dụng; hóa đơn chép đơn giá lúc lập (BR23, BR31) | `ServiceType.PriceOn`, `Contract.RentPriceFor` |
| Cộng nợ kỳ trước vào hóa đơn mới rồi tính trùng | Mỗi hóa đơn chỉ giữ phát sinh của kỳ; nợ cũ chỉ in kèm (BR40, sửa L1) | `InvoiceService.PreparePreviewAsync` |
| Không nhớ khách đã nộp cọc, tạm ứng bao nhiêu, đã trừ bao nhiêu | Sổ tiền cọc và tạm ứng theo từng hợp đồng | Bảng `HeldMoneyEntries` |
| Chuyển khoản không biết đã ghi chưa, ghi trùng | Bắt nhập mã giao dịch, chặn mã trùng (BR50) | `PaymentService.RecordPaymentAsync` |
| Tranh cãi đồ đạc hỏng mất khi trả phòng | Biên bản nhận và trả phòng so từng món, tính tiền đền | `HandoverService` |
| Quên hợp đồng sắp hết hạn | Nhắc hợp đồng còn từ 30 ngày trở xuống và quá hạn | `DashboardService`, `DisplayText.ExpiryWarningDays` |

**Giá trị mang lại** cho chủ nhà trọ: lập hóa đơn cả loạt cho mọi phòng trong một lần, gửi phiếu PDF và mã QR có sẵn số tiền, biết ngay ai còn nợ bao nhiêu và trễ bao lâu, giữ lịch sử hợp đồng, chỉ số, sửa chữa để đối chiếu khi cần.

## 1.2. Mục tiêu dự án

| Loại | Mục tiêu | Tình trạng |
|---|---|---|
| Nghiệp vụ | Quản lý trọn vòng đời thuê: lập hợp đồng, thu cọc, ghi chỉ số, lập hóa đơn, thu tiền, gia hạn, trả phòng | Phần lớn đã có. Trả phòng còn thiếu chốt chỉ số và hóa đơn tất toán (Đợt 5) |
| Nghiệp vụ | Số tiền đúng: không tính trùng công nợ, không thu trên hóa đơn đã hủy, đổi giá không làm đổi chứng từ cũ | Đã có, có kiểm thử tự động (tài liệu 12) |
| Kỹ thuật | Kiến trúc nhiều lớp Controller, Service, Repository; mọi nghiệp vụ tiền ghi trong một giao dịch database | Đã có. Còn phân bổ một lần trả cho nhiều hóa đơn (Đợt 4) |
| Kỹ thuật | Chạy được trên Linux, PostgreSQL, máy chủ miễn phí | Đã có Dockerfile, đã dựng thành công trên Render ngày 22/12/2026; kết quả chạy cuối chưa xác minh (mục 1.4) |
| Vận hành | Một người dùng, dễ dùng trên điện thoại, không cần cài đặt | Giao diện responsive theo Design System "Biển số phòng" |
| Vận hành | An toàn khi đưa lên mạng: không có mật khẩu mặc định, khóa khi đoán mật khẩu, có mã khôi phục | Đã có (Đợt 0, Đợt 1) |
| Lâu dài | Mở rộng được sang nhiều cơ sở, thu chi, báo cáo | Dữ liệu đã có khái niệm cơ sở (`Properties`), chức năng nhiều cơ sở thuộc GĐ2 |

Mục tiêu "nền tảng SaaS cho nhiều chủ nhà trọ" và "cổng thông tin người thuê" đã bỏ theo quyết định ngày 21/12/2026 (CR-02, CR-03 trong [tài liệu 00](../business-analysis/00_Change_Log.md)).

## 1.3. Đối tượng sử dụng

Hệ thống chỉ có **một vai trò** đăng nhập là chủ nhà trọ (BR01). Bằng chứng: chỉ có bảng `Users` với một tài khoản tạo sẵn, không có bảng vai trò; `Program.cs` thêm `AuthorizeFilter` cho mọi trang, chỉ trang đăng nhập, quên mật khẩu và trang lỗi cho phép vào khi chưa đăng nhập (`[AllowAnonymous]`).

| Đối tượng | Hiện trạng | Vai trò | Nhu cầu | Quyền hạn, chức năng | Phạm vi dữ liệu |
|---|---|---|---|---|---|
| Chủ nhà trọ | **Đã có** | Người dùng duy nhất | Theo dõi phòng, khách, tiền hằng ngày và cuối kỳ | Mọi chức năng đang có (tài liệu 04). Một số dữ liệu không xóa được, chỉ hủy kèm lý do (tài liệu 07 mục 7.5) | Toàn bộ dữ liệu của cơ sở |
| Khách thuê, người ở cùng | **Đã có dưới dạng dữ liệu**, không đăng nhập | Được quản lý | Nhận hợp đồng, phiếu tính tiền, mã QR từ chủ nhà trọ | Không | Không |
| Thợ sửa chữa | Dữ liệu (tên, điện thoại trên phiếu sửa chữa) | Được ghi tên | | Không | Không |
| Nhân viên quản lý | **Định hướng**, đã loại khỏi phạm vi (CR-02) | | | | |
| Người thuê đăng nhập (cổng người thuê) | **Định hướng**, đã loại (CR-02) | | | | |
| Chủ nhiều cơ sở | **Một phần**: dữ liệu đã gắn cơ sở, chưa có màn hình thêm cơ sở thứ hai | | | 2.1.3 thuộc GĐ2 | |
| Quản trị nền tảng SaaS | **Định hướng**, đã loại (CR-03) | | | | |

## 1.4. Phạm vi hệ thống

**Đã triển khai** (41 chức năng lá đủ, 5 một phần, trên 70; chi tiết [tài liệu 04](04_Functional_Decomposition.md)):

- Tài khoản: đăng nhập, đổi mật khẩu, bắt đổi mật khẩu lần đầu, mã khôi phục, tạm khóa khi sai nhiều lần.
- Cơ sở, phòng: thông tin cơ sở, tài khoản nhận tiền, hồ sơ phòng, trạng thái phòng, đồ đạc trong phòng.
- Khách thuê: hồ sơ, cảnh báo trùng CCCD, người ở cùng có ngày đến, ngày đi.
- Hợp đồng: lập, in PDF, thu và hủy khoản cọc, tạm ứng, gia hạn, đổi giá và mức cọc, xác nhận không gia hạn, biên bản nhận và trả phòng, trả phòng có tính tiền hoàn.
- Điện nước, dịch vụ: danh mục dịch vụ với 4 cách tính, đơn giá theo ngày, đăng ký dịch vụ theo hợp đồng, ghi chỉ số cả loạt, sửa chỉ số ghi sai, lịch sử chỉ số. Nước tính theo đồng hồ hoặc theo người; hiện cài đặt 100.000đ mỗi người (CR-09).
- Hóa đơn, thanh toán: xem trước và lập hóa đơn cả loạt, hủy hóa đơn, PDF, mã QR VietQR, thu tiền mặt, xác nhận chuyển khoản có mã giao dịch, hủy khoản thu, lịch sử thu, công nợ, hóa đơn quá hạn.
- Sửa chữa: ghi việc, hẹn thợ, ghi kết quả, lắp thêm đồ, chi phí khách chịu tự vào hóa đơn kế tiếp.
- Tổng quan: số phòng theo trạng thái, việc cần làm, tiền của tháng, thời hạn hợp đồng.

**Chưa hoàn thành trong MVP** (Đợt 4, Đợt 5):

- Tính tiền phòng tháng đầu theo số ngày ở (BR38, BR39).
- Một lần trả cho nhiều hóa đơn, trừ hóa đơn cũ nhất trước (BR48).
- Trả phòng đầy đủ: chốt chỉ số, hóa đơn tất toán, mất cọc khi trả trước hạn không báo, đánh dấu các hóa đơn đã cấn trừ (L3, BR24, BR25, BR27).
- Tổng quan tách doanh thu phát sinh và tiền thực thu (L11, BR55).

**Ngoài phiên bản hiện tại** (GĐ2): nhật ký thao tác, nhiều cơ sở, tòa nhà và tầng, loại phòng, ảnh giấy tờ, khai báo tạm trú, giữ chỗ, chuyển phòng, cảnh báo chỉ số theo trung bình, thay đồng hồ, điều chỉnh hóa đơn đã thu, thu chi và sổ quỹ, thông báo, nhắc việc, các báo cáo thống kê.

**Ngoài phạm vi sản phẩm** (đã quyết định không làm): tài khoản cho người thuê và nhân viên; SaaS nhiều chủ nhà trọ; kết nối ngân hàng tự xác nhận chuyển khoản (vì rủi ro bảo mật, CR-04); hóa đơn điện tử theo quy định pháp luật (bản in ghi rõ là phiếu tính tiền nội bộ, `InvoicePdfGenerator`).

**Triển khai thực tế.** Ngày 22/12/2026 mã nguồn được đưa lên nhánh `main` và tạo dịch vụ web trên Render (Docker, vùng Singapore, gói Free) với database PostgreSQL trên Neon (project `fragrant-forest-20398403`). Log do chủ dự án gửi cho thấy bản dựng Docker thành công; lần chạy đầu dừng vì giá trị biến chuỗi kết nối sai dạng, sau đó mã được sửa để đọc chuỗi linh hoạt hơn (commit `7f225d6`). **Chưa xác minh** được trạng thái chạy cuối cùng và địa chỉ web công khai. Xem [10. Bảo trì](10_Maintenance_Guide.md) và [`docs/HUONG_DAN_DEPLOY.md`](../HUONG_DAN_DEPLOY.md).

## 1.5. Công nghệ sử dụng

Phiên bản lấy từ `NhaTroManagement.csproj`, `Dockerfile` và tệp thư viện trong `wwwroot/lib`.

| Công nghệ | Phiên bản thực tế | Mục đích | Vị trí sử dụng |
|---|---|---|---|
| .NET, C# | `net10.0` (SDK và runtime 10.0) | Nền tảng ứng dụng | `NhaTroManagement.csproj`; `Dockerfile` dùng `mcr.microsoft.com/dotnet/sdk:10.0`, `aspnet:10.0` |
| ASP.NET Core MVC, Razor Views | Theo .NET 10 | Web theo mô hình Controller, View | `Controllers/`, `Views/`, `Program.cs` |
| Cookie Authentication | Theo .NET 10 | Đăng nhập bằng cookie, phiên 8 giờ | `Program.cs`, `Helpers/SignInCookie.cs` |
| ASP.NET Core Data Protection | Theo .NET 10 | Khóa ký cookie lưu trong database | `Data/DatabaseXmlRepository.cs` |
| PasswordHasher (ASP.NET Core Identity) | Theo .NET 10 | Băm mật khẩu và mã khôi phục | `Services/Implementations/AuthService.cs`, `Data/DatabaseSeeder.cs` |
| Entity Framework Core | 10.0.11 (gói `Microsoft.EntityFrameworkCore.Tools`) | Truy cập dữ liệu, migration | `Data/ApplicationDbContext.cs`, `Migrations/` |
| Npgsql EF Core provider | 10.0.0 | Kết nối PostgreSQL | `Program.cs` (`UseNpgsql`) |
| PostgreSQL | Không cố định; đã chạy thử với 16, triển khai trên Neon | Lưu dữ liệu | Chuỗi kết nối `ConnectionStrings__DefaultConnection` |
| QuestPDF | 2026.8.0, giấy phép Community | Xuất PDF hợp đồng, biên bản, hóa đơn | `Helpers/ContractPdfGenerator.cs`, `HandoverPdfGenerator.cs`, `InvoicePdfGenerator.cs` |
| QRCoder | 1.8.0 | Tạo ảnh mã VietQR | `Helpers/VietQrHelper.cs` |
| Bootstrap | 5.3.3 | Lưới và thành phần giao diện cơ bản | `wwwroot/lib/bootstrap`, `Views/Shared/_Layout.cshtml` |
| jQuery | 3.7.1 | Phụ thuộc của jQuery Validation | `wwwroot/lib/jquery` |
| jQuery Validation, Unobtrusive | 1.21.0, 4.0.0 | Kiểm tra form phía trình duyệt | `Views/Shared/_ValidationScriptsPartial.cshtml` |
| CSS riêng (Design System) | | Màu, chữ, thành phần | `wwwroot/css/tokens.css`, `components.css`, `layout.css`, `dashboard.css`, `billing.css` |
| JavaScript riêng | | Hộp hỏi lại, lọc bảng, định dạng tiền | `wwwroot/js/site.js` và script trong từng View |
| Phông Be Vietnam Pro | Kèm giấy phép OFL | Chữ hiển thị (từ CR-11) | `wwwroot/fonts/be-vietnam-pro` |
| Phông Barlow Semi Condensed | Kèm giấy phép OFL | Chữ trên biển số phòng | `wwwroot/fonts/barlow` |
| Biểu tượng Lucide | 1.95.0, giấy phép ISC | Biểu tượng menu, tài khoản, đăng xuất | `Views/Shared/_Icons.cshtml`, `docs/design/ASSET_CREDITS.md` |
| Docker | | Đóng gói để chạy trên Render | `Dockerfile`, `.dockerignore` |
| Render, Neon | Gói Free | Nơi chạy web và database | `docs/HUONG_DAN_DEPLOY.md` |

**Khác với mô tả ban đầu:** dự án không còn dùng SQL Server. Toàn bộ 11 migration SQL Server đã được thay bằng migration PostgreSQL từ ngày 21/12/2026 (CR-06), để chạy được trên máy chủ miễn phí. Thư mục `Validators/` được khai báo trong `.csproj` nhưng đang trống; kiểm tra dữ liệu nằm ở thuộc tính của ViewModel và ở Service.
