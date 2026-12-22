# 10. Hướng dẫn bảo trì hệ thống

| Mục | Nội dung |
|---|---|
| Mục đích | Giữ website chạy ổn định, dữ liệu an toàn, và xử lý khi có sự cố hoặc nhập sai |
| Đối tượng đọc | Người quản trị kỹ thuật (người cài đặt, người deploy), chủ nhà trọ với các mục 10.2 và 10.5 |
| Phạm vi | Bản chạy trên máy cá nhân và bản deploy Render + Neon theo `docs/HUONG_DAN_DEPLOY.md`. PostgreSQL, không phải SQL Server |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |

Tài liệu liên quan: [08. Cài đặt](08_Installation_and_Setup.md) (lỗi khi cài, mục 8.5), [07. Cơ sở dữ liệu](07_Database_Documentation.md) (rủi ro DB-01..DB-08), [13. Đánh giá hệ thống](13_System_Review_and_Technical_Debt.md) (mã TD), `docs/HUONG_DAN_DEPLOY.md` trong mã nguồn.

Ký hiệu: ⚠ là thao tác có thể làm mất hoặc ghi đè dữ liệu.

## Mục lục

- [10.1. Thành phần cần bảo trì](#101-thành-phần-cần-bảo-trì)
- [10.2. Danh sách kiểm tra định kỳ](#102-danh-sách-kiểm-tra-định-kỳ)
- [10.3. Sao lưu và khôi phục dữ liệu](#103-sao-lưu-và-khôi-phục-dữ-liệu)
- [10.4. Theo dõi log và lỗi](#104-theo-dõi-log-và-lỗi)
- [10.5. Xử lý khi nhập sai dữ liệu](#105-xử-lý-khi-nhập-sai-dữ-liệu)
- [10.6. Xử lý sự cố](#106-xử-lý-sự-cố)
- [10.7. Cập nhật phiên bản và quay lại bản cũ](#107-cập-nhật-phiên-bản-và-quay-lại-bản-cũ)
- [10.8. Khôi phục tài khoản chủ trọ](#108-khôi-phục-tài-khoản-chủ-trọ)
- [10.9. Hạn chế và vấn đề cần xử lý](#109-hạn-chế-và-vấn-đề-cần-xử-lý)

## 10.1. Thành phần cần bảo trì

| Thành phần | Nơi chạy | Ai quản lý | Ghi chú |
|---|---|---|---|
| Website (ASP.NET Core, Docker) | Render, gói Free, vùng Singapore | Người deploy | Ngủ sau 15 phút không dùng; trạng thái chạy thật trên Render **chưa xác minh** ở thời điểm viết |
| Cơ sở dữ liệu PostgreSQL | Neon, gói Free, vùng Singapore | Người deploy | Chứa toàn bộ dữ liệu, kể cả khóa mã hóa cookie đăng nhập (bảng `DataProtectionKeys`) |
| Mã nguồn | GitHub, nhánh `main` | Người phát triển | Kho đang để công khai (TD-20) |
| Bản chạy thử | Máy cá nhân, PostgreSQL cài trên máy | Người phát triển | `appsettings.Development.json` chứa mật khẩu database của máy, đã đưa vào `.gitignore` |

Giới hạn gói miễn phí, theo `HUONG_DAN_DEPLOY.md` (tra ngày 22/12/2026): Render 750 giờ chạy mỗi tháng, 512 MB bộ nhớ; Neon 1 GB dữ liệu, 100 giờ tính toán mỗi tháng. Lần kiểm thử ngày 22/12/2026 đo được ứng dụng dùng khoảng 186 MB bộ nhớ.

## 10.2. Danh sách kiểm tra định kỳ

### Hằng ngày (chủ nhà trọ, khi dùng)

- [ ] Mở **Tổng quan**, xem mục **Cần làm**.
- [ ] Ghi nhận ngay các khoản tiền đã nhận trong ngày, kèm mã giao dịch khi chuyển khoản.

### Hằng tuần

- [ ] Xem **Công nợ**: hóa đơn trễ hạn.
- [ ] Xem **Sửa chữa**: việc còn mở.
- [ ] (Người quản trị) Mở website một lần, xác nhận đăng nhập được.

### Hằng tháng (sau khi thu tiền xong)

- [ ] Đối chiếu **Các lần thu tiền** của tháng với sao kê ngân hàng và sổ tiền mặt.
- [ ] ⚠ **Sao lưu database** (mục 10.3). Đặt tên tệp theo tháng.
- [ ] Mở thử tệp sao lưu bằng `pg_restore -l` để chắc chắn tệp đọc được.
- [ ] Xem dung lượng và giờ tính toán đã dùng trên trang Neon.
- [ ] Xem **Logs** trên Render có dòng `fail:` hoặc `crit:` lạ không (mục 10.4).

### Trước khi cập nhật phiên bản

- [ ] Đọc thay đổi: có migration mới không (thư mục `Migrations/` có tệp mới).
- [ ] ⚠ Sao lưu database ngay trước khi deploy.
- [ ] Chạy thử bản mới trên máy với một bản sao dữ liệu (khôi phục bản sao lưu vào database riêng).
- [ ] Build không lỗi, mở đủ các trang chính.
- [ ] Không đưa `appsettings.Development.json`, `.env`, tệp sao lưu lên GitHub.

### Sau khi cập nhật

- [ ] Render báo deploy xong, log có dòng `Now listening on`.
- [ ] Không có dòng `fail:` về migration.
- [ ] Đăng nhập, mở Tổng quan, Hóa đơn, Điện nước, một hợp đồng.
- [ ] Số liệu tháng hiện tại khớp với trước khi cập nhật.

## 10.3. Sao lưu và khôi phục dữ liệu

### Vì sao phải tự sao lưu

- Ứng dụng **không có** chức năng sao lưu (TD-08, DB-08).
- Theo `HUONG_DAN_DEPLOY.md`, gói miễn phí của Neon chỉ khôi phục được trong khoảng thời gian ngắn (6 giờ gần nhất, tra ngày 22/12/2026). Lỗi phát hiện muộn hơn sẽ không lấy lại được từ Neon.

### Sao lưu

Cần công cụ PostgreSQL (`pg_dump`, `pg_restore`) phiên bản **không thấp hơn** phiên bản PostgreSQL trên Neon (xem trên trang Neon; phiên bản cụ thể của project chưa được ghi lại trong tài liệu này).

```
pg_dump "<chuỗi kết nối Neon>" -Fc -f nhatro_2026-12.dump
```

- `-Fc`: định dạng nén của PostgreSQL, khôi phục được từng bảng.
- Chuỗi kết nối lấy ở Neon, nút **Connect**. Không ghi chuỗi này vào tệp script lưu trong kho mã.
- ⚠ Tệp sao lưu chứa họ tên, số CCCD, số điện thoại của khách, mật khẩu đã băm và khóa mã hóa cookie. Cất ở nơi riêng tư, không gửi qua mạng xã hội.

Kiểm tra tệp đọc được:

```
pg_restore -l nhatro_2026-12.dump
```

Danh sách phải có đủ 21 bảng của ứng dụng và `__EFMigrationsHistory` (tài liệu 07).

### Khôi phục

Luôn khôi phục thử vào một **database trống riêng** trước, kiểm tra, rồi mới quyết định ghi đè database thật.

```
createdb -h localhost -U nhatro_dev nhatro_khoiphuc
pg_restore --no-owner --no-privileges -d "postgresql://...database nhatro_khoiphuc..." nhatro_2026-12.dump
```

Chạy ứng dụng trên máy, trỏ chuỗi kết nối tới `nhatro_khoiphuc`, kiểm tra số liệu.

⚠ Ghi đè database thật (mất mọi thay đổi sau thời điểm sao lưu):

```
pg_restore --clean --if-exists --no-owner --no-privileges -d "<chuỗi kết nối database thật>" nhatro_2026-12.dump
```

Sau khi khôi phục, khởi động lại web trên Render. Vì khóa cookie nằm trong database, người đang đăng nhập có thể phải đăng nhập lại.

Các lệnh trong mục này **chưa được chạy thử** trên project Neon thật (Not Tested). Lần kiểm thử ngày 22/12/2026 chỉ chạy migration trên bản dữ liệu cũ ở máy thử.

## 10.4. Theo dõi log và lỗi

### Nơi xem log

| Môi trường | Nơi xem |
|---|---|
| Render | Trang dịch vụ, mục **Logs** |
| Visual Studio | Cửa sổ **Output** hoặc console |
| `dotnet run` | Cửa sổ dòng lệnh |

### Ứng dụng ghi gì

- Chỉ có log mặc định của ASP.NET Core và EF Core. Mức log trong `appsettings.json`: `Default` = `Information`, `Microsoft.AspNetCore` = `Warning`. Vì vậy câu lệnh SQL của EF Core (không kèm giá trị tham số) xuất hiện trong log.
- Mã nguồn **không** tự ghi log nghiệp vụ, không có nhật ký ai sửa gì (TD-11). Lịch sử thay đổi chỉ có ở các bảng lịch sử riêng: `ContractChanges`, `MeterReadingAdjustments`, `HeldMoneyEntries`, cột `CancelledAt`, `CancelReason` của `Payments` và `HeldMoneyEntries`, trạng thái Đã hủy của `Invoices` (hóa đơn hủy không lưu lý do, TD-12).
- Khi lỗi không lường trước ở môi trường không phải Development, người dùng thấy trang "Trang này bị lỗi" kèm **Mã lỗi**. Dùng mã đó tìm dòng tương ứng trong log.

### Dòng log cần chú ý

| Dòng log | Ý nghĩa |
|---|---|
| `Now listening on: http://[::]:…` | Web đã chạy |
| `Applying migration '…'` | Đang nâng cấp bảng khi khởi động |
| `fail: Microsoft.EntityFrameworkCore…` sau lần khởi động đầu | Lỗi database thật, cần xem |
| `Unhandled exception` khi khởi động | Web không chạy được, xem mục 10.6 |
| `Failed executing DbCommand … __EFMigrationsHistory` ở lần chạy đầu | Bình thường |
| `Failed to determine the https port for redirect` | Bình thường trên Render |

## 10.5. Xử lý khi nhập sai dữ liệu

Nguyên tắc: **sửa qua giao diện**, không sửa thẳng trong database. Các chức năng dưới đây đều giữ lại vết của lần sửa.

| Nhập sai | Cách sửa trên website | Điều kiện, lưu ý |
|---|---|---|
| Chỉ số điện, nước | **Điện nước → Sửa** trên dòng đó, nhập lý do | Chỉ sửa lần ghi gần nhất của phòng; tháng đó chưa lập hóa đơn. Đã lập thì hủy hóa đơn trước |
| Hóa đơn (sai số, sai phí khác) | Hóa đơn → **Hủy hóa đơn**, rồi lập lại | Hóa đơn chưa thu đồng nào. Hiện chưa yêu cầu lý do hủy (TD-12) |
| Khoản thu tiền | Hóa đơn → **Các lần thu → Hủy khoản thu**, nhập lý do | Số còn phải thu tự tính lại |
| Tiền cọc, tạm ứng | Hợp đồng → **Sổ tiền cọc và tạm ứng → Hủy khoản này**, nhập lý do | |
| Thông tin khách | Khách thuê → **Sửa thông tin** | Hóa đơn cũ không đổi; hợp đồng in lại dùng thông tin mới (TD-07) |
| Giá thuê, mức cọc | Hợp đồng → **Đổi giá, mức cọc**, ghi nội dung thỏa thuận | Không đổi hóa đơn đã lập |
| Đơn giá dịch vụ | Dịch vụ → xóa mức giá **Sắp áp dụng** hoặc ghi mức mới | Mức đã áp dụng không xóa được |
| Cách tính, giá nước | Dịch vụ → **Nước** → **Đổi giá**: chọn cách tính, đơn giá, ngày áp dụng | Áp dụng cho lần ghi chỉ số từ ngày đó; hóa đơn chưa lập của các lần ghi đó tính theo cách mới. Hóa đơn đã lập không đổi, muốn tính lại thì hủy rồi lập lại |
| Trạng thái phòng | Phòng → **Sửa phòng** (Trống / Đang sửa chữa), **Ngừng sử dụng** | "Đang thuê" chỉ do hợp đồng đặt |
| Phòng, món đồ nhập nhầm | **Xóa phòng** (chưa có hợp đồng), **Bỏ khỏi phòng** (món chưa dùng ở đâu thì bị xóa hẳn) | |
| Việc sửa chữa | **Hủy việc này** (chưa xong); kết quả đã vào hóa đơn thì hủy hóa đơn trước | |
| Hợp đồng đã trả phòng nhầm | **Không có cách sửa** trên website | Chỉ khôi phục từ bản sao lưu (mục 10.3) |
| Phí khác hoặc giảm trừ là số âm, hoặc giảm trừ lớn hơn số phải thu | Hủy hóa đơn rồi lập lại với số dương | Website chưa chặn (TD-04) |

## 10.6. Xử lý sự cố

| Hiện tượng | Nguyên nhân | Cách xử lý |
|---|---|---|
| Render báo deploy lỗi, log: "Chuỗi kết nối PostgreSQL sai dạng. Biến ConnectionStrings__DefaultConnection phải bắt đầu bằng postgresql://…" | Giá trị dán vào có chữ `psql`, dấu nháy, xuống dòng, hoặc không phải chuỗi kết nối | Ở Neon bấm **Connect**, chép lại chuỗi `postgresql://…`, dán lại vào biến trên Render, deploy lại. Phiên bản từ commit 7f225d6 tự bỏ chữ `psql `, dấu nháy, khoảng trắng thừa |
| Log: "Chưa cấu hình chuỗi kết nối PostgreSQL…" | Thiếu biến hoặc sai tên | Tên biến đúng là `ConnectionStrings__DefaultConnection` (hai dấu gạch dưới) |
| Render không cho lưu biến: "Environment variable keys must consist of alphabetic characters, digits, '_', '-', or '.'…" | Ô **Key** có khoảng trắng, dấu `:` hoặc dán nhầm giá trị vào ô Key | Ô Key chỉ ghi tên biến, giá trị dán vào ô Value |
| Log: "Chưa đặt biến môi trường AdminPassword…" | Database chưa có tài khoản và chưa đặt mật khẩu ban đầu | Thêm biến `AdminPassword`, deploy lại |
| Log: `28P01: password authentication failed` | Mật khẩu trong chuỗi kết nối đã đổi ở Neon | Chép lại chuỗi mới |
| Lỗi migration khi khởi động | Bản mới có migration không chạy được trên dữ liệu hiện có | Quay lại bản cũ (mục 10.7), khôi phục bản sao lưu nếu migration đã chạy dở |
| Lần mở đầu tiên phải chờ khoảng 1 phút | Render ngủ sau 15 phút, Neon ngủ sau 5 phút | Bình thường với gói miễn phí (TD-18) |
| Push lên GitHub nhưng web không đổi | Render chưa tự dựng lại | Ở Render bấm **Manual Deploy → Deploy latest commit**. `HUONG_DAN_DEPLOY.md` ghi là tự dựng lại khi push, nhưng với cách nối kho công khai bằng địa chỉ thì việc tự dựng **chưa xác minh** |
| Web chạy nhưng bị đăng xuất liên tục | Khóa cookie không đọc được (database bị thay) | Đăng nhập lại. Nếu kéo dài, kiểm tra bảng `DataProtectionKeys` |
| Đăng nhập báo tạm khóa | Nhập sai 5 lần | Chờ 15 phút hoặc dùng **Quên mật khẩu** |
| Ngày giờ lệch 7 tiếng | Máy chủ không đặt múi giờ | Dockerfile đã đặt `TZ=Asia/Ho_Chi_Minh`; nếu chạy cách khác thì đặt biến này |
| Trang "Trang này bị lỗi" | Lỗi chưa xử lý trong code | Ghi lại **Mã lỗi**, tìm trong log, báo người phát triển kèm các bước đã làm |
| Neon báo hết giờ tính toán hoặc dung lượng | Vượt gói miễn phí | Xem số liệu trên Neon; với 3–4 phòng khả năng này thấp |

## 10.7. Cập nhật phiên bản và quay lại bản cũ

### Quy trình cập nhật

1. Làm các mục **Trước khi cập nhật** ở 10.2.
2. Người phát triển push lên nhánh `main` (từ Visual Studio).
3. Ở Render, nếu không tự dựng, bấm **Manual Deploy → Deploy latest commit**.
4. Xem log tới dòng `Now listening on`. Khi khởi động, ứng dụng tự chạy migration còn thiếu (`Database.Migrate()` trong `DatabaseSeeder.Run`).
   - Bản có CR-09 chạy migration `WaterChargeByPerson`: ⚠ thêm mức giá nước 100.000đ mỗi người từ ngày 1 của tháng deploy. Sau khi deploy, mở **Dịch vụ → Nước** kiểm tra; muốn ngày khác thì thêm mức giá mới.
5. Làm các mục **Sau khi cập nhật** ở 10.2.

### Quay lại bản cũ

- **Bản mới không có migration:** dựng lại commit cũ. Trên Render có thể chọn deploy một commit cũ hoặc dùng chức năng quay lại bản deploy trước ở mục **Events** (tính năng này của Render **chưa được thử** với dịch vụ này). Cách chắc chắn: người phát triển `git revert` commit lỗi rồi push.
- **Bản mới có migration:** ứng dụng chỉ nâng cấp bảng, **không tự hạ cấp**. Bản cũ chạy trên bảng đã nâng cấp có thể lỗi. Cách quay lại: ⚠ khôi phục bản sao lưu làm ngay trước khi cập nhật (mục 10.3), rồi deploy bản cũ. Mọi dữ liệu nhập sau thời điểm sao lưu sẽ mất.
- Không có quy trình đánh số phiên bản phát hành (tag) trong kho; quay lại dựa theo mã commit (TD-19).

## 10.8. Khôi phục tài khoản chủ trọ

Chỉ dùng khi mất **cả** mật khẩu lẫn mã khôi phục. Cơ chế nằm ở `DatabaseSeeder.SeedOwner`.

1. Trên Render, đặt `AdminPassword` thành một mật khẩu tạm.
2. Thêm biến `AdminPasswordReset` = `true`.
3. Chờ web khởi động lại. Ứng dụng đặt mật khẩu của tài khoản **đầu tiên** (Id nhỏ nhất) về mật khẩu tạm, mở khóa đăng nhập, đăng xuất mọi phiên. Tên đăng nhập **giữ nguyên** tên đã đổi trước đó.
4. Đăng nhập, đổi mật khẩu, ghi mã khôi phục mới.
5. ⚠ **Xóa ngay** biến `AdminPasswordReset`. Nếu để lại, mỗi lần web khởi động (kể cả sau khi ngủ) mật khẩu lại quay về mật khẩu tạm.

Nếu quên cả tên đăng nhập: xem cột `Username` bảng `Users` trên trang SQL Editor của Neon (chỉ đọc, không sửa).

## 10.9. Hạn chế và vấn đề cần xử lý

Danh sách đầy đủ, mức độ và đề xuất ở [tài liệu 13](13_System_Review_and_Technical_Debt.md). Các vấn đề ảnh hưởng trực tiếp tới bảo trì:

| Mã | Vấn đề | Ảnh hưởng bảo trì |
|---|---|---|
| TD-08 | Không có sao lưu tự động | Phải làm tay mỗi tháng |
| TD-11 | Không có log nghiệp vụ, nhật ký thao tác | Khó truy ai sửa gì, khi nào |
| TD-04 | Phí khác, giảm trừ chưa kiểm tra ở máy chủ | Hóa đơn có thể có tổng âm |
| TD-01 | Trả phòng chưa đầy đủ | Hóa đơn đã trừ vào cọc vẫn hiện còn nợ |
| TD-06 | Không có kiểm thử tự động trong kho | Mỗi lần cập nhật phải kiểm tra tay |
| TD-18 | Gói miễn phí ngủ, deploy thủ công | Chờ khi mở lần đầu, phải nhớ bấm deploy |
| TD-19 | Lịch sử Git không tách theo đợt, không có tag | Khó chọn bản để quay lại |
| TD-20 | Kho mã công khai | Ai cũng đọc được mã nguồn (không chứa mật khẩu) |
