# 07. Tài liệu cơ sở dữ liệu

| Mục | Nội dung |
|---|---|
| Mục đích | Mô tả đầy đủ cấu trúc dữ liệu thực tế: từng bảng, từng cột, ràng buộc, quan hệ, vòng đời dữ liệu và các rủi ro sai lệch |
| Đối tượng đọc | Lập trình viên, người bảo trì, BA cần đối chiếu nghiệp vụ với dữ liệu |
| Phạm vi | Database PostgreSQL của ứng dụng sau migration `20261222095129_WaterChargeByPerson` |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | Mã nguồn nhánh `main` commit `7f225d6`. Bảng cột được trích tự động từ `information_schema` và `pg_catalog` của một database tạo mới bằng chính các migration trong dự án, không chép tay |

Tài liệu liên quan: [06. Kiến trúc](06_System_Architecture.md), [11. Hướng dẫn phát triển](11_Developer_Guide.md) mục 11.4, [tài liệu 10 về DFD](../business-analysis/10_DFD_Description.md) (kho dữ liệu D1 đến D9).

## Mục lục

- [7.1. Tổng quan](#71-tổng-quan)
- [7.2. Từ điển dữ liệu](#72-từ-điển-dữ-liệu)
- [7.3. ERD](#73-erd)
- [7.4. Vòng đời dữ liệu](#74-vòng-đời-dữ-liệu)
- [7.5. Quy tắc bảo toàn dữ liệu và rủi ro](#75-quy-tắc-bảo-toàn-dữ-liệu-và-rủi-ro)
- [7.6. Bảng mã trạng thái](#76-bảng-mã-trạng-thái)

## 7.1. Tổng quan

| Mục | Giá trị | Bằng chứng |
|---|---|---|
| Hệ quản trị | PostgreSQL. Bản chạy thử dùng PostgreSQL 16; môi trường triển khai dự kiến là Neon | `NhaTroManagement.csproj` dùng `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0; `Program.cs` gọi `UseNpgsql` |
| Tên database | Không cố định trong mã. Trên máy cá nhân thường đặt `nhatro`; trên Neon mặc định là `neondb`. Tên nằm trong chuỗi kết nối | `Data/PostgresConnection.cs` |
| Cách tạo bảng | Entity Framework Core Code First. Ứng dụng tự chạy mọi migration còn thiếu mỗi lần khởi động | `Data/DatabaseSeeder.cs`, dòng `db.Database.Migrate()` |
| Số bảng nghiệp vụ | 21 bảng, 204 cột, cộng bảng hệ thống `__EFMigrationsHistory` của EF Core | Trích từ database |
| Khóa ngoại | 24 | Trích từ database |
| Index (ngoài khóa chính) | 25, trong đó 7 index duy nhất | Trích từ database |
| Kiểu tiền | `numeric(18,2)` cho mọi số tiền và chỉ số | `ApplicationDbContext` và migration |
| Kiểu ngày giờ | `timestamp without time zone`, lưu giờ Việt Nam. Máy chủ phải đặt múi giờ `Asia/Ho_Chi_Minh` (Dockerfile đặt `TZ`) | `Dockerfile`; kiểm thử TC-166 |
| Kiểu trạng thái | Số nguyên ánh xạ từ enum C#, xem [mục 7.6](#76-bảng-mã-trạng-thái) | `Models/Entities/*.cs` |
| Dữ liệu tạo sẵn | 1 tài khoản `admin`, 1 cơ sở "Nhà trọ của tôi", 3 dịch vụ: Điện 3.800đ mỗi số, Nước 100.000đ mỗi người (CR-09), Dịch vụ chung 150.000đ mỗi phòng (BR29) | `DatabaseSeeder.SeedOwner`, `SeedProperty`, `SeedServices` |

Các migration hiện có, theo thứ tự áp dụng:

| Migration | Nội dung chính |
|---|---|
| `20261221171852_InitialPostgres` | Tạo lại toàn bộ bảng cho PostgreSQL (thay cho 11 migration SQL Server cũ đã bỏ) |
| `20261221181120_AddPropertyAndAccountSecurity` | Thêm bảng cơ sở thay cho cấu hình chung, gán phòng vào cơ sở, thêm các cột bảo mật tài khoản, bảng khóa Data Protection |
| `20261222001354_AddContractHistoryAndHeldMoney` | Lịch sử gia hạn, người ở cùng, sổ cọc và tạm ứng; chuyển số dư cũ thành dòng điều chỉnh |
| `20261222011300_AddAssetsHandoversRepairsPayments` | Đồ đạc, biên bản bàn giao, sửa chữa; hình thức thu, mã giao dịch, hủy khoản thu |
| `20261222015526_AddServicesAndMeterAdjustments` | Danh mục dịch vụ, đơn giá theo ngày, đăng ký dịch vụ, lịch sử sửa chỉ số; chuyển đơn giá cũ sang dịch vụ rồi bỏ 3 cột đơn giá ở bảng cơ sở |
| `20261222095129_WaterChargeByPerson` | CR-09: thêm cột `ServicePrices.ChargeType`. ⚠ Dữ liệu đang có: thêm mức giá nước 100.000đ mỗi người từ ngày 1 của tháng chạy cập nhật (giờ Việt Nam); nếu đã có mức giá nước đúng ngày đó thì ghi đè mức đó. Hóa đơn đã lập không đổi |

### Nhóm bảng

| Nhóm | Bảng | Kho dữ liệu trong DFD |
|---|---|---|
| Tài khoản và hạ tầng | `Users`, `DataProtectionKeys` | D1 |
| Cơ sở, phòng, đồ đạc | `Properties`, `Rooms`, `RoomAssets` | D3 |
| Khách thuê và hợp đồng | `Tenants`, `Contracts`, `ContractChanges`, `ContractOccupants`, `HeldMoneyEntries` | D4, D5 |
| Bàn giao và sửa chữa | `Handovers`, `HandoverItems`, `Repairs` | D5, D9 |
| Điện, nước, dịch vụ | `ServiceTypes`, `ServicePrices`, `ServiceRegistrations`, `MeterReadings`, `MeterReadingAdjustments` | D6 |
| Hóa đơn và thanh toán | `Invoices`, `InvoiceDetails`, `Payments` | D7 |

Kho D2 (nhật ký thao tác) và D8 (thu chi) trong DFD chưa có bảng vì chức năng 1.3 và phân hệ 7 thuộc giai đoạn 2.

### Quan hệ chính

- Một **cơ sở** có nhiều phòng và nhiều dịch vụ.
- Một **phòng** có nhiều hợp đồng theo thời gian, nhưng tại một thời điểm chỉ một hợp đồng hiệu lực (index duy nhất có điều kiện `IX_Contracts_RoomId_Active`).
- Một **hợp đồng** gắn một người đứng tên (`Contracts.TenantId`) và nhiều người ở cùng (`ContractOccupants`). Quan hệ nhiều-nhiều giữa hợp đồng và khách đi qua bảng `ContractOccupants`, có thêm ngày đến, ngày đi.
- Quan hệ nhiều-nhiều giữa hợp đồng và dịch vụ đi qua `ServiceRegistrations`, có thêm ngày bắt đầu, ngày thôi dùng, số lượng.
- **Chỉ số** gắn với hợp đồng trong bảng, nhưng được nối tiếp theo **phòng** khi tính số cũ (BR32): `MeterReadingRepository.GetLatestBeforeAsync(roomId, period, contractId)`.
- Một **hóa đơn** có nhiều dòng chi tiết và nhiều lần thu tiền. Tạm ứng trừ vào hóa đơn được ghi ở `HeldMoneyEntries.InvoiceId`.

## 7.2. Từ điển dữ liệu

Cột "PK/FK" ghi luật xóa của khóa ngoại: Restrict là không xóa được dòng cha khi còn dòng con, Cascade là xóa dòng cha thì xóa luôn dòng con. Cột "Rỗng" là cột cho phép NULL.

### Tài khoản và hạ tầng

#### Bảng `Users`

Lớp: `User` trong `Models/Entities/User.cs`. Chức năng BFD: 1.1, 1.2.

- **Mục đích:** Tài khoản đăng nhập của chủ nhà trọ. Hệ thống chỉ có một tài khoản (BR01).
- **Nơi đọc, ghi:** DatabaseSeeder.SeedOwner tạo khi khởi động lần đầu; AuthService đọc và cập nhật.
- **Khi thêm, sửa, xóa:** Không có chức năng xóa. Đổi mật khẩu làm đổi SecurityStamp và đăng xuất các máy khác.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `Username` | text |  | Không |  | Tên đăng nhập, không phân biệt hoa thường khi đăng nhập |
| `PasswordHash` | text |  | Không |  | Mật khẩu đã băm bằng PasswordHasher của ASP.NET Core Identity; không lưu mật khẩu gốc |
| `FullName` | text |  | Không |  | Họ tên hiển thị của chủ nhà trọ |
| `IsActive` | boolean |  | Không |  | Tài khoản còn dùng được hay không. Hiện luôn là true, chưa có màn hình khóa tài khoản |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `FailedLoginCount` | integer |  | Không | `0` | Số lần nhập sai mật khẩu liên tiếp; về 0 khi đăng nhập đúng |
| `LockedUntil` | timestamp |  | Có |  | Tạm khóa đăng nhập đến thời điểm này (sai 5 lần thì khóa 15 phút) |
| `MustChangePassword` | boolean |  | Không | `false` | true khi đang dùng mật khẩu ban đầu: phải đổi trước khi vào phần mềm (BR02) |
| `RecoveryCodeHash` | text |  | Có |  | Mã khôi phục đã băm, dùng ở trang Quên mật khẩu. Mỗi mã dùng một lần |
| `SecurityStamp` | text |  | Không |  | Chuỗi ngẫu nhiên; đổi khi đổi mật khẩu để các máy khác đang đăng nhập bị đăng xuất |

#### Bảng `DataProtectionKeys`

Lớp: `DataProtectionKey` trong `Models/Entities/DataProtectionKey.cs`. Chức năng BFD: Hạ tầng, không thuộc chức năng nghiệp vụ.

- **Mục đích:** Khóa ký cookie đăng nhập và mã chống giả mạo form của ASP.NET Core.
- **Nơi đọc, ghi:** Data/DatabaseXmlRepository.cs đọc, ghi; khai báo trong Program.cs.
- **Khi thêm, sửa, xóa:** Xóa bảng này thì mọi phiên đăng nhập và form đang mở bị mất hiệu lực, phải đăng nhập lại. Không chứa dữ liệu nghiệp vụ.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `FriendlyName` | text |  | Có |  | Tên khóa do ASP.NET Core Data Protection đặt |
| `Xml` | text |  | Không |  | Nội dung khóa dùng ký cookie đăng nhập và mã chống giả mạo form. Lưu trong database để máy chủ khởi động lại không làm mất đăng nhập |

### Cơ sở, phòng, đồ đạc

#### Bảng `Properties`

Lớp: `Property` trong `Models/Entities/Property.cs`. Chức năng BFD: 2.1.1, 2.1.2.

- **Mục đích:** Cơ sở cho thuê, kèm thông tin chủ nhà trọ và tài khoản nhận tiền.
- **Nơi đọc, ghi:** DatabaseSeeder.SeedProperty tạo một dòng "Nhà trọ của tôi"; PropertyService, SettingsController sửa.
- **Được tham chiếu bởi:** `Rooms.PropertyId` (Restrict); `ServiceTypes.PropertyId` (Restrict).
- **Khi thêm, sửa, xóa:** Không có chức năng thêm hay xóa cơ sở (2.1.3 thuộc GĐ2). Sửa tài khoản nhận tiền làm đổi mã QR của mọi hóa đơn còn nợ, vì QR được tạo lúc xem.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `OwnerName` | text |  | Có |  | Tên chủ nhà trọ, in là Bên A trên hợp đồng |
| `OwnerPhone` | text |  | Có |  | Số điện thoại chủ nhà trọ |
| `Address` | text |  | Có |  | Địa chỉ cơ sở |
| `BankBin` | text |  | Có |  | Mã BIN ngân hàng nhận tiền (ví dụ 970436 là Vietcombank), dùng tạo mã VietQR |
| `BankAccountNumber` | text |  | Có |  | Số tài khoản nhận tiền |
| `BankAccountHolder` | text |  | Có |  | Tên chủ tài khoản, in kèm mã QR |
| `UpdatedAt` | timestamp |  | Không |  | Thời điểm sửa gần nhất, trống nếu chưa sửa |
| `Name` | text |  | Không |  | Tên cơ sở (nhà trọ), in trên hợp đồng, phiếu tính tiền |

#### Bảng `Rooms`

Lớp: `Room` trong `Models/Entities/Room.cs`. Chức năng BFD: 2.2.2, 2.2.3.

- **Mục đích:** Phòng cho thuê.
- **Nơi đọc, ghi:** RoomService, RoomRepository.
- **Tham chiếu tới:** `PropertyId` → `Properties` (Restrict).
- **Được tham chiếu bởi:** `Contracts.RoomId` (Cascade); `Repairs.RoomId` (Restrict); `RoomAssets.RoomId` (Restrict).
- **Ràng buộc duy nhất:** `"IX_Rooms_PropertyId_RoomCode"` trên ("PropertyId", "RoomCode").
- **Khi thêm, sửa, xóa:** Phòng đã từng có hợp đồng thì không xóa được, chỉ ngừng sử dụng (BR09). Trạng thái Đang thuê do hợp đồng quyết định, không đổi tay được (BR07).

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `RoomCode` | text |  | Không |  | Mã phòng, ví dụ P101. Không trùng trong một cơ sở (BR04) |
| `Area` | numeric(18,2) |  | Không |  | Diện tích, m² |
| `BaseRent` | numeric(18,2) |  | Không |  | Giá thuê niêm yết, gợi ý sẵn khi lập hợp đồng. Giá thật nằm ở hợp đồng |
| `Status` | integer |  | Không |  | Trạng thái phòng, xem bảng mã RoomStatus |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `UpdatedAt` | timestamp |  | Có |  | Thời điểm sửa gần nhất, trống nếu chưa sửa |
| `PropertyId` | integer | FK → Properties.Id (Restrict) | Không |  | Cơ sở chứa phòng. Hiện mọi phòng thuộc cơ sở duy nhất |

#### Bảng `RoomAssets`

Lớp: `RoomAsset` trong `Models/Entities/RoomAsset.cs`. Chức năng BFD: 2.3.1, 2.3.2.

- **Mục đích:** Đồ đạc, thiết bị trong phòng.
- **Nơi đọc, ghi:** AssetService, AssetController; HandoverService đọc để lập biên bản; RepairService tạo món mới khi lắp thêm.
- **Tham chiếu tới:** `RoomId` → `Rooms` (Restrict).
- **Được tham chiếu bởi:** `HandoverItems.AssetId` (Restrict); `Repairs.AssetId` (Restrict).
- **Khi thêm, sửa, xóa:** Bỏ đồ đã xuất hiện trong biên bản hoặc sửa chữa thì chỉ ghi RemovedDate; đồ nhập nhầm chưa dùng ở đâu thì xóa hẳn.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `RoomId` | integer | FK → Rooms.Id (Restrict) | Không |  | Phòng có món đồ |
| `Name` | text |  | Không |  | Tên món đồ, ví dụ Máy lạnh |
| `Quantity` | integer |  | Không |  | Số cái |
| `Condition` | integer |  | Không |  | Tình trạng hiện tại, xem bảng mã AssetCondition |
| `CompensationValue` | numeric(18,2) |  | Không |  | Tiền khách đền cho mỗi cái nếu làm hỏng hoặc mất (BR26) |
| `Note` | text |  | Có |  | Ghi chú, ví dụ hãng, đời máy |
| `AddedDate` | timestamp |  | Không |  | Có trong phòng từ ngày |
| `RemovedDate` | timestamp |  | Có |  | Ngày bỏ khỏi phòng; trống là còn dùng |
| `RemovedReason` | text |  | Có |  | Lý do bỏ khỏi phòng |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |

### Khách thuê và hợp đồng

#### Bảng `Tenants`

Lớp: `Tenant` trong `Models/Entities/Tenant.cs`. Chức năng BFD: 3.1.1, 3.2.1.

- **Mục đích:** Hồ sơ người: cả người đứng tên hợp đồng và người ở cùng.
- **Nơi đọc, ghi:** TenantService, OccupantService.
- **Được tham chiếu bởi:** `ContractOccupants.TenantId` (Restrict); `Contracts.TenantId` (Cascade).
- **Khi thêm, sửa, xóa:** Không có chức năng xóa. Sửa họ tên làm đổi tên trên bản in hợp đồng in lại về sau, vì hợp đồng không chép tên lúc ký (xem mục 7.5).

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `FullName` | text |  | Không |  | Họ tên khách |
| `Phone` | text |  | Không |  | Số điện thoại; bắt buộc với người đứng tên hợp đồng, bắt đầu bằng 0, 10 hoặc 11 số (BR15). Người ở cùng có thể để trống |
| `IdentityCardNumber` | text |  | Có |  | Số CCCD 12 số hoặc CMND 9 số; bắt buộc với người đứng tên hợp đồng (BR16) |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `UpdatedAt` | timestamp |  | Có |  | Thời điểm sửa gần nhất, trống nếu chưa sửa |

#### Bảng `Contracts`

Lớp: `Contract` trong `Models/Entities/Contract.cs`. Chức năng BFD: 4.1.2, 4.3.x, 4.4.2, 4.5.

- **Mục đích:** Hợp đồng thuê: một phòng, một người đại diện, thời hạn, giá và mức cọc, tạm ứng thỏa thuận.
- **Nơi đọc, ghi:** ContractService, ContractRepository (nạp kèm Room, Tenant, Changes, Occupants, HeldMoney, Handovers, Services).
- **Tham chiếu tới:** `RoomId` → `Rooms` (Cascade); `TenantId` → `Tenants` (Cascade).
- **Được tham chiếu bởi:** `ContractChanges.ContractId` (Restrict); `ContractOccupants.ContractId` (Restrict); `Handovers.ContractId` (Restrict); `HeldMoneyEntries.ContractId` (Restrict); `Invoices.ContractId` (Restrict); `MeterReadings.ContractId` (Restrict); `ServiceRegistrations.ContractId` (Restrict).
- **Ràng buộc duy nhất:** `"IX_Contracts_RoomId_Active"` trên ("RoomId") WHERE ("Status" = 0).
- **Khi thêm, sửa, xóa:** Không xóa. Kết thúc bằng thanh lý: Status = 1, ghi ActualEndDate, RefundAmount và trả phòng về trống.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `RoomId` | integer | FK → Rooms.Id (Cascade) | Không |  | Phòng thuê |
| `TenantId` | integer | FK → Tenants.Id (Cascade) | Không |  | Người đại diện đứng tên hợp đồng |
| `StartDate` | timestamp |  | Không |  | Ngày bắt đầu thuê |
| `EndDate` | timestamp |  | Có |  | Ngày hết hạn; trống là không thời hạn. Gia hạn thì đổi cột này |
| `ActualEndDate` | timestamp |  | Có |  | Ngày trả phòng thực tế, ghi khi thanh lý |
| `RentPrice` | numeric(18,2) |  | Không |  | Giá thuê lúc ký. Giá từng tháng tính bằng Contract.RentPriceFor() vì có thể đổi khi gia hạn |
| `DepositAmount` | numeric(18,2) |  | Không |  | Mức cọc hai bên thỏa thuận (mặc định 1 tháng tiền phòng). Số thực nhận nằm ở HeldMoneyEntries |
| `AdvanceAmount` | numeric(18,2) |  | Không |  | Mức tạm ứng thỏa thuận (mặc định 2 tháng tiền phòng) |
| `Status` | integer |  | Không |  | Trạng thái hợp đồng, xem bảng mã ContractStatus |
| `RenewalStatus` | integer |  | Không |  | Quyết định gia hạn, xem bảng mã ContractRenewalStatus |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `CompensationAmount` | numeric(18,2) |  | Có |  | Tiền đền bù đã trừ khi trả phòng, lấy từ biên bản trả phòng |
| `RefundAmount` | numeric(18,2) |  | Có |  | Số tiền hoàn cho khách khi trả phòng; âm là khách phải trả thêm (BR26) |

#### Bảng `ContractChanges`

Lớp: `ContractChange` trong `Models/Entities/ContractChange.cs`. Chức năng BFD: 4.3.2, 4.3.4.

- **Mục đích:** Lịch sử gia hạn và đổi điều khoản (BR22). Ô không đổi để trống.
- **Nơi đọc, ghi:** ContractService.RenewAsync, ChangeTermsAsync; Contract.RentPriceFor() đọc để tính giá từng tháng.
- **Tham chiếu tới:** `ContractId` → `Contracts` (Restrict).
- **Khi thêm, sửa, xóa:** Chỉ thêm, không sửa, không xóa. Xóa tay một dòng làm sai giá thuê của các tháng sau.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `ContractId` | integer | FK → Contracts.Id (Restrict) | Không |  | Hợp đồng được thay đổi |
| `Type` | integer |  | Không |  | Loại thay đổi, xem bảng mã ContractChangeType |
| `OldEndDate` | timestamp |  | Có |  | Ngày hết hạn trước khi gia hạn |
| `NewEndDate` | timestamp |  | Có |  | Ngày hết hạn mới |
| `OldRentPrice` | numeric(18,2) |  | Có |  | Giá thuê trước khi đổi |
| `NewRentPrice` | numeric(18,2) |  | Có |  | Giá thuê mới |
| `RentEffectiveDate` | timestamp |  | Có |  | Giá mới áp dụng từ tháng chứa ngày này hoặc tháng sau (BR23) |
| `OldDepositAmount` | numeric(18,2) |  | Có |  | Mức cọc trước khi đổi |
| `NewDepositAmount` | numeric(18,2) |  | Có |  | Mức cọc mới |
| `Note` | text |  | Có |  | Ghi chú hoặc nội dung hai bên thỏa thuận |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |

#### Bảng `ContractOccupants`

Lớp: `ContractOccupant` trong `Models/Entities/ContractOccupant.cs`. Chức năng BFD: 3.2.1, 3.2.2.

- **Mục đích:** Người ở cùng của hợp đồng.
- **Nơi đọc, ghi:** OccupantService; Contract.OccupantCountOn() đếm người cho dịch vụ tính theo người.
- **Tham chiếu tới:** `ContractId` → `Contracts` (Restrict); `TenantId` → `Tenants` (Restrict).
- **Khi thêm, sửa, xóa:** Rời đi thì ghi MoveOutDate, không xóa (BR13). Sửa ngày ở làm đổi số người của các hóa đơn lập sau.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `ContractId` | integer | FK → Contracts.Id (Restrict) | Không |  | Hợp đồng |
| `TenantId` | integer | FK → Tenants.Id (Restrict) | Không |  | Người ở cùng (hồ sơ trong Tenants), không gồm người đứng tên |
| `MoveInDate` | timestamp |  | Không |  | Ngày đến ở |
| `MoveOutDate` | timestamp |  | Có |  | Ngày rời đi; trống là còn ở. Ngày đi vẫn tính là còn ở (BR13) |

#### Bảng `HeldMoneyEntries`

Lớp: `HeldMoneyEntry` trong `Models/Entities/HeldMoneyEntry.cs`. Chức năng BFD: 4.2.1, 4.2.2, 4.2.3.

- **Mục đích:** Sổ tiền giữ hộ khách: cọc và tạm ứng (BR54). Đây chưa phải doanh thu.
- **Nơi đọc, ghi:** HeldMoneyService (thu, hủy), InvoiceService (trừ tạm ứng, trả lại khi hủy hóa đơn), ContractService.TerminateAsync (tất toán).
- **Tham chiếu tới:** `ContractId` → `Contracts` (Restrict); `InvoiceId` → `Invoices` (Restrict).
- **Khi thêm, sửa, xóa:** Không xóa; ghi nhầm thì hủy kèm lý do. Dòng do phần mềm tự ghi không hủy riêng được.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `ContractId` | integer | FK → Contracts.Id (Restrict) | Không |  | Hợp đồng |
| `Fund` | integer |  | Không |  | Quỹ tiền: cọc hay tạm ứng, xem bảng mã HeldMoneyFund |
| `Kind` | integer |  | Không |  | Loại dòng, xem bảng mã HeldMoneyKind |
| `Amount` | numeric(18,2) |  | Không |  | Số tiền; dương là nhận thêm, âm là trừ đi. Số đang giữ = tổng các dòng chưa hủy |
| `Date` | timestamp |  | Không |  | Ngày nhận hoặc ngày trừ |
| `Method` | integer |  | Có |  | Hình thức nhận tiền, xem bảng mã PaymentMethod; trống với dòng do phần mềm tự ghi |
| `TransactionCode` | text |  | Có |  | Mã giao dịch ngân hàng khi chuyển khoản, đã chuẩn hóa (bỏ khoảng trắng, viết hoa) |
| `Note` | text |  | Có |  | Ghi chú |
| `InvoiceId` | integer | FK → Invoices.Id (Restrict) | Có |  | Hóa đơn được trừ bằng tạm ứng (với Kind = TruVaoHoaDon) |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `CancelledAt` | timestamp |  | Có |  | Thời điểm hủy dòng ghi nhầm; trống là còn hiệu lực |
| `CancelReason` | text |  | Có |  | Lý do hủy (BR60) |

### Bàn giao và sửa chữa

#### Bảng `Handovers`

Lớp: `Handover` trong `Models/Entities/Handover.cs`. Chức năng BFD: 4.4.1, 2.3.2.

- **Mục đích:** Biên bản nhận phòng, trả phòng.
- **Nơi đọc, ghi:** HandoverService, HandoverPdfGenerator; ContractService.TerminateAsync đọc tiền đền.
- **Tham chiếu tới:** `ContractId` → `Contracts` (Restrict).
- **Được tham chiếu bởi:** `HandoverItems.HandoverId` (Cascade).
- **Ràng buộc duy nhất:** `"IX_Handovers_ContractId_Type"` trên ("ContractId", "Type").
- **Khi thêm, sửa, xóa:** Sửa được khi hợp đồng còn hiệu lực; mỗi lần lưu ghi lại toàn bộ dòng của biên bản. Hợp đồng kết thúc thì khóa.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `ContractId` | integer | FK → Contracts.Id (Restrict) | Không |  | Hợp đồng |
| `Type` | integer |  | Không |  | Nhận phòng hay trả phòng, xem bảng mã HandoverType. Mỗi hợp đồng tối đa một biên bản mỗi loại |
| `Date` | timestamp |  | Không |  | Ngày lập biên bản, không được ở tương lai |
| `ElectricityIndex` | numeric(18,2) |  | Có |  | Chỉ số điện ghi trên biên bản |
| `WaterIndex` | numeric(18,2) |  | Có |  | Chỉ số nước ghi trên biên bản |
| `Note` | text |  | Có |  | Ghi chú chung |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `UpdatedAt` | timestamp |  | Có |  | Thời điểm sửa gần nhất, trống nếu chưa sửa |

#### Bảng `HandoverItems`

Lớp: `HandoverItem` trong `Models/Entities/Handover.cs`. Chức năng BFD: 4.4.1, 2.3.2.

- **Mục đích:** Từng món đồ được kiểm trong biên bản.
- **Nơi đọc, ghi:** HandoverService.
- **Tham chiếu tới:** `AssetId` → `RoomAssets` (Restrict); `HandoverId` → `Handovers` (Cascade).
- **Khi thêm, sửa, xóa:** Xóa theo biên bản (Cascade). Lưu biên bản nhận phòng cập nhật tình trạng hiện tại của món đồ trong RoomAssets.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `HandoverId` | integer | FK → Handovers.Id (Cascade) | Không |  | Biên bản |
| `AssetId` | integer | FK → RoomAssets.Id (Restrict) | Có |  | Món đồ được kiểm (có thể trống nếu món đồ đã bị xóa hẳn) |
| `AssetName` | text |  | Không |  | Tên món đồ chép lại lúc kiểm, để sửa danh sách đồ về sau không làm đổi biên bản (BR45) |
| `Quantity` | integer |  | Không |  | Số cái lúc kiểm |
| `Condition` | integer |  | Không |  | Tình trạng lúc kiểm, xem bảng mã AssetCondition |
| `AffectedQuantity` | integer |  | Không |  | Số cái hỏng hoặc mất |
| `TenantAtFault` | boolean |  | Không |  | Biên bản trả phòng: hỏng, mất do khách, không phải hao mòn |
| `Compensation` | numeric(18,2) |  | Không |  | Tiền đền của dòng này |
| `Note` | text |  | Có |  | Ghi chú của món |

#### Bảng `Repairs`

Lớp: `Repair` trong `Models/Entities/Repair.cs`. Chức năng BFD: 8.1.1, 8.1.2, 8.1.3, 8.2.

- **Mục đích:** Một lần sửa chữa hoặc lắp thêm đồ.
- **Nơi đọc, ghi:** RepairService, RepairController; InvoiceService đọc chi phí khách chịu.
- **Tham chiếu tới:** `AssetId` → `RoomAssets` (Restrict); `RoomId` → `Rooms` (Restrict).
- **Được tham chiếu bởi:** `InvoiceDetails.RepairId` (Restrict).
- **Khi thêm, sửa, xóa:** Không xóa; hủy việc chưa xong kèm lý do. Chi phí đã vào hóa đơn thì không sửa kết quả được nữa.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `RoomId` | integer | FK → Rooms.Id (Restrict) | Không |  | Phòng |
| `AssetId` | integer | FK → RoomAssets.Id (Restrict) | Có |  | Món đồ được sửa; với việc lắp thêm thì nối vào món mới khi làm xong |
| `Kind` | integer |  | Không |  | Sửa chữa hay lắp thêm, xem bảng mã RepairKind |
| `Title` | text |  | Không |  | Việc cần làm |
| `Description` | text |  | Có |  | Mô tả thêm |
| `Source` | integer |  | Không |  | Ai báo, xem bảng mã RepairSource |
| `ReportedDate` | timestamp |  | Không |  | Ngày báo, không được ở tương lai |
| `Status` | integer |  | Không |  | Tình trạng, xem bảng mã RepairStatus |
| `WorkerName` | text |  | Có |  | Thợ được giao (8.1.2) |
| `WorkerPhone` | text |  | Có |  | Điện thoại thợ |
| `ScheduledDate` | timestamp |  | Có |  | Ngày hẹn thợ |
| `EstimatedCost` | numeric(18,2) |  | Có |  | Chi phí dự kiến |
| `CompletedDate` | timestamp |  | Có |  | Ngày làm xong |
| `ActualCost` | numeric(18,2) |  | Có |  | Chi phí thực tế |
| `Payer` | integer |  | Có |  | Bên chịu tiền, xem bảng mã RepairPayer. Khách chịu thì cộng vào hóa đơn kế tiếp (BR58) |
| `Result` | text |  | Có |  | Đã làm gì |
| `NewAssetName` | text |  | Có |  | Lắp thêm: tên món đồ mới |
| `NewAssetQuantity` | integer |  | Có |  | Lắp thêm: số lượng |
| `NewAssetValue` | numeric(18,2) |  | Có |  | Lắp thêm: tiền đền mỗi cái |
| `CancelReason` | text |  | Có |  | Lý do hủy việc |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `UpdatedAt` | timestamp |  | Có |  | Thời điểm sửa gần nhất, trống nếu chưa sửa |

### Điện, nước, dịch vụ

#### Bảng `ServiceTypes`

Lớp: `ServiceType` trong `Models/Entities/ServiceType.cs`. Chức năng BFD: 5.1.1.

- **Mục đích:** Danh mục dịch vụ của cơ sở và cách tính phí. Điện, nước có sẵn: điện theo đồng hồ, nước theo đồng hồ hoặc theo người (CR-09).
- **Nơi đọc, ghi:** ServiceTypeService, ServiceController; InvoiceService, MeterReadingService đọc đơn giá.
- **Tham chiếu tới:** `PropertyId` → `Properties` (Restrict).
- **Được tham chiếu bởi:** `ServicePrices.ServiceTypeId` (Restrict); `ServiceRegistrations.ServiceTypeId` (Restrict).
- **Ràng buộc duy nhất:** `"IX_ServiceTypes_PropertyId_Meter"` trên ("PropertyId", "Meter") WHERE ("Meter" IS NOT NULL).
- **Khi thêm, sửa, xóa:** Điện, nước không ngừng, không xóa được. Dịch vụ đã có hợp đồng dùng thì không xóa, không đổi cách tính, chỉ ngừng.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `PropertyId` | integer | FK → Properties.Id (Restrict) | Không |  | Cơ sở |
| `Name` | text |  | Không |  | Tên dịch vụ, không trùng trong cơ sở (kiểm tra ở ServiceTypeService) |
| `ChargeType` | integer |  | Không |  | Cách tính, xem bảng mã ServiceChargeType (BR30) |
| `Meter` | integer |  | Có |  | Chỉ có ở Điện (0) và Nước (1); mỗi cơ sở một dịch vụ cho mỗi loại. Với điện, nước, cột ChargeType luôn là 0; nước tính theo đồng hồ hay theo người do ServicePrices.ChargeType quyết định (CR-09) |
| `Unit` | text |  | Không |  | Đơn vị hiển thị: số, phòng, người, xe… |
| `AutoAddToNewContracts` | boolean |  | Không |  | true thì hợp đồng mới tự được đăng ký dịch vụ này |
| `IsActive` | boolean |  | Không |  | false là đã ngừng; hợp đồng không đăng ký mới được |
| `SortOrder` | integer |  | Không |  | Thứ tự hiển thị: 1 điện, 2 nước, 3 dịch vụ chung, 10 dịch vụ thêm sau |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |

#### Bảng `ServicePrices`

Lớp: `ServicePrice` trong `Models/Entities/ServiceType.cs`. Chức năng BFD: 5.1.2.

- **Mục đích:** Đơn giá theo ngày áp dụng (BR31); với nước kèm cách tính (CR-09).
- **Nơi đọc, ghi:** ServiceTypeService.AddPriceAsync, DeletePriceAsync; ServiceType.PriceOn(), ChargeTypeOn(), IsMeteredOn().
- **Tham chiếu tới:** `ServiceTypeId` → `ServiceTypes` (Restrict).
- **Khi thêm, sửa, xóa:** Chỉ xóa được mức giá chưa tới ngày áp dụng. Mức đã áp dụng có thể đã vào hóa đơn nên giữ nguyên.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `ServiceTypeId` | integer | FK → ServiceTypes.Id (Restrict) | Không |  | Dịch vụ |
| `Price` | numeric(18,2) |  | Không |  | Đơn giá: mỗi số, mỗi người, mỗi phòng hoặc mỗi đơn vị tùy cách tính |
| `EffectiveDate` | timestamp |  | Không |  | Áp dụng từ ngày. Giá khởi tạo dùng ngày 01/01/2000. Hóa đơn lấy mức có ngày lớn nhất không sau ngày chốt chỉ số (BR31) |
| `Note` | text |  | Có |  | Ghi chú, ví dụ lý do đổi giá |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |
| `ChargeType` | integer |  | Có |  | Chỉ dùng cho nước: 0 theo đồng hồ, 2 theo số người ở, từ ngày áp dụng của dòng này (CR-09). Để trống là theo đồng hồ. Dịch vụ khác để trống |

#### Bảng `ServiceRegistrations`

Lớp: `ServiceRegistration` trong `Models/Entities/ServiceType.cs`. Chức năng BFD: 5.1.3.

- **Mục đích:** Hợp đồng dùng dịch vụ nào, từ ngày nào, số lượng bao nhiêu.
- **Nơi đọc, ghi:** ServiceTypeService.RegisterAsync, EndRegistrationAsync; ContractService.CreateAsync tự đăng ký dịch vụ đánh dấu tự thêm.
- **Tham chiếu tới:** `ContractId` → `Contracts` (Restrict); `ServiceTypeId` → `ServiceTypes` (Restrict).
- **Khi thêm, sửa, xóa:** Không xóa; thôi dùng thì ghi EndDate. Đổi số lượng phải thôi dùng rồi đăng ký lại.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `ContractId` | integer | FK → Contracts.Id (Restrict) | Không |  | Hợp đồng dùng dịch vụ |
| `ServiceTypeId` | integer | FK → ServiceTypes.Id (Restrict) | Không |  | Dịch vụ |
| `Quantity` | integer |  | Không |  | Số lượng, chỉ dùng khi cách tính là theo số lượng |
| `StartDate` | timestamp |  | Không |  | Dùng từ ngày |
| `EndDate` | timestamp |  | Có |  | Dùng đến hết ngày; trống là đang dùng |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |

#### Bảng `MeterReadings`

Lớp: `MeterReading` trong `Models/Entities/MeterReading.cs`. Chức năng BFD: 5.2.1, 5.2.2, 5.2.5.

- **Mục đích:** Chỉ số điện, nước mỗi kỳ.
- **Nơi đọc, ghi:** MeterReadingService, MeterReadingRepository; InvoiceService đọc để lập hóa đơn.
- **Tham chiếu tới:** `ContractId` → `Contracts` (Restrict).
- **Được tham chiếu bởi:** `MeterReadingAdjustments.MeterReadingId` (Restrict).
- **Ràng buộc duy nhất:** `"IX_MeterReadings_ContractId_Period"` trên ("ContractId", "Period").
- **Khi thêm, sửa, xóa:** Không xóa. Sửa theo BR35: chỉ lần ghi gần nhất của phòng, kỳ chưa có hóa đơn hiệu lực, phải ghi lý do.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `ContractId` | integer | FK → Contracts.Id (Restrict) | Không |  | Hợp đồng của khách đang ở khi ghi. Phòng lấy qua hợp đồng |
| `Period` | text |  | Không |  | Kỳ dạng yyyy-MM, ví dụ 2026-12 |
| `ElectricityOld` | numeric(18,2) |  | Không |  | Số điện cũ = số điện mới của lần ghi gần nhất trước đó của phòng (BR32) |
| `ElectricityNew` | numeric(18,2) |  | Không |  | Số điện mới, không nhỏ hơn số cũ (BR33) |
| `WaterOld` | numeric(18,2) |  | Không |  | Số nước cũ |
| `WaterNew` | numeric(18,2) |  | Không |  | Số nước mới |
| `RecordedAt` | timestamp |  | Không |  | Ngày giờ ghi, cũng là ngày chốt chỉ số: đơn giá và số người ở lấy theo ngày này (BR14, BR31) |

#### Bảng `MeterReadingAdjustments`

Lớp: `MeterReadingAdjustment` trong `Models/Entities/MeterReadingAdjustment.cs`. Chức năng BFD: 5.2.2.

- **Mục đích:** Lịch sử sửa chỉ số ghi sai: số trước khi sửa và lý do (BR35).
- **Nơi đọc, ghi:** MeterReadingService.AdjustAsync.
- **Tham chiếu tới:** `MeterReadingId` → `MeterReadings` (Restrict).
- **Khi thêm, sửa, xóa:** Chỉ thêm.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `MeterReadingId` | integer | FK → MeterReadings.Id (Restrict) | Không |  | Lần ghi được sửa |
| `OldElectricityOld` | numeric(18,2) |  | Không |  | Số điện cũ trước khi sửa |
| `OldElectricityNew` | numeric(18,2) |  | Không |  | Số điện mới trước khi sửa |
| `OldWaterOld` | numeric(18,2) |  | Không |  | Số nước cũ trước khi sửa |
| `OldWaterNew` | numeric(18,2) |  | Không |  | Số nước mới trước khi sửa |
| `Reason` | text |  | Không |  | Lý do sửa, bắt buộc (BR35) |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |

### Hóa đơn và thanh toán

#### Bảng `Invoices`

Lớp: `Invoice` trong `Models/Entities/Invoice.cs`. Chức năng BFD: 6.1.1, 6.1.3, 6.1.5, 6.1.6, 6.3.x.

- **Mục đích:** Hóa đơn (phiếu tính tiền) định kỳ của một hợp đồng.
- **Nơi đọc, ghi:** InvoiceService, InvoiceRepository; PaymentService cập nhật PaidAmount, Status.
- **Tham chiếu tới:** `ContractId` → `Contracts` (Restrict).
- **Được tham chiếu bởi:** `HeldMoneyEntries.InvoiceId` (Restrict); `InvoiceDetails.InvoiceId` (Cascade); `Payments.InvoiceId` (Restrict).
- **Ràng buộc duy nhất:** `"IX_Invoices_ContractId_Period"` trên ("ContractId", "Period") WHERE ("Status" <> 3).
- **Khi thêm, sửa, xóa:** Không xóa. Hủy thì Status = 3, chỉ hủy được khi chưa thu đồng nào; tạm ứng đã trừ được trả lại sổ. Hủy xong lập lại được hóa đơn cùng kỳ.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `InvoiceCode` | text |  | Không |  | Mã hóa đơn HD{yyyyMM}-{mã phòng}-{Id}, ví dụ HD202612-P101-4 |
| `ContractId` | integer | FK → Contracts.Id (Restrict) | Không |  | Hợp đồng |
| `Period` | text |  | Không |  | Kỳ hóa đơn yyyy-MM |
| `PreviousDebtAmount` | numeric(18,2) |  | Không |  | Nợ các kỳ trước tại lúc lập, chỉ để in cho khách biết, không cộng vào tổng (BR40) |
| `AdvanceDeducted` | numeric(18,2) |  | Không |  | Tạm ứng đã trừ vào tiền phòng kỳ này (BR19) |
| `TotalAmount` | numeric(18,2) |  | Không |  | Tổng phải thu của kỳ = phát sinh + phí khác − giảm trừ − tạm ứng đã trừ |
| `PaidAmount` | numeric(18,2) |  | Không |  | Tổng đã thu từ các khoản thu chưa hủy |
| `Status` | integer |  | Không |  | Trạng thái, xem bảng mã InvoiceStatus |
| `DueDate` | timestamp |  | Không |  | Hạn thanh toán, cố định 10 ngày sau lúc lập (BR41) |
| `CreatedAt` | timestamp |  | Không |  | Thời điểm tạo bản ghi, giờ Việt Nam (DateTime.Now) |

#### Bảng `InvoiceDetails`

Lớp: `InvoiceDetail` trong `Models/Entities/InvoiceDetail.cs`. Chức năng BFD: 6.1.1, 6.1.6.

- **Mục đích:** Các dòng của hóa đơn: tiền phòng, điện, nước, từng dịch vụ, sửa chữa, phí khác, giảm trừ.
- **Nơi đọc, ghi:** InvoiceService.ConfirmBatchAsync tạo; InvoicePdfGenerator, Views/Invoice/Details.cshtml đọc.
- **Tham chiếu tới:** `InvoiceId` → `Invoices` (Cascade); `RepairId` → `Repairs` (Restrict).
- **Khi thêm, sửa, xóa:** Tạo một lần cùng hóa đơn, không sửa. Xóa theo hóa đơn (Cascade), nhưng phần mềm không xóa hóa đơn.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `InvoiceId` | integer | FK → Invoices.Id (Cascade) | Không |  | Hóa đơn |
| `ItemType` | integer |  | Không |  | Loại dòng, xem bảng mã InvoiceItemType |
| `OldValue` | numeric(18,2) |  | Có |  | Chỉ số cũ (dòng điện, nước) |
| `NewValue` | numeric(18,2) |  | Có |  | Chỉ số mới (dòng điện, nước) |
| `Quantity` | numeric(18,2) |  | Không |  | Số lượng: số điện, số nước, số người hoặc số lượng dịch vụ; 1 với các dòng khác |
| `UnitPrice` | numeric(18,2) |  | Không |  | Đơn giá tại ngày chốt, chép vào hóa đơn nên đổi giá về sau không ảnh hưởng |
| `Amount` | numeric(18,2) |  | Không |  | Thành tiền của dòng |
| `Note` | text |  | Có |  | Tên dịch vụ (dòng dịch vụ), nội dung phí khác, giảm trừ, sửa chữa |
| `RepairId` | integer | FK → Repairs.Id (Restrict) | Có |  | Lần sửa chữa khách chịu được tính ở dòng này |

#### Bảng `Payments`

Lớp: `Payment` trong `Models/Entities/Payment.cs`. Chức năng BFD: 6.2.1, 6.2.3, 6.2.4, 6.2.5.

- **Mục đích:** Các lần thu tiền của hóa đơn.
- **Nơi đọc, ghi:** PaymentService, PaymentController; InvoiceService.GetDebtorsAsync đọc.
- **Tham chiếu tới:** `InvoiceId` → `Invoices` (Restrict).
- **Ràng buộc duy nhất:** `"IX_Payments_TransactionCode"` trên ("TransactionCode") WHERE (("TransactionCode" IS NOT NULL) AND ("CancelledAt" IS NULL)).
- **Khi thêm, sửa, xóa:** Không xóa; ghi nhầm thì hủy kèm lý do, hóa đơn được tính lại số đã thu. Mã giao dịch của khoản đã hủy được dùng lại.

| Tên cột | Kiểu dữ liệu | PK/FK | Rỗng | Mặc định | Ý nghĩa nghiệp vụ |
|---|---|---|---|---|---|
| `Id` | integer | PK | Không | tự tăng (identity) | Khóa chính, số tự tăng |
| `InvoiceId` | integer | FK → Invoices.Id (Restrict) | Không |  | Hóa đơn được thu |
| `Amount` | numeric(18,2) |  | Không |  | Số tiền thu, lớn hơn 0 và không vượt số còn thiếu (BR47) |
| `PaymentDate` | timestamp |  | Không |  | Ngày nhận tiền, không được ở tương lai |
| `Note` | text |  | Có |  | Ghi chú |
| `CancelReason` | text |  | Có |  | Lý do hủy, bắt buộc (BR52) |
| `CancelledAt` | timestamp |  | Có |  | Thời điểm hủy khoản thu ghi nhầm |
| `Method` | integer |  | Không | `2` | Hình thức, xem bảng mã PaymentMethod. Khoản thu có trước khi lưu hình thức được ghi 2 (chưa rõ) |
| `TransactionCode` | text |  | Có |  | Mã giao dịch ngân hàng; bắt buộc khi chuyển khoản, không trùng giữa các khoản chưa hủy (BR50) |

## 7.3. ERD

Sơ đồ dưới đây sinh tự động từ khóa ngoại thật của database, nên không có quan hệ nào không tồn tại. Mỗi thực thể chỉ hiện khóa chính, khóa ngoại và vài cột nghiệp vụ chính; đủ cột xem mục 7.2. Bản sửa được: [`assets/diagrams/ERD.mmd`](assets/diagrams/ERD.mmd) (mở bằng trình xem Mermaid, ví dụ GitHub hoặc mermaid.live).

Ký hiệu: `||--o{` là một - nhiều, dòng con bắt buộc có cha; `|o--o{` là cha có thể trống (khóa ngoại cho phép NULL).

```mermaid
erDiagram
    CONTRACTS ||--o{ CONTRACTCHANGES : "có"
    CONTRACTS ||--o{ CONTRACTOCCUPANTS : "có"
    TENANTS ||--o{ CONTRACTOCCUPANTS : "ở cùng"
    ROOMS ||--o{ CONTRACTS : "cho thuê"
    TENANTS ||--o{ CONTRACTS : "đứng tên"
    ROOMASSETS |o--o{ HANDOVERITEMS : "kiểm món"
    HANDOVERS ||--o{ HANDOVERITEMS : "có"
    CONTRACTS ||--o{ HANDOVERS : "có"
    CONTRACTS ||--o{ HELDMONEYENTRIES : "có"
    INVOICES |o--o{ HELDMONEYENTRIES : "trừ vào"
    INVOICES ||--o{ INVOICEDETAILS : "có"
    REPAIRS |o--o{ INVOICEDETAILS : "tính phí"
    CONTRACTS ||--o{ INVOICES : "có"
    METERREADINGS ||--o{ METERREADINGADJUSTMENTS : "có"
    CONTRACTS ||--o{ METERREADINGS : "có"
    INVOICES ||--o{ PAYMENTS : "có"
    ROOMASSETS |o--o{ REPAIRS : "sửa món"
    ROOMS ||--o{ REPAIRS : "sửa tại"
    ROOMS ||--o{ ROOMASSETS : "chứa"
    PROPERTIES ||--o{ ROOMS : "có"
    SERVICETYPES ||--o{ SERVICEPRICES : "có"
    CONTRACTS ||--o{ SERVICEREGISTRATIONS : "có"
    SERVICETYPES ||--o{ SERVICEREGISTRATIONS : "có"
    PROPERTIES ||--o{ SERVICETYPES : "cung cấp"
    CONTRACTCHANGES {
        int Id PK
        int ContractId FK
        int Type
        timestamp NewEndDate
        decimal NewRentPrice
    }
    CONTRACTOCCUPANTS {
        int Id PK
        int ContractId FK
        int TenantId FK
        timestamp MoveInDate
        timestamp MoveOutDate
    }
    CONTRACTS {
        int Id PK
        int RoomId FK
        int TenantId FK
        timestamp StartDate
        timestamp EndDate
        int Status
        int RenewalStatus
    }
    DATAPROTECTIONKEYS {
        int Id PK
        string FriendlyName
    }
    HANDOVERITEMS {
        int Id PK
        int HandoverId FK
        int AssetId FK
        string AssetName
        int Condition
        decimal Compensation
    }
    HANDOVERS {
        int Id PK
        int ContractId FK
        int Type
        timestamp Date
    }
    HELDMONEYENTRIES {
        int Id PK
        int ContractId FK
        int Fund
        int Kind
        decimal Amount
        int InvoiceId FK
        timestamp CancelledAt
    }
    INVOICEDETAILS {
        int Id PK
        int InvoiceId FK
        int ItemType
        decimal Quantity
        decimal UnitPrice
        decimal Amount
        int RepairId FK
    }
    INVOICES {
        int Id PK
        string InvoiceCode
        int ContractId FK
        string Period
        decimal TotalAmount
        decimal PaidAmount
        int Status
    }
    METERREADINGADJUSTMENTS {
        int Id PK
        int MeterReadingId FK
        string Reason
    }
    METERREADINGS {
        int Id PK
        int ContractId FK
        string Period
        decimal ElectricityNew
        decimal WaterNew
        timestamp RecordedAt
    }
    PAYMENTS {
        int Id PK
        int InvoiceId FK
        decimal Amount
        timestamp CancelledAt
        int Method
        string TransactionCode
    }
    PROPERTIES {
        int Id PK
        string BankBin
        string Name
    }
    REPAIRS {
        int Id PK
        int RoomId FK
        int AssetId FK
        int Kind
        int Status
        decimal ActualCost
        int Payer
    }
    ROOMASSETS {
        int Id PK
        int RoomId FK
        string Name
        int Condition
        timestamp RemovedDate
    }
    ROOMS {
        int Id PK
        string RoomCode
        int Status
        int PropertyId FK
    }
    SERVICEPRICES {
        int Id PK
        int ServiceTypeId FK
        decimal Price
        timestamp EffectiveDate
    }
    SERVICEREGISTRATIONS {
        int Id PK
        int ContractId FK
        int ServiceTypeId FK
        int Quantity
        timestamp StartDate
        timestamp EndDate
    }
    SERVICETYPES {
        int Id PK
        int PropertyId FK
        string Name
        int ChargeType
        int Meter
    }
    TENANTS {
        int Id PK
        string FullName
        string IdentityCardNumber
    }
    USERS {
        int Id PK
        string Username
        bool MustChangePassword
    }
```

Các quan hệ đặc biệt cần lưu ý khi đọc sơ đồ:

| Quan hệ | Loại | Ràng buộc thêm |
|---|---|---|
| `Rooms` – `Contracts` | 1 – N theo thời gian | Tối đa một hợp đồng `Status = 0` mỗi phòng (`IX_Contracts_RoomId_Active`) |
| `Contracts` – `Handovers` | 1 – tối đa 2 | Duy nhất theo (`ContractId`, `Type`): một biên bản nhận, một biên bản trả |
| `Contracts` – `MeterReadings` | 1 – N | Duy nhất theo (`ContractId`, `Period`): mỗi hợp đồng mỗi kỳ một lần ghi |
| `Contracts` – `Invoices` | 1 – N | Duy nhất theo (`ContractId`, `Period`) trừ hóa đơn đã hủy (`Status <> 3`) |
| `Contracts` – `Tenants` qua `ContractOccupants` | N – N | Bảng nối có ngày đến, ngày đi |
| `Contracts` – `ServiceTypes` qua `ServiceRegistrations` | N – N | Bảng nối có ngày bắt đầu, ngày thôi dùng, số lượng |
| `Properties` – `ServiceTypes` có `Meter` | 1 – tối đa 1 mỗi loại đồng hồ | `IX_ServiceTypes_PropertyId_Meter` có điều kiện `Meter IS NOT NULL` |
| `Payments.TransactionCode` | | Duy nhất giữa các khoản chưa hủy (`IX_Payments_TransactionCode`). Mã của khoản thu và mã của tiền cọc, tạm ứng được kiểm tra chéo trong `PaymentService`, `HeldMoneyService` |

Không có quan hệ 1 – 1 thuần trong schema hiện tại.

## 7.4. Vòng đời dữ liệu

### Phòng (`Rooms`)

```mermaid
stateDiagram-v2
    [*] --> Trong: Thêm phòng
    Trong --> DangThue: Lập hợp đồng (BR05)
    DangThue --> Trong: Thanh lý hợp đồng (BR06)
    Trong --> DangSuaChua: Đổi tay
    DangSuaChua --> Trong: Đổi tay
    Trong --> NgungSuDung: Ngừng sử dụng (đã từng có hợp đồng)
    NgungSuDung --> Trong: Dùng lại
    Trong --> [*]: Xóa (chỉ khi chưa từng có hợp đồng)
```

Trạng thái Đang thuê chỉ do hợp đồng đặt và gỡ (`ContractService.CreateAsync`, `TerminateAsync`). Màn hình sửa phòng bỏ qua giá trị Đang thuê gửi lên (sửa lỗi L8, `RoomService.UpdateAsync`).

### Khách thuê (`Tenants`)

Tạo ở trang Khách thuê hoặc ngay trong form thêm người ở cùng. Không có trạng thái và không bị xóa. Một hồ sơ có thể đứng tên nhiều hợp đồng và ở cùng ở nhiều hợp đồng khác nhau theo thời gian (BR12). Trùng số CCCD thì hệ thống cảnh báo và chưa lưu (`TenantService.SaveAsync` trả về hồ sơ trùng).

### Hợp đồng (`Contracts`)

```mermaid
stateDiagram-v2
    [*] --> HieuLuc: Lập hợp đồng
    HieuLuc --> HieuLuc: Gia hạn, đổi điều khoản (ghi ContractChanges)
    HieuLuc --> KhongGiaHan: Xác nhận không gia hạn (RenewalStatus = 2)
    KhongGiaHan --> HieuLuc: Gia hạn (RenewalStatus về 0)
    KhongGiaHan --> KetThuc: Trả phòng
    HieuLuc --> KetThuc: Trả phòng
    KetThuc --> [*]
```

Ngoài trạng thái lưu trong bảng, giao diện còn tính trạng thái hiển thị "sắp hết hạn" (còn từ 30 ngày trở xuống) và "quá hạn" từ `EndDate` (`DisplayText.ContractTag`). Hợp đồng quá hạn vẫn hiệu lực và vẫn lập hóa đơn (BR21).

### Tiền cọc và tạm ứng (`HeldMoneyEntries`)

1. Lập hợp đồng chỉ ghi **mức thỏa thuận** (`DepositAmount`, `AdvanceAmount`), chưa ghi tiền.
2. Khách nộp: dòng `Kind = Thu`, số dương. Không ghi vượt mức thỏa thuận.
3. Sau khi xác nhận không gia hạn, mỗi lần lập hóa đơn trừ tạm ứng vào tiền phòng: dòng `Kind = TruVaoHoaDon`, số âm, có `InvoiceId` (BR19).
4. Hủy hóa đơn đó thì dòng trừ được hủy theo, số dư trở lại.
5. Trả phòng: mỗi quỹ còn số dư có một dòng `Kind = TraPhong` âm bằng số dư, đưa số đang giữ về 0.
6. Ghi nhầm ở bước 2 thì hủy kèm lý do; dòng do phần mềm tự ghi (bước 3, 5) không hủy riêng được.

Số đang giữ của mỗi quỹ = tổng `Amount` các dòng chưa hủy (`Contract.DepositHeld`, `AdvanceHeld`).

### Chỉ số điện nước (`MeterReadings`)

1. Ghi theo kỳ ở trang Điện nước. Số cũ không nhận từ trình duyệt mà máy chủ tự lấy lại từ lần ghi gần nhất **của phòng** trước kỳ đó, kể cả lần ghi của khách trước (BR32, sửa L9 và L10).
2. Lần ghi đầu tiên của phòng mới cho nhập số cũ.
3. Sửa ghi sai: chỉ lần ghi gần nhất của phòng, kỳ chưa có hóa đơn hiệu lực; số trước khi sửa và lý do được lưu vào `MeterReadingAdjustments` (BR35).
4. Không có chức năng xóa lần ghi.

### Hóa đơn (`Invoices`, `InvoiceDetails`)

```mermaid
stateDiagram-v2
    [*] --> ChuaThu: Lập hóa đơn (cần chỉ số của kỳ, BR36)
    ChuaThu --> ThuMotPhan: Thu một phần
    ThuMotPhan --> DaThuDu: Thu đủ
    ChuaThu --> DaThuDu: Thu đủ
    DaThuDu --> ThuMotPhan: Hủy khoản thu ghi nhầm
    ThuMotPhan --> ChuaThu: Hủy hết khoản thu
    ChuaThu --> Cancelled: Hủy hóa đơn (chỉ khi chưa thu đồng nào)
    Cancelled --> [*]
```

Hủy xong có thể lập lại hóa đơn cho cùng kỳ, vì index duy nhất bỏ qua hóa đơn đã hủy. Trạng thái được tính lại theo `PaidAmount` mỗi khi thu hoặc hủy khoản thu (`PaymentService`).

### Thanh toán (`Payments`)

Mỗi lần thu là một dòng, gắn với đúng một hóa đơn. Chưa có phân bổ một lần trả cho nhiều hóa đơn (BR48, Đợt 4). Ghi nhầm thì hủy kèm lý do: `CancelledAt`, `CancelReason` được ghi, `Invoices.PaidAmount` bị trừ lại.

### Công nợ

Không có bảng riêng. Công nợ được **tính** mỗi lần xem: tổng (`TotalAmount` − `PaidAmount`) của các hóa đơn chưa hủy và chưa thu đủ (`InvoiceService.GetDebtorsAsync`, `DashboardService`). Nợ kỳ trước in trên hóa đơn mới (`PreviousDebtAmount`) chỉ để khách biết, không cộng vào tổng nên không bị tính hai lần (BR40, BR53, sửa L1).

## 7.5. Quy tắc bảo toàn dữ liệu và rủi ro

### Cách hệ thống đang xử lý

| Tình huống | Cách xử lý hiện tại | Bằng chứng |
|---|---|---|
| Xóa dữ liệu | Hợp đồng, hóa đơn, khoản thu, tiền cọc, chỉ số, sửa chữa không có chức năng xóa; chỉ kết thúc hoặc hủy kèm lý do. Chỉ xóa được: phòng chưa từng có hợp đồng, món đồ chưa xuất hiện ở biên bản hay sửa chữa, dịch vụ chưa ai dùng, mức giá chưa tới ngày áp dụng | `RoomService.DeleteAsync`, `AssetService.RemoveAsync`, `ServiceTypeService.DeleteAsync`, `DeletePriceAsync` |
| Dữ liệu lịch sử | Gia hạn, đổi điều khoản, người ở cùng, sửa chỉ số đều thêm dòng lịch sử thay vì ghi đè | `ContractChanges`, `ContractOccupants.MoveOutDate`, `MeterReadingAdjustments` |
| Dữ liệu liên kết | Hầu hết khóa ngoại là Restrict. Ba khóa ngoại Cascade xem bảng rủi ro | Mục 7.2 |
| Trùng lặp | Mã phòng, hợp đồng hiệu lực mỗi phòng, hóa đơn mỗi kỳ, chỉ số mỗi kỳ, mã giao dịch, biên bản mỗi loại đều có index duy nhất. Số CCCD trùng được cảnh báo ở tầng ứng dụng, database không chặn | Mục 7.3; `TenantService.SaveAsync` |
| Hóa đơn đã thanh toán | Không hủy được khi đã có khoản thu. Muốn sửa phải hủy khoản thu, hủy hóa đơn rồi lập lại (BR44) | `InvoiceService.CancelAsync` |
| Hợp đồng đã kết thúc | Không ghi thêm tiền, không thêm người ở, không sửa biên bản, không đăng ký dịch vụ | `GetActiveAsync` trong các service |
| Thay đổi giá thuê | Ghi `ContractChanges`, áp dụng từ tháng hiệu lực; hóa đơn đã lập giữ số tiền cũ vì dòng tiền phòng chép số tiền | `Contract.RentPriceFor`, `InvoiceDetails.Amount` |
| Thay đổi đơn giá dịch vụ | Thêm mức giá mới có ngày áp dụng; hóa đơn đã lập chép đơn giá vào `InvoiceDetails.UnitPrice` nên không đổi | `ServiceType.PriceOn`; kiểm thử TC-123 |
| Đổi cách tính nước | Thêm mức giá nước có cách tính mới và ngày áp dụng. Lần ghi chỉ số có ngày ghi từ ngày đó tính theo cách mới; khi tính theo người, `MeterReadings.WaterNew` = `WaterOld` và dòng nước của hóa đơn không có số cũ, số mới, `Quantity` là số người. Hóa đơn đã lập không đổi | `ServiceType.IsMeteredOn`, `InvoiceService.CalculateInvoiceAmounts`; kiểm thử TC-173..186 |

### Rủi ro mất dữ liệu hoặc sai lệch

| Mã | Rủi ro | Mức | Bằng chứng | Đề xuất |
|---|---|---|---|---|
| DB-01 | Khóa ngoại `Contracts.RoomId` và `Contracts.TenantId` là Cascade vì chưa cấu hình trong `ApplicationDbContext` (EF mặc định Cascade với khóa bắt buộc). Xóa trực tiếp một phòng hoặc khách trong database sẽ xóa luôn hợp đồng; hợp đồng có hóa đơn thì bị chặn bởi Restrict của `Invoices`, nhưng hợp đồng chưa có hóa đơn sẽ mất | Thấp: phần mềm không có chức năng xóa khách, và chặn xóa phòng đã có hợp đồng | `FK_Contracts_Rooms_RoomId`, `FK_Contracts_Tenants_TenantId` có `confdeltype = c` | Thêm `OnDelete(DeleteBehavior.Restrict)` cho hai quan hệ trong migration kế tiếp. Không xóa tay dữ liệu trong database |
| DB-02 | Hóa đơn không chép tên khách, mã phòng lúc lập; bản in hợp đồng đọc dữ liệu hiện tại. Sửa hồ sơ khách hay mã phòng làm đổi chứng từ in lại (trái BR45) | Trung bình | `Invoice.cs` không có cột tên khách; `ContractPdfGenerator` đọc `contract.Tenant` | Chép các trường in ấn vào hóa đơn, hợp đồng khi lập |
| DB-03 | Phí khác, giảm trừ nhập tay ở màn hình lập hóa đơn không được kiểm tra ở máy chủ. Giảm trừ lớn hơn tổng làm tổng hóa đơn âm (trái BR42). Nhập **số âm** thì tổng hóa đơn có tính số đó nhưng không có dòng chi tiết tương ứng (dòng chỉ được thêm khi số lớn hơn 0), nên tổng lệch với các dòng | Trung bình | `InvoiceService.ConfirmBatchAsync`: `finalTotal = row.TotalAmount + otherFee - discount`, rồi `if (otherFee > 0)`, `if (discount > 0)` mới thêm dòng; ô nhập trong `Views/Invoice/Preview.cshtml` không có `min` | Kiểm tra ở máy chủ: phí khác, giảm trừ không âm, tổng không âm. Trước khi sửa: nhắc người dùng không nhập số âm (tài liệu 09) |
| DB-04 | Trả phòng trừ nợ vào tiền hoàn nhưng các hóa đơn nợ vẫn ở trạng thái chưa thu, nên khách đã đi vẫn nằm trong danh sách công nợ (lỗi L3, BR27) | Cao | `ContractService.TerminateAsync` không cập nhật hóa đơn | Đợt 5: hóa đơn tất toán và ghi cấn trừ cọc vào từng hóa đơn |
| DB-05 | Trả phòng không chốt chỉ số và không lập hóa đơn cuối (lỗi L3, BR25), nên điện nước và tiền phòng của những ngày cuối có thể bị bỏ sót | Cao | `ContractService.TerminateAsync` | Đợt 5 |
| DB-06 | Ngày giờ lưu không kèm múi giờ. Nếu máy chủ chạy sai múi giờ, ngày ghi chỉ số, hạn thanh toán và mốc áp dụng giá lệch 7 giờ | Trung bình | Cột `timestamp without time zone`; mã dùng `DateTime.Now`, `DateTime.Today` | Giữ biến `TZ=Asia/Ho_Chi_Minh` trong Dockerfile; kiểm tra sau mỗi lần đổi nơi chạy |
| DB-07 | Chưa có nhật ký thao tác (1.3, BR60 phần nhật ký). Không tra được ai sửa gì, lúc nào, ngoài các bảng lịch sử riêng | Trung bình | Không có bảng kho D2 | GĐ2, Đợt 6 |
| DB-08 | Gói miễn phí của Neon chỉ khôi phục được trong khoảng thời gian ngắn; ứng dụng không tự sao lưu | Cao nếu mất dữ liệu | `docs/HUONG_DAN_DEPLOY.md` mục 5 | Sao lưu `pg_dump` hằng tháng, xem [10. Bảo trì](10_Maintenance_Guide.md) |

## 7.6. Bảng mã trạng thái

Các cột trạng thái lưu số nguyên. Bảng dưới lấy từ các enum trong `Models/Entities`. Khi đọc trực tiếp database, dùng bảng này để hiểu giá trị.

**`RoomStatus`** (`Models/Entities/RoomStatus.cs`), dùng ở Rooms.Status

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Trong` | Trống |
| 1 | `DangThue` | Đang thuê, do hợp đồng quyết định |
| 2 | `DangSuaChua` | Đang sửa chữa, đổi tay được |
| 3 | `NgungSuDung` | Ngừng sử dụng (phòng đã từng thuê, không xóa) |

**`ContractStatus`** (`Models/Entities/ContractStatus.cs`), dùng ở Contracts.Status

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Active` | Đang hiệu lực |
| 1 | `Ended` | Đã kết thúc (đã thanh lý) |

**`ContractRenewalStatus`** (`Models/Entities/ContractRenewStatus.cs`), dùng ở Contracts.RenewalStatus

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Pending` | Chưa quyết định |
| 1 | `Renewed` | Khai báo trong mã, hiện không được ghi |
| 2 | `NotRenewing` | Khách báo không gia hạn: tạm ứng bắt đầu trừ vào tiền phòng |

**`ContractChangeType`** (`Models/Entities/ContractChange.cs`), dùng ở ContractChanges.Type

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `GiaHan` | Gia hạn |
| 1 | `DoiDieuKhoan` | Đổi giá thuê hoặc mức cọc |

**`HeldMoneyFund`** (`Models/Entities/HeldMoneyEntry.cs`), dùng ở HeldMoneyEntries.Fund

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Coc` | Tiền cọc |
| 1 | `TamUng` | Tạm ứng |

**`HeldMoneyKind`** (`Models/Entities/HeldMoneyEntry.cs`), dùng ở HeldMoneyEntries.Kind

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Thu` | Khách nộp |
| 1 | `TruVaoHoaDon` | Tạm ứng trừ vào tiền phòng |
| 2 | `TraPhong` | Tất toán khi trả phòng |
| 3 | `DieuChinh` | Số dư chuyển từ dữ liệu cũ khi nâng cấp |

**`PaymentMethod`** (`Models/Entities/HeldMoneyEntry.cs`), dùng ở Payments.Method, HeldMoneyEntries.Method

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `TienMat` | Tiền mặt |
| 1 | `ChuyenKhoan` | Chuyển khoản |
| 2 | `ChuaRo` | Chưa rõ: khoản ghi trước khi phần mềm lưu hình thức thu |

**`HandoverType`** (`Models/Entities/Handover.cs`), dùng ở Handovers.Type

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `NhanPhong` | Biên bản nhận phòng |
| 1 | `TraPhong` | Biên bản trả phòng |

**`AssetCondition`** (`Models/Entities/RoomAsset.cs`), dùng ở RoomAssets.Condition, HandoverItems.Condition

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Tot` | Tốt |
| 1 | `Hong` | Hỏng |
| 2 | `Mat` | Mất |

**`RepairKind`** (`Models/Entities/Repair.cs`), dùng ở Repairs.Kind

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `SuaChua` | Sửa chữa |
| 1 | `LapThem` | Lắp thêm đồ mới |

**`RepairSource`** (`Models/Entities/Repair.cs`), dùng ở Repairs.Source

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `KhachBao` | Khách báo |
| 1 | `TuPhatHien` | Chủ nhà trọ tự phát hiện |

**`RepairStatus`** (`Models/Entities/Repair.cs`), dùng ở Repairs.Status

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `MoiGhi` | Chưa làm |
| 1 | `DangLam` | Đang làm (đã hẹn thợ) |
| 2 | `HoanThanh` | Đã xong |
| 3 | `DaHuy` | Đã hủy |

**`RepairPayer`** (`Models/Entities/Repair.cs`), dùng ở Repairs.Payer

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `ChuTro` | Chủ nhà trọ chịu |
| 1 | `Khach` | Khách chịu, cộng vào hóa đơn kế tiếp |

**`ServiceChargeType`** (`Models/Entities/ServiceType.cs`), dùng ở ServiceTypes.ChargeType, ServicePrices.ChargeType

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `TheoDongHo` | Theo đồng hồ (điện; nước khi tính theo đồng hồ) |
| 1 | `TheoPhong` | Theo phòng, mỗi tháng một khoản |
| 2 | `TheoNguoi` | Theo số người ở vào ngày chốt, gồm người đứng tên |
| 3 | `TheoSoLuong` | Theo số lượng ghi khi đăng ký |

**`MeterKind`** (`Models/Entities/ServiceType.cs`), dùng ở ServiceTypes.Meter

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Dien` | Điện |
| 1 | `Nuoc` | Nước |

**`InvoiceStatus`** (`Models/Entities/InvoiceStatus.cs`), dùng ở Invoices.Status

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `ChuaThu` | Chưa thu |
| 1 | `ThuMotPhan` | Thu một phần |
| 2 | `DaThuDu` | Đã thu đủ |
| 3 | `Cancelled` | Đã hủy |

**`InvoiceItemType`** (`Models/Entities/InvoiceStatus.cs`), dùng ở InvoiceDetails.ItemType

| Giá trị | Tên trong mã | Ý nghĩa |
|---|---|---|
| 0 | `Rent` | Tiền phòng |
| 1 | `Electricity` | Tiền điện |
| 2 | `Water` | Tiền nước |
| 3 | `Service` | Dịch vụ (tên ở cột Note) |
| 4 | `Other` | Phí khác nhập tay |
| 5 | `Discount` | Giảm trừ nhập tay |
| 6 | `Repair` | Sửa chữa khách chịu |
