# 08. Hướng dẫn cài đặt và chạy dự án

| Mục | Nội dung |
|---|---|
| Mục đích | Giúp một lập trình viên chưa từng làm với dự án cài đặt, cấu hình và chạy được website trên máy cá nhân |
| Đối tượng đọc | Lập trình viên mới |
| Phạm vi | Môi trường phát triển. Đưa lên máy chủ xem [`docs/HUONG_DAN_DEPLOY.md`](../HUONG_DAN_DEPLOY.md) và [10. Bảo trì](10_Maintenance_Guide.md) |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | `NhaTroManagement.csproj`, `Properties/launchSettings.json`, `Program.cs`, `Data/DatabaseSeeder.cs`, `Data/PostgresConnection.cs`, `Dockerfile` |

Tài liệu liên quan: [06. Kiến trúc](06_System_Architecture.md), [07. Cơ sở dữ liệu](07_Database_Documentation.md), [09. Hướng dẫn sử dụng](09_User_Manual.md), [10. Bảo trì](10_Maintenance_Guide.md), [11. Hướng dẫn lập trình viên](11_Developer_Guide.md), `docs/HUONG_DAN_DEPLOY.md`.

Các lệnh có thể **thay đổi hoặc xóa dữ liệu** được đánh dấu ⚠.

## 8.1. Yêu cầu môi trường

| Thành phần | Yêu cầu | Ghi chú |
|---|---|---|
| Hệ điều hành | Windows 10/11, Linux hoặc macOS | Chủ dự án dùng Windows; ứng dụng cũng đã chạy trên Linux (kiểm thử và Docker) |
| .NET SDK | **10.0** | Dự án nhắm `net10.0` |
| IDE | **Visual Studio 2026 (18.0) trở lên**, hoặc VS Code với C# Dev Kit, hoặc chỉ dùng dòng lệnh | Theo Microsoft, nhắm `net10.0` chỉ được hỗ trợ chính thức từ Visual Studio 2026; Visual Studio 2022 không dùng được cho dự án này ([learn.microsoft.com, bảng phiên bản SDK và Visual Studio](https://learn.microsoft.com/dotnet/core/porting/versioning-sdk-msbuild-vs)). Tệp solution dạng mới `.slnx` |
| PostgreSQL | Máy chủ PostgreSQL chạy được trên máy (đã thử với bản 16), hoặc một database trên Neon | Dự án **không** dùng SQL Server |
| Công cụ PostgreSQL | `psql`, `pg_dump` (đi kèm bộ cài PostgreSQL) hoặc pgAdmin | Để tạo database, sao lưu |
| Git | Bản bất kỳ | Kho: `https://github.com/jocyphm16/HomeStayManagement` (công khai) |
| Docker | Không bắt buộc | Chỉ cần nếu muốn dựng image giống máy chủ |

Gói NuGet được tải tự động khi build: `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0, `Microsoft.EntityFrameworkCore.Tools` 10.0.11, `QuestPDF` 2026.8.0, `QRCoder` 1.8.0. Thư viện giao diện (Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation) đã nằm sẵn trong `wwwroot/lib`, không cần npm.

## 8.2. Mở dự án

1. Lấy mã nguồn:

   ```
   git clone https://github.com/jocyphm16/HomeStayManagement.git
   cd HomeStayManagement
   ```

   Thư mục gốc của kho chính là thư mục dự án (có `NhaTroManagement.csproj`, `NhaTroManagement.slnx`, `Program.cs`).

2. **Visual Studio:** mở `NhaTroManagement.slnx`. Solution chỉ có một dự án nên dự án đó là startup project. Visual Studio tự restore gói.
   **Dòng lệnh:**

   ```
   dotnet restore
   dotnet build
   ```

3. Build thành công là đủ để sang bước cấu hình database. Một cảnh báo `MVC1004` ở `RepairController.cs` là đã biết (TD-13), không chặn chạy.

## 8.3. Cấu hình database

### Bước 1. Tạo database trên máy

Mở `psql` bằng tài khoản quản trị PostgreSQL, rồi chạy (đổi mật khẩu theo ý bạn):

```sql
-- ⚠ Tạo mới tài khoản và database. Không ảnh hưởng database khác.
CREATE ROLE nhatro_dev LOGIN PASSWORD 'mat-khau-rieng-cua-ban';
CREATE DATABASE nhatro OWNER nhatro_dev;
```

Có thể dùng luôn tài khoản `postgres` sẵn có thay cho `nhatro_dev`.

### Bước 2. Khai báo chuỗi kết nối

Ứng dụng đọc khóa `ConnectionStrings:DefaultConnection`. Tệp `appsettings.json` trong kho **không** có chuỗi kết nối, và `appsettings.Development.json` **không có trong kho** (đã gỡ ngày 22/12/2026 vì chứa mật khẩu, và nằm trong `.gitignore`). Chọn một trong hai cách:

**Cách A: User Secrets** (khuyên dùng, không ghi mật khẩu vào thư mục dự án). Dự án đã có `UserSecretsId`.

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=nhatro;Username=nhatro_dev;Password=mat-khau-rieng-cua-ban"
```

