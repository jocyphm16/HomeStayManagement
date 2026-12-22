# Hướng dẫn chạy và deploy miễn phí

Web chạy trên **Render**, cơ sở dữ liệu PostgreSQL đặt ở **Neon**. Không dùng PostgreSQL miễn phí của Render vì nó bị xóa sau 30 ngày.

| | Render (web) | Neon (dữ liệu) |
|---|---|---|
| Giới hạn miễn phí | 750 giờ chạy mỗi tháng, 512 MB bộ nhớ | 1 GB dữ liệu, 100 giờ tính toán (CU-hour) mỗi tháng |
| Khi không dùng | Ngủ sau 15 phút, lần mở kế tiếp chờ khoảng 1 phút | Ngủ sau 5 phút, tự thức khi có truy cập |
| Thời hạn | Không | Không |

Số liệu tra ngày 22/12/2026 tại render.com/docs/free và neon.com/docs/introduction/plans. Ba đến bốn phòng dùng rất ít so với các mức này.

## 1. Tạo cơ sở dữ liệu ở Neon

1. Đăng ký tại https://neon.com, tạo project mới, chọn vùng **AWS Asia Pacific (Singapore)**.
2. Bấm **Connect**, **tắt** công tắc **Connection pooling**, chép chuỗi kết nối. Chuỗi có dạng `postgresql://...neon.tech/neondb?sslmode=require&channel_binding=require`.

Chuỗi này chứa mật khẩu: không gửi cho ai, không ghi vào mã nguồn. Ứng dụng đọc được nguyên dạng này, không cần sửa.

## 2. Chạy thử trên máy trước

Nên dùng một cơ sở dữ liệu riêng để thử, ví dụ tạo thêm database `nhatro_dev` trong cùng project Neon.

1. Mở dự án bằng Visual Studio, chờ tải lại thư viện.
2. Nhấp phải vào dự án, chọn **Manage User Secrets**, dán:

```json
{
  "ConnectionStrings:DefaultConnection": "postgresql://...chuỗi của nhatro_dev..."
}
```

3. Chạy. Bảng được tạo tự động. Đăng nhập `admin` / `Admin@123` (mật khẩu này chỉ có khi chạy trên máy). Ứng dụng bắt đổi mật khẩu ngay lần đầu.

Nếu máy đã cài PostgreSQL thì bỏ qua bước 2: tạo database `nhatro` và sửa mật khẩu trong `appsettings.Development.json` cho khớp.

## 3. Đưa mã nguồn lên GitHub

Commit và push lên nhánh `main`. Trước khi push, kiểm tra `appsettings.Development.json` không chứa chuỗi kết nối Neon.

## 4. Tạo web ở Render

1. Đăng ký tại https://render.com, chọn **New** rồi **Web Service**, kết nối kho GitHub của dự án.
2. Điền:

| Mục | Giá trị |
|---|---|
| Language | Docker |
| Branch | main |
| Region | Singapore |
| Instance Type | Free |

3. Thêm hai biến môi trường:

| Tên | Giá trị |
|---|---|
| `ConnectionStrings__DefaultConnection` (hai dấu gạch dưới) | Chuỗi kết nối Neon ở bước 1 |
| `AdminPassword` | Mật khẩu cho tài khoản `admin`, dài ít nhất 12 ký tự, không dùng ở nơi khác |

4. Bấm **Deploy**, chờ dựng xong rồi mở địa chỉ `https://....onrender.com`.
5. Đăng nhập `admin` với mật khẩu vừa đặt. Ứng dụng bắt đổi sang mật khẩu riêng rồi hiện **mã khôi phục**: ghi ra giấy, dùng khi quên mật khẩu.
6. Vào **Tài khoản** đổi tên đăng nhập `admin` thành tên khó đoán hơn, vào **Dịch vụ** kiểm tra đơn giá điện, nước, dịch vụ, rồi vào **Cấu hình** nhập thông tin chủ trọ và tài khoản nhận tiền.

`AdminPassword` chỉ có tác dụng khi tạo tài khoản lần đầu. Về sau đổi mật khẩu ở trang **Tài khoản**.

Từ đó, mỗi lần push lên `main` thì Render tự dựng lại.

## 5. Sao lưu

Bản miễn phí của Neon chỉ khôi phục được trong 6 giờ gần nhất. Nên tự sao lưu mỗi tháng sau khi thu tiền xong. Máy cần có công cụ PostgreSQL, phiên bản không thấp hơn phiên bản trên Neon:

```
pg_dump "postgresql://...chuỗi kết nối..." -Fc -f nhatro_2026-12.dump
```

Bản sao lưu chứa số CCCD và số điện thoại của khách, cần cất ở nơi riêng tư.

## 6. Lỗi thường gặp

| Hiện tượng | Cách xử lý |
|---|---|
| Log báo chưa cấu hình chuỗi kết nối | Kiểm tra tên biến có đúng hai dấu gạch dưới |
| Log báo chưa đặt `AdminPassword` | Thêm biến rồi deploy lại |
| Dòng đỏ nhắc `__EFMigrationsHistory` ở lần chạy đầu | Bình thường, vì bảng chưa có; ứng dụng sẽ tạo |
| Cảnh báo `Failed to determine the https port` | Bình thường, Render đã lo phần https |
| Báo tạm khóa đăng nhập | Có người nhập sai 5 lần. Chờ 15 phút, hoặc bấm **Quên mật khẩu** và dùng mã khôi phục để vào ngay |
| Mất cả mật khẩu lẫn mã khôi phục | Ở Render, đặt `AdminPassword` thành mật khẩu tạm và thêm biến `AdminPasswordReset` = `true`, chờ khởi động lại rồi đăng nhập. Vào được thì **xóa ngay** `AdminPasswordReset`, nếu không mỗi lần khởi động mật khẩu lại quay về mật khẩu tạm |
| Lần đầu mở trong ngày phải chờ lâu | Máy chủ đang thức dậy |

## 7. Khi sửa cấu trúc bảng về sau

Trong **Package Manager Console**: `Add-Migration TenThayDoi`. Không cần chạy `Update-Database`, ứng dụng tự cập nhật khi khởi động. Sao lưu trước khi deploy bản có migration mới.
