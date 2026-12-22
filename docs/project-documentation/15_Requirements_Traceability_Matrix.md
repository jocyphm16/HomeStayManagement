# 15. Ma trận truy vết yêu cầu

| Mục | Nội dung |
|---|---|
| Mục đích | Nối mỗi yêu cầu với chức năng BFD, use case, quy tắc nghiệp vụ, mã nguồn, bảng dữ liệu, giao diện và kiểm thử, để biết yêu cầu nào đã làm, đã kiểm, còn thiếu |
| Đối tượng đọc | Người phân tích, lập trình viên, người kiểm thử |
| Phạm vi | 70 chức năng lá (FR01–FR70), 60 quy tắc (BR01–BR60), 21 yêu cầu phi chức năng (NFR01–NFR21). Mã nguồn tại commit 7f225d6 cộng thay đổi CR-09 |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |

Tài liệu liên quan: [03. Phân tích nghiệp vụ](03_Business_Analysis.md) (FR, BR, NFR), [04. Phân rã chức năng](04_Functional_Decomposition.md), [05. Use case](05_Use_Case_Specification.md), [07. Cơ sở dữ liệu](07_Database_Documentation.md), [12. Kiểm thử](12_Testing_Documentation.md).

Cách đọc: mã FR đánh theo thứ tự BFD (FR01 là 1.1), không thay mã BFD đã chốt. Cột **Kiểm thử** ghi các trường hợp đã chạy và PASS ngày 22/12/2026; ô trống là chưa có trường hợp kiểm thử. Bảng này được sinh từ cùng nguồn dữ liệu với tài liệu 03, 04, 12 nên số liệu khớp nhau.

## Mục lục