Trong Visual Studio: nhấp phải vào dự án, chọn **Manage User Secrets**, dán:

```json
{
  "ConnectionStrings:DefaultConnection": "Host=localhost;Port=5432;Database=nhatro;Username=nhatro_dev;Password=mat-khau-rieng-cua-ban"
}
```

**Cách B: tạo tệp `appsettings.Development.json`** ở thư mục dự án (tệp này bị Git bỏ qua):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=nhatro;Username=nhatro_dev;Password=mat-khau-rieng-cua-ban"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

Chuỗi dạng URL cũng dùng được, ví dụ chuỗi Neon `postgresql://user:pass@host/neondb?sslmode=require&channel_binding=require`; `Data/PostgresConnection.cs` tự chuyển đổi, và tự bỏ phần thừa nếu lỡ chép kèm `psql '...'`, dấu nháy hoặc `DATABASE_URL=`.

Không ghi chuỗi kết nối thật vào tài liệu, vào `appsettings.json`, hay gửi qua chat.

### Bước 3. Migration và dữ liệu khởi tạo

Không cần chạy `Update-Database`. Mỗi lần khởi động, `DatabaseSeeder.Run` tự:

1. ⚠ Áp dụng mọi migration còn thiếu (`Database.Migrate()`): tạo bảng ở lần đầu, nâng cấp bảng ở các lần sau. Các migration có bước chuyển dữ liệu cũ (tài liệu 07 mục 7.1).
2. Tạo tài khoản `admin` nếu chưa có tài khoản nào. Ở môi trường **Development**, mật khẩu ban đầu là `Admin@123` (hằng `LocalPassword` trong `DatabaseSeeder.cs`); ở môi trường khác phải đặt biến `AdminPassword`, nếu không ứng dụng dừng với thông báo "Chưa đặt biến môi trường AdminPassword…". Lần đăng nhập đầu luôn phải đổi mật khẩu.
3. Tạo cơ sở "Nhà trọ của tôi" và 3 dịch vụ nếu chưa có: Điện 3.800đ mỗi số, Nước 100.000đ mỗi người (CR-09), Dịch vụ chung 150.000đ mỗi phòng.

Dự án **không có** chức năng nạp dữ liệu mẫu (phòng, khách, hóa đơn mẫu). Muốn có dữ liệu để thử, nhập qua giao diện theo [09. Hướng dẫn sử dụng](09_User_Manual.md).

## 8.4. Chạy website

**Visual Studio:** chọn hồ sơ chạy `http` hoặc `https` trên thanh công cụ, bấm **F5** (có gỡ lỗi) hoặc **Ctrl+F5**. Trình duyệt tự mở.

**Dòng lệnh:**

```
dotnet run --launch-profile http
```

| Hồ sơ (`Properties/launchSettings.json`) | Địa chỉ | Môi trường |
|---|---|---|
| `http` | `http://localhost:5082` | Development |
| `https` | `https://localhost:7071` và `http://localhost:5082` | Development |

Địa chỉ thực tế cũng in ra cửa sổ console ở dòng `Now listening on: …`.

**Kiểm tra website hoạt động:**

1. Mở địa chỉ trên: thấy trang **Đăng nhập**.
2. Đăng nhập `admin` / `Admin@123`: bị chuyển tới trang **Đổi mật khẩu** (không có menu).
3. Đổi mật khẩu (ít nhất 8 ký tự): thấy trang **Ghi lại mã khôi phục**. Bấm **Tôi đã ghi lại mã**.
4. Thấy trang **Tổng quan** với menu bên trái: Tổng quan, Phòng, Khách thuê, Hợp đồng, Điện nước, Hóa đơn, Công nợ, Dịch vụ, Sửa chữa, Cấu hình, Tài khoản.
5. Mở **Dịch vụ**: có Điện, Nước, Dịch vụ chung với giá khởi tạo.

**Chạy giống máy chủ (tùy chọn):** đặt các biến môi trường như trên Render rồi chạy bản publish:

```
dotnet publish -c Release -o ./publish
```