- [15.1. Tổng hợp độ phủ](#151-tổng-hợp-độ-phủ)
- [15.2. Ma trận yêu cầu chức năng](#152-ma-trận-yêu-cầu-chức-năng)
- [15.3. Ma trận quy tắc nghiệp vụ](#153-ma-trận-quy-tắc-nghiệp-vụ)
- [15.4. Ma trận yêu cầu phi chức năng](#154-ma-trận-yêu-cầu-phi-chức-năng)

## 15.1. Tổng hợp độ phủ

| Chỉ số | Số lượng |
|---|---|
| Chức năng lá | 70 |
| Đã triển khai / Một phần / Chưa triển khai | 41 / 5 / 24 |
| Chức năng đã triển khai hoặc một phần có use case | 29 / 46 |
| Chức năng đã triển khai hoặc một phần có trường hợp kiểm thử | 44 / 46 |
| Chức năng có quy tắc nghiệp vụ gắn kèm | 47 / 70 |

Chức năng đã có nhưng chưa có trường hợp kiểm thử: 5.2.3 Cảnh báo chỉ số bất thường, 6.3.2 Theo dõi hóa đơn quá hạn (tài liệu 12 mục 12.7).

Chức năng đã có nhưng chưa viết use case riêng: 2.1.1, 2.1.2, 2.2.2, 2.2.3, 2.3.1, 3.1.1, 4.3.1, 4.5, 5.2.3, 5.2.5, 6.1.5, 6.1.6, 6.2.5, 6.3.1, 6.3.2, 8.2, 9.1. Các chức năng này đơn giản (thêm, sửa, xem danh sách) hoặc được mô tả trong tài liệu 09.

## 15.2. Ma trận yêu cầu chức năng

Cột Controller, View, Model, Bảng giống tài liệu 04 mục 4.4. Trạng thái: Đã triển khai, Một phần, Chưa triển khai.


### 1. Quản lý tài khoản

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR01 | 1.1 | Đăng nhập, đăng xuất | Must | UC01 | BR01 | `AccountController.Login, Logout` | User | Users | `Account/Login` | TC-001..004, TC-014..015, TC-019, TC-021 | Đã triển khai |
| FR02 | 1.2 | Cập nhật hồ sơ và mật khẩu | Must | UC02 | BR02 | `AccountController.Index, ChangePassword, ForgotPassword, NewRecoveryCode, RecoveryCode` | User | Users | `Account/Index, ChangePassword, ForgotPassword, RecoveryCode` | TC-005..013, TC-016..018, TC-020, TC-022 | Đã triển khai |
| FR03 | 1.3 | Theo dõi nhật ký thao tác | Should |  | BR60 |  |  |  |  |  | Chưa triển khai |

### 2. Quản lý cơ sở và phòng trọ

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR04 | 2.1.1 | Cập nhật thông tin cơ sở | Must |  | BR03 | `SettingsController.Index` | Property | Properties | `Settings/Index` | TC-025..026 | Đã triển khai |
| FR05 | 2.1.2 | Thiết lập tài khoản nhận tiền | Must |  | BR03 | `SettingsController.Index` | Property | Properties | `Settings/Index` | TC-024 | Đã triển khai |
| FR06 | 2.1.3 | Mở, ngừng hoạt động cơ sở | Should |  |  |  |  |  |  |  | Chưa triển khai |
| FR07 | 2.1.4 | Quản lý tòa nhà, tầng | Should |  |  |  |  |  |  |  | Chưa triển khai |
| FR08 | 2.2.1 | Quản lý loại phòng | Should |  |  |  |  |  |  |  | Chưa triển khai |
| FR09 | 2.2.2 | Quản lý hồ sơ phòng | Must |  | BR03, BR04, BR09 | `RoomController.Index, Details, Create, Edit, Retire, Restore, Delete` | Room | Rooms | `Room/Index, Details, Create, Edit` | TC-029..032, TC-035, TC-082 | Đã triển khai |
| FR10 | 2.2.3 | Theo dõi trạng thái phòng | Must |  | BR05, BR06, BR07 | `RoomController.Edit`, `ContractService.CreateAsync, TerminateAsync` | Room | Rooms | `Room/Index, Edit`, `DashBoard/Index` | TC-033..034, TC-080..081, TC-152..153 | Đã triển khai |
| FR11 | 2.3.1 | Khai báo tài sản, thiết bị | Should |  |  | `AssetController.Create, Edit, Remove` | RoomAsset | RoomAssets | `Asset/Edit`, `Room/Details` | TC-063..064, TC-155..156 | Đã triển khai |
| FR12 | 2.3.2 | Kiểm kê tình trạng tài sản | Should | UC07 |  | `ContractController.Handover` | Handover, HandoverItem, RoomAsset | Handovers, HandoverItems, RoomAssets | `Contract/Handover` | TC-065..066 | Đã triển khai |

### 3. Quản lý khách thuê

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR13 | 3.1.1 | Quản lý thông tin khách thuê | Must |  | BR15, BR16 | `TenantController.Index, Details, Create, Edit` | Tenant | Tenants | `Tenant/Index, Details, Create, Edit, _Form` | TC-036..040, TC-058 | Đã triển khai |
| FR14 | 3.1.2 | Lưu trữ giấy tờ tùy thân | Should |  |  |  |  |  |  |  | Chưa triển khai |
| FR15 | 3.2.1 | Đăng ký người ở cùng | Must | UC05 | BR10, BR13 | `ContractController.AddOccupant` | ContractOccupant, Tenant | ContractOccupants, Tenants | `Contract/AddOccupant, Details` | TC-052..055 | Đã triển khai |
| FR16 | 3.2.2 | Kết thúc ở cùng | Must | UC05 | BR13 | `ContractController.EditOccupant` | ContractOccupant | ContractOccupants | `Contract/EditOccupant` | TC-056..057 | Đã triển khai |
| FR17 | 3.3 | Theo dõi khai báo tạm trú | Should |  |  |  |  |  |  |  | Chưa triển khai |

### 4. Quản lý hợp đồng thuê

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR18 | 4.1.1 | Ghi nhận giữ chỗ phòng | Should |  |  |  |  |  |  |  | Chưa triển khai |
| FR19 | 4.1.2 | Lập hợp đồng thuê | Must | UC03 | BR05, BR08, BR10, BR11, BR12, BR16, BR17, BR18, BR45 | `ContractController.Create` | Contract, ServiceRegistration | Contracts, ServiceRegistrations, Rooms | `Contract/Create` | TC-041, TC-079, TC-157 | Đã triển khai |
| FR20 | 4.1.3 | Xuất hợp đồng PDF | Must | UC03 |  | `ContractController.Print` | Contract, Property, ServiceType | Contracts, Properties, ServiceTypes | `(PDF) Helpers/ContractPdfGenerator.cs` | TC-062 | Đã triển khai |
| FR21 | 4.2.1 | Ghi nhận thu cọc và tạm ứng | Must | UC04 | BR18, BR54 | `ContractController.Collect, CancelHeld` | HeldMoneyEntry | HeldMoneyEntries | `Contract/Details` | TC-043..048 | Đã triển khai |
| FR22 | 4.2.2 | Theo dõi số dư cọc và tạm ứng | Must | UC04 |  | `ContractController.Details` | Contract, HeldMoneyEntry | HeldMoneyEntries | `Contract/Details` | TC-042, TC-049..051 | Đã triển khai |
| FR23 | 4.2.3 | Hoàn trả, khấu trừ tiền cọc | Must | UC15 | BR24, BR26, BR27 | `ContractController.Terminate` | Contract, HeldMoneyEntry | Contracts, HeldMoneyEntries | `Contract/Details` | TC-149 | Một phần |
| FR24 | 4.3.1 | Theo dõi hợp đồng sắp hết hạn | Must |  | BR20, BR21 | `ContractController.Index`, `DashboardController.Index` | Contract | Contracts | `Contract/Index`, `DashBoard/Index` | TC-083..084, TC-110 | Đã triển khai |
| FR25 | 4.3.2 | Gia hạn hợp đồng | Must | UC06 | BR22, BR23 | `ContractController.Renew` | Contract, ContractChange | Contracts, ContractChanges | `Contract/Renew` | TC-160..163 | Đã triển khai |
| FR26 | 4.3.3 | Xác nhận không gia hạn | Must | UC15 | BR19 | `ContractController.ConfirmNotRenewing` | Contract | Contracts | `Contract/Details` | TC-134..136 | Đã triển khai |
| FR27 | 4.3.4 | Cập nhật điều khoản hợp đồng | Must | UC06 | BR23 | `ContractController.Terms` | Contract, ContractChange | Contracts, ContractChanges | `Contract/Terms` | TC-060..061 | Đã triển khai |
| FR28 | 4.3.5 | Chuyển phòng | Should |  | BR28 |  |  |  |  |  | Chưa triển khai |
| FR29 | 4.4.1 | Lập biên bản bàn giao phòng | Should | UC07 |  | `ContractController.Handover, HandoverPrint` | Handover, HandoverItem | Handovers, HandoverItems | `Contract/Handover` | TC-065, TC-067..068, TC-147..148, TC-151, TC-183 | Đã triển khai |
| FR30 | 4.4.2 | Thanh lý hợp đồng | Must | UC15 | BR06, BR24, BR25, BR26, BR60 | `ContractController.Terminate` | Contract | Contracts, HeldMoneyEntries, Rooms | `Contract/Details` | TC-149..150 | Một phần |
| FR31 | 4.5 | Tra cứu lịch sử thuê | Must |  | BR12 | `RoomController.Details`, `TenantController.Details` | Contract | Contracts, ContractOccupants | `Room/Details, Tenant/Details` | TC-059 | Đã triển khai |

### 5. Quản lý điện, nước và dịch vụ

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR32 | 5.1.1 | Quản lý danh mục dịch vụ | Must | UC10 | BR30 | `ServiceController.Index, Create, Edit, Save, Details, Stop, Restart, Delete` | ServiceType | ServiceTypes | `Service/Index, Edit, Details` | TC-028, TC-111..113, TC-129..132 | Đã triển khai |
| FR33 | 5.1.2 | Thiết lập đơn giá | Must | UC10 | BR03, BR29, BR31 | `ServiceController.AddPrice, DeletePrice` | ServicePrice | ServicePrices | `Service/Details` | TC-027, TC-118..120, TC-123, TC-127..128, TC-173, TC-184, TC-186 | Đã triển khai |
| FR34 | 5.1.3 | Đăng ký dịch vụ cho phòng | Must | UC03, UC10 | BR14, BR30 | `ContractController.AddService, EndService`, `ServiceController.Register` | ServiceRegistration | ServiceRegistrations | `Contract/Details, Service/Details` | TC-078, TC-114..117, TC-133, TC-158 | Đã triển khai |
| FR35 | 5.2.1 | Ghi chỉ số định kỳ | Must | UC08 | BR32, BR33 | `MeterReadingController.Index` | MeterReading | MeterReadings | `MeterReading/Index` | TC-085, TC-143, TC-159, TC-174..175 | Đã triển khai |
| FR36 | 5.2.2 | Điều chỉnh chỉ số ghi sai | Must | UC09 | BR35 | `MeterReadingController.Edit` | MeterReading, MeterReadingAdjustment | MeterReadings, MeterReadingAdjustments | `MeterReading/Edit` | TC-140..142, TC-144..145, TC-176..177 | Đã triển khai |
| FR37 | 5.2.3 | Cảnh báo chỉ số bất thường | Should |  | BR34 | `MeterReadingController.Index` | MeterReading | MeterReadings | `MeterReading/Index (script trong trang)` |  | Một phần |
| FR38 | 5.2.4 | Ghi nhận thay đồng hồ | Should |  | BR33 |  |  |  |  |  | Chưa triển khai |
| FR39 | 5.2.5 | Tra cứu lịch sử chỉ số | Must |  |  | `RoomController.Details`, `MeterReadingController.Index` | MeterReading | MeterReadings, MeterReadingAdjustments | `Room/Details, MeterReading/Index` | TC-146, TC-185 | Đã triển khai |

### 6. Quản lý hóa đơn và thanh toán

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR40 | 6.1.1 | Lập hóa đơn định kỳ | Must | UC11 | BR14, BR19, BR21, BR23, BR31, BR36, BR37, BR38, BR39, BR40, BR41, BR42, BR45, BR58 | `InvoiceController.Preview, Confirm` | Invoice, InvoiceDetail | Invoices, InvoiceDetails, HeldMoneyEntries | `Invoice/Preview` | TC-086, TC-088..089, TC-121..122, TC-124, TC-137, TC-178..179, TC-182 | Một phần |
| FR41 | 6.1.2 | Lập hóa đơn tất toán | Must |  | BR25, BR37, BR38, BR39 |  |  |  |  |  | Chưa triển khai |
| FR42 | 6.1.3 | Hủy hóa đơn | Must | UC12 | BR43, BR44, BR60 | `InvoiceController.Cancel` | Invoice | Invoices, HeldMoneyEntries | `Invoice/Details` | TC-105..109, TC-139 | Đã triển khai |
| FR43 | 6.1.4 | Điều chỉnh hóa đơn đã thu | Could |  | BR44 |  |  |  |  |  | Chưa triển khai |
| FR44 | 6.1.5 | Tra cứu hóa đơn | Must |  |  | `InvoiceController.Index, Details` | Invoice | Invoices, InvoiceDetails, Payments | `Invoice/Index, Details` | TC-092, TC-125, TC-180 | Đã triển khai |
| FR45 | 6.1.6 | Xuất hóa đơn PDF | Must |  | BR40, BR45, BR46 | `InvoiceController.ExportPdf` | Invoice | Invoices, InvoiceDetails | `(PDF) Helpers/InvoicePdfGenerator.cs` | TC-126, TC-164, TC-181 | Đã triển khai |
| FR46 | 6.2.1 | Ghi nhận thu tiền mặt | Must | UC13 | BR47, BR48, BR51 | `PaymentController.Create` | Payment | Payments, Invoices | `Invoice/Details` | TC-087, TC-093..094 | Đã triển khai |
| FR47 | 6.2.2 | Tạo mã QR thanh toán | Must | UC13 | BR49 | `InvoiceController.QrImage` | Property, Invoice | Properties, Invoices | `Invoice/Details` | TC-096..097, TC-165 | Đã triển khai |
| FR48 | 6.2.3 | Xác nhận chuyển khoản | Must | UC13 | BR47, BR48, BR49, BR50, BR51 | `PaymentController.Create` | Payment | Payments | `Invoice/Details` | TC-098..101 | Đã triển khai |
| FR49 | 6.2.4 | Hủy khoản thu ghi nhầm | Must | UC14 | BR44, BR52, BR60 | `PaymentController.Cancel` | Payment | Payments, Invoices | `Invoice/Details` | TC-102..103 | Đã triển khai |
| FR50 | 6.2.5 | Tra cứu lịch sử thanh toán | Must |  |  | `PaymentController.Index` | Payment | Payments | `Payment/Index` | TC-104 | Đã triển khai |
| FR51 | 6.3.1 | Theo dõi công nợ | Must |  | BR26, BR27, BR48, BR53 | `DebtController.Index` | Invoice | Invoices | `Debt/Index` | TC-090, TC-095 | Đã triển khai |
| FR52 | 6.3.2 | Theo dõi hóa đơn quá hạn | Must |  | BR41 | `DebtController.Index`, `DashboardController.Index` | Invoice | Invoices | `Debt/Index, DashBoard/Index` |  | Đã triển khai |

### 7. Quản lý thu chi

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR53 | 7.1 | Quản lý danh mục thu chi | Could |  |  |  |  |  |  |  | Chưa triển khai |
| FR54 | 7.2 | Lập phiếu thu | Could |  | BR56, BR60 |  |  |  |  |  | Chưa triển khai |
| FR55 | 7.3 | Lập phiếu chi | Could |  | BR57, BR58, BR60 |  |  |  |  |  | Chưa triển khai |
| FR56 | 7.4 | Theo dõi sổ quỹ | Could |  | BR54, BR56 |  |  |  |  |  | Chưa triển khai |

### 8. Quản lý vận hành và bảo trì

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR57 | 8.1.1 | Ghi nhận yêu cầu sửa chữa | Should | UC16 |  | `RepairController.Create` | Repair | Repairs | `Repair/Create` | TC-074 | Đã triển khai |
| FR58 | 8.1.2 | Giao việc cho thợ | Should | UC16 |  | `RepairController.Assign` | Repair | Repairs | `Repair/Details` | TC-069 | Đã triển khai |
| FR59 | 8.1.3 | Cập nhật tiến độ và kết quả | Should | UC16 | BR58 | `RepairController.Result, Cancel` | Repair, RoomAsset | Repairs, RoomAssets, InvoiceDetails | `Repair/Details, _ResultFields` | TC-070..073, TC-075, TC-138, TC-154 | Đã triển khai |
| FR60 | 8.2 | Tra cứu lịch sử bảo trì | Should |  |  | `RepairController.Index`, `RoomController.Details` | Repair | Repairs | `Repair/Index, _Table`, `Room/Details` | TC-076..077 | Đã triển khai |
| FR61 | 8.3.1 | Soạn thông báo cho khách thuê | Could |  | BR59 |  |  |  |  |  | Chưa triển khai |
| FR62 | 8.3.2 | Thiết lập nhắc việc | Could |  |  |  |  |  |  |  | Chưa triển khai |

### 9. Báo cáo và thống kê

| FR | BFD | Chức năng | MoSCoW | Use case | Quy tắc | Controller | Model | Bảng | View | Kiểm thử | Trạng thái |
|---|---|---|---|---|---|---|---|---|---|---|---|
| FR63 | 9.1 | Theo dõi tổng quan | Must |  | BR53, BR55 | `DashboardController.Index` | DashboardViewModel | Rooms, Contracts, Invoices | `DashBoard/Index, _RoomBay` | TC-091 | Một phần |
| FR64 | 9.2.1 | Thống kê tỷ lệ lấp đầy | Could |  |  |  |  |  |  |  | Chưa triển khai |
| FR65 | 9.2.2 | Thống kê khách thuê và hợp đồng | Could |  |  |  |  |  |  |  | Chưa triển khai |
| FR66 | 9.2.3 | Thống kê tiêu thụ điện, nước | Could |  |  |  |  |  |  |  | Chưa triển khai |
| FR67 | 9.3.1 | Thống kê doanh thu | Could |  | BR54, BR55 |  |  |  |  |  | Chưa triển khai |
| FR68 | 9.3.2 | Thống kê chi phí | Could |  | BR57 |  |  |  |  |  | Chưa triển khai |
| FR69 | 9.3.3 | Thống kê lợi nhuận | Could |  | BR57 |  |  |  |  |  | Chưa triển khai |
| FR70 | 9.3.4 | Thống kê công nợ | Could |  |  |  |  |  |  |  | Chưa triển khai |

## 15.3. Ma trận quy tắc nghiệp vụ

Trạng thái và bằng chứng theo tài liệu 03 mục 3.5. Cột **Kiểm thử trực tiếp** chỉ ghi trường hợp được viết riêng cho quy tắc đó; các quy tắc khác được kiểm gián tiếp qua trường hợp của chức năng tương ứng ở bảng 15.2.

| BR | Chức năng BFD | FR | Trạng thái | Kiểm thử trực tiếp |
|---|---|---|---|---|
| BR01 | 1.1 | FR01 | Đã triển khai |  |
| BR02 | 1.2 | FR02 | Đã triển khai |  |
| BR03 | 2.1.1, 2.1.2, 2.2.2, 5.1.2 | FR04, FR05, FR09, FR33 | Đã triển khai |  |
| BR04 | 2.2.2 | FR09 | Đã triển khai |  |
| BR05 | 2.2.3, 4.1.2 | FR10, FR19 | Đã triển khai |  |
| BR06 | 2.2.3, 4.4.2 | FR10, FR30 | Đã triển khai |  |
| BR07 | 2.2.3 | FR10 | Đã triển khai |  |
| BR08 | 4.1.2 | FR19 | Đã triển khai |  |
| BR09 | 2.2.2 | FR09 | Đã triển khai |  |
| BR10 | 3.2.1, 4.1.2 | FR15, FR19 | Đã triển khai |  |
| BR11 | 4.1.2 | FR19 | Đã triển khai |  |
| BR12 | 4.1.2, 4.5 | FR19, FR31 | Đã triển khai |  |
| BR13 | 3.2.1, 3.2.2 | FR15, FR16 | Đã triển khai |  |
| BR14 | 5.1.3, 6.1.1 | FR34, FR40 | Đã triển khai | TC-178..179 |
| BR15 | 3.1.1 | FR13 | Đã triển khai |  |
| BR16 | 3.1.1, 4.1.2 | FR13, FR19 | Đã triển khai |  |
| BR17 | 4.1.2 | FR19 | Đã triển khai |  |
| BR18 | 4.1.2, 4.2.1 | FR19, FR21 | Đã triển khai |  |
| BR19 | 4.3.3, 6.1.1 | FR26, FR40 | Đã triển khai |  |
| BR20 | 4.3.1 | FR24 | Đã triển khai |  |
| BR21 | 4.3.1, 6.1.1 | FR24, FR40 | Đã triển khai |  |
| BR22 | 4.3.2 | FR25 | Đã triển khai |  |
| BR23 | 4.3.2, 4.3.4, 6.1.1 | FR25, FR27, FR40 | Đã triển khai |  |
| BR24 | 4.2.3, 4.4.2 | FR23, FR30 | Chưa triển khai |  |
| BR25 | 4.4.2, 6.1.2 | FR30, FR41 | Chưa triển khai |  |
| BR26 | 4.2.3, 4.4.2, 6.3.1 | FR23, FR30, FR51 | Một phần |  |
| BR27 | 4.2.3, 6.3.1 | FR23, FR51 | Chưa triển khai |  |
| BR28 | 4.3.5 | FR28 | Chưa triển khai |  |
| BR29 | 5.1.2 | FR33 | Đã triển khai | TC-027, TC-173 |
| BR30 | 5.1.1, 5.1.3 | FR32, FR34 | Đã triển khai | TC-121 |
| BR31 | 5.1.2, 6.1.1 | FR33, FR40 | Đã triển khai | TC-122..123, TC-182 |
| BR32 | 5.2.1 | FR35 | Đã triển khai | TC-159, TC-175 |
| BR33 | 5.2.1, 5.2.4 | FR35, FR38 | Một phần | TC-143 |
| BR34 | 5.2.3 | FR37 | Một phần |  |
| BR35 | 5.2.2 | FR36 | Đã triển khai | TC-140..141, TC-177 |
| BR36 | 6.1.1 | FR40 | Đã triển khai |  |
| BR37 | 6.1.1, 6.1.2 | FR40, FR41 | Một phần |  |
| BR38 | 6.1.1, 6.1.2 | FR40, FR41 | Chưa triển khai |  |
| BR39 | 6.1.1, 6.1.2 | FR40, FR41 | Chưa triển khai |  |
| BR40 | 6.1.1, 6.1.6 | FR40, FR45 | Đã triển khai |  |
| BR41 | 6.1.1, 6.3.2 | FR40, FR52 | Một phần |  |
| BR42 | 6.1.1 | FR40 | Chưa triển khai |  |
| BR43 | 6.1.3 | FR42 | Một phần |  |
| BR44 | 6.2.4, 6.1.3, 6.1.4 | FR49, FR42, FR43 | Đã triển khai |  |
| BR45 | 4.1.2, 6.1.1, 6.1.6 | FR19, FR40, FR45 | Một phần |  |
| BR46 | 6.1.6 | FR45 | Đã triển khai |  |
| BR47 | 6.2.1, 6.2.3 | FR46, FR48 | Đã triển khai |  |
| BR48 | 6.2.1, 6.2.3, 6.3.1 | FR46, FR48, FR51 | Chưa triển khai |  |
| BR49 | 6.2.2, 6.2.3 | FR47, FR48 | Đã triển khai |  |
| BR50 | 6.2.3 | FR48 | Một phần |  |
| BR51 | 6.2.1, 6.2.3 | FR46, FR48 | Đã triển khai |  |
| BR52 | 6.2.4 | FR49 | Đã triển khai |  |
| BR53 | 6.3.1, 9.1 | FR51, FR63 | Đã triển khai |  |
| BR54 | 4.2.1, 7.4, 9.3.1 | FR21, FR56, FR67 | Một phần |  |
| BR55 | 9.1, 9.3.1 | FR63, FR67 | Chưa triển khai |  |
| BR56 | 7.2, 7.4 | FR54, FR56 | Chưa triển khai |  |
| BR57 | 7.3, 9.3.2, 9.3.3 | FR55, FR68, FR69 | Chưa triển khai |  |
| BR58 | 8.1.3, 7.3, 6.1.1 | FR59, FR55, FR40 | Một phần |  |
| BR59 | 8.3.1 | FR61 | Chưa triển khai |  |
| BR60 | 1.3, 4.4.2, 6.1.3, 6.2.4, 7.2, 7.3 | FR03, FR30, FR42, FR49, FR54, FR55 | Một phần |  |

## 15.4. Ma trận yêu cầu phi chức năng

| NFR | Nhóm | Yêu cầu | Đánh giá | Kiểm thử, kiểm tra |
|---|---|---|---|---|
| NFR01 | Hiệu năng | Trang mở nhanh với quy mô vài phòng đến vài chục phòng | Đáp ứng một phần |  |
| NFR02 | Hiệu năng | Chạy trong giới hạn bộ nhớ của gói miễn phí (512 MB) | Đáp ứng trong kiểm thử | TC-172 |
| NFR03 | Bảo mật | Không có mật khẩu mặc định khi chạy trên mạng | Đáp ứng | TC-002, TC-169 |
| NFR04 | Bảo mật | Mật khẩu băm, chống đoán mật khẩu | Đáp ứng | TC-012..014 |
| NFR05 | Bảo mật | Chống giả mạo form (CSRF) | Đáp ứng | TC-168, KT-04 |
| NFR06 | Bảo mật | Cookie an toàn sau proxy HTTPS | Đáp ứng | TC-004, TC-167 |
| NFR07 | Bảo mật | Không để bí mật trong mã nguồn | Đáp ứng | KT-07 |
| NFR08 | Phân quyền | Mọi trang yêu cầu đăng nhập | Đáp ứng |  |
| NFR09 | Toàn vẹn dữ liệu | Nghiệp vụ tiền ghi trong một giao dịch | Đáp ứng phần lớn |  |
| NFR10 | Toàn vẹn dữ liệu | Không tin số liệu tính toán gửi từ trình duyệt | Đáp ứng |  |
| NFR11 | Toàn vẹn dữ liệu | Chứng từ không bị xóa | Đáp ứng |  |
| NFR12 | Khả năng sử dụng | Giao diện tiếng Việt có dấu, thao tác ít bước | Đáp ứng | TC-164 |
| NFR13 | Khả năng sử dụng | Đọc được, thao tác được bằng bàn phím | Đáp ứng một phần | KT-03, UAT-10 |
| NFR14 | Responsive | Dùng được trên điện thoại | Đáp ứng trong kiểm tra | KT-06, UAT-09 |
| NFR15 | Khả năng bảo trì | Mã chia lớp rõ, có tài liệu | Đáp ứng |  |
| NFR16 | Khả năng bảo trì | Có kiểm thử tự động chạy lại được | **Chưa đáp ứng trong kho mã** |  |
| NFR17 | Khả năng mở rộng | Thêm cơ sở, thêm vai trò về sau | Đáp ứng một phần |  |
| NFR18 | Sao lưu, phục hồi | Sao lưu định kỳ, khôi phục được | **Chưa đáp ứng tự động** | UAT-13 (Not Tested) |
| NFR19 | Tính sẵn sàng | Truy cập được khi cần | Đáp ứng có giới hạn | TC-170..171, UAT-01 (Not Tested) |
| NFR20 | Múi giờ | Ngày giờ theo giờ Việt Nam ở mọi nơi chạy | Đáp ứng khi cấu hình đúng | TC-166 |
| NFR21 | Nhật ký | Ghi lỗi và thao tác | Chưa đáp ứng |  |

Mã KT-xx và UAT-xx ở tài liệu 12 mục 12.5 và 12.6.