Biến cần đặt: `ASPNETCORE_ENVIRONMENT=Production`, `ConnectionStrings__DefaultConnection=...`, `AdminPassword=...`, `ASPNETCORE_HTTP_PORTS=8080`, và trên Linux `TZ=Asia/Ho_Chi_Minh`. Thư mục `publish/` đã có trong `.gitignore`.

**Dựng bằng Docker (tùy chọn):**

```
docker build -t nhatro .
docker run --rm -p 8080:8080 -e PORT=8080 -e ConnectionStrings__DefaultConnection="..." -e AdminPassword="..." nhatro
```

Image này đã được Render dựng thành công ngày 22/12/2026. Trên máy cá nhân, nếu PostgreSQL chạy ở máy chủ (host) thì trong container dùng `host.docker.internal` thay cho `localhost`.

## 8.5. Các lỗi thường gặp khi cài đặt

| Lỗi | Nguyên nhân | Cách kiểm tra | Cách khắc phục |
|---|---|---|---|
| `NETSDK1045` hoặc thông báo SDK không hỗ trợ nhắm .NET 10.0 | Chưa cài .NET 10 SDK, hoặc dùng Visual Studio 2022 | `dotnet --list-sdks` | Cài .NET 10 SDK, dùng Visual Studio 2026 trở lên |
| Ứng dụng dừng: "Chưa cấu hình chuỗi kết nối PostgreSQL. Đặt biến môi trường ConnectionStrings__DefaultConnection." | Chưa làm bước 8.3.2, hoặc đặt sai tên khóa | Xem User Secrets hoặc `appsettings.Development.json` | Khai báo đúng `ConnectionStrings:DefaultConnection` (trong JSON) hoặc `ConnectionStrings__DefaultConnection` (biến môi trường, hai dấu gạch dưới) |
| Ứng dụng dừng: "Chuỗi kết nối PostgreSQL sai dạng…" | Giá trị không phải dạng `Host=...;` cũng không bắt đầu bằng `postgresql://` | Xem lại giá trị đã dán | Chép lại chuỗi đúng dạng |
| Ứng dụng dừng: "Chưa đặt biến môi trường AdminPassword…" | Chạy ở môi trường không phải Development mà database chưa có tài khoản | Xem `ASPNETCORE_ENVIRONMENT` | Chạy bằng hồ sơ `http`/`https` (Development), hoặc đặt `AdminPassword` |
| `Npgsql.NpgsqlException: Failed to connect` hoặc `Connection refused` | PostgreSQL chưa chạy, sai cổng | `pg_isready -h localhost -p 5432` | Khởi động dịch vụ PostgreSQL; sửa `Port` |
| `28P01: password authentication failed` | Sai tên đăng nhập hoặc mật khẩu database | Đăng nhập thử bằng `psql` | Sửa chuỗi kết nối |
| `3D000: database "nhatro" does not exist` | Chưa tạo database | `psql -l` | Làm bước 8.3.1 |
| Dòng đỏ `Failed executing DbCommand … __EFMigrationsHistory` ở lần chạy đầu | EF kiểm tra bảng lịch sử migration chưa tồn tại | | Bình thường, ứng dụng tự tạo bảng |
| Cảnh báo `Failed to determine the https port for redirect` | Chạy hồ sơ `http` không có cổng HTTPS | | Bình thường khi chạy thử |
| Build báo không chép được `NhaTroManagement.dll` vì đang bị dùng (`MSB3027`, `MSB3021`) | Bản chạy trước vẫn đang mở | Trình quản lý tác vụ, tìm `NhaTroManagement` | Dừng bản đang chạy (Shift+F5 trong Visual Studio) rồi build lại |
| Trình duyệt báo không kết nối được `localhost:5082` | Ứng dụng chưa chạy hoặc chạy hồ sơ khác | Xem dòng `Now listening on` | Mở đúng địa chỉ in ra |
| Ngày giờ lưu lệch 7 tiếng (khi chạy trên Linux, Docker) | Máy không đặt múi giờ Việt Nam | `date` | Đặt `TZ=Asia/Ho_Chi_Minh` |
| Đăng nhập báo tạm khóa | Nhập sai mật khẩu 5 lần | | Chờ 15 phút, hoặc dùng **Quên mật khẩu** với mã khôi phục |

**Làm lại database từ đầu trên máy cá nhân** (chỉ khi chắc chắn không cần dữ liệu):

```sql
-- ⚠ XÓA TOÀN BỘ dữ liệu của database nhatro trên máy. Không làm trên database thật.
DROP DATABASE nhatro;
CREATE DATABASE nhatro OWNER nhatro_dev;
```

Chạy lại ứng dụng để bảng được tạo lại.
