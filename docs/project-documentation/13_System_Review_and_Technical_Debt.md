# 13. Đánh giá hệ thống và nợ kỹ thuật

| Mục | Nội dung |
|---|---|
| Mục đích | Đánh giá mức độ hoàn thiện, liệt kê lỗi, hạn chế, nợ kỹ thuật và khác biệt giữa tài liệu với mã nguồn, kèm đề xuất và thứ tự xử lý |
| Đối tượng đọc | Chủ dự án, lập trình viên, người lập kế hoạch |
| Phạm vi | Mã nguồn tại commit 7f225d6, tài liệu BA 00–10, bộ tài liệu này, kết quả kiểm thử ngày 22/12/2026 |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |

Tài liệu liên quan: [04. Phân rã chức năng](04_Functional_Decomposition.md), [06. Kiến trúc](06_System_Architecture.md) mục 6.4, [07. Cơ sở dữ liệu](07_Database_Documentation.md) (DB-01..DB-08), [12. Kiểm thử](12_Testing_Documentation.md), [14. Lộ trình](14_Future_Development_Roadmap.md).

Tài liệu này chỉ ghi nhận vấn đề. **Không** vấn đề nào được sửa trong lúc viết tài liệu.

## Mục lục

- [13.1. Mức độ hoàn thiện](#131-mức-độ-hoàn-thiện)
- [13.2. Đánh giá theo khía cạnh](#132-đánh-giá-theo-khía-cạnh)
- [13.3. Danh sách vấn đề và nợ kỹ thuật](#133-danh-sách-vấn-đề-và-nợ-kỹ-thuật)
- [13.4. Lỗi phát hiện trong lúc viết tài liệu](#134-lỗi-phát-hiện-trong-lúc-viết-tài-liệu)
- [13.5. Khác biệt giữa tài liệu và mã nguồn](#135-khác-biệt-giữa-tài-liệu-và-mã-nguồn)
- [13.6. Thứ tự xử lý đề xuất](#136-thứ-tự-xử-lý-đề-xuất)

## 13.1. Mức độ hoàn thiện

| Khía cạnh | Kết quả | Căn cứ |
|---|---|---|
| Chức năng theo BFD (70 chức năng lá) | 41 đã có, 5 một phần, 24 chưa có | Tài liệu 04 mục 4.1 |
| Chức năng GĐ1, MVP (39 lá) | 34 đã có, 4 một phần, 1 chưa có (6.1.2 hóa đơn tất toán) | Tài liệu 04 |
| Chức năng GĐ2 (31 lá) | 7 đã có, 1 một phần, 23 chưa có | Tài liệu 04 |
| Quy tắc nghiệp vụ (60 BR) | 37 đã triển khai, 11 một phần, 12 chưa triển khai | Tài liệu 03 mục 3.5 |
| Yêu cầu phi chức năng (21 NFR) | 15 đáp ứng (5 trong số đó có điều kiện hoặc chỉ trong kiểm thử), 3 một phần, 3 chưa đáp ứng (NFR16 kiểm thử tự động, NFR18 sao lưu, NFR21 nhật ký) | Tài liệu 03 mục 3.6 |
| Kiểm thử | 186 trường hợp tự động PASS; 0 kiểm thử đơn vị; 17 trường hợp tay Not Tested | Tài liệu 12 |
| Lỗi đã biết từ mã gốc (L1–L14) | Đã sửa 11 lỗi; còn L3 (trả phòng), L11 (Tổng quan); L14 (gộp giao dịch) đã làm cho lập hợp đồng, trả phòng, hóa đơn, thu tiền, biên bản, sửa chữa, rà lại ở Đợt 4 | Tài liệu 02 mục về các đợt, `docs/business-analysis/00_Change_Log.md` |
| Triển khai | Render dựng image thành công; website chạy trên Render sau commit 7f225d6 **chưa xác minh** | Tài liệu 02, 10 |
| Tài liệu | BA 00–10, Design System, hướng dẫn deploy, bộ tài liệu 01–15 này | `docs/` |

Nhận định chung: phần lõi vận hành hằng tháng (phòng, khách, hợp đồng, cọc, điện nước, dịch vụ, hóa đơn, thu tiền, công nợ, sửa chữa) đã dùng được cho một nhà trọ nhỏ. Còn thiếu hai mảng ảnh hưởng tới tiền: **trả phòng, tất toán** và **tính tháng lẻ**. Các phân hệ thu chi, báo cáo, thông báo chưa làm (GĐ2).

## 13.2. Đánh giá theo khía cạnh

| Khía cạnh | Điểm mạnh | Hạn chế |
|---|---|---|
| Kiến trúc | Phân lớp Controller → Service → Repository rõ; nghiệp vụ nằm ở Service; giao dịch qua `IUnitOfWork` | Nạp nhiều dữ liệu hơn cần (TD-09); không có kiểm thử đơn vị (TD-06) |
| Nghiệp vụ tiền | Máy chủ tính lại mọi số; index duy nhất chặn trùng hợp đồng hiệu lực, hóa đơn mỗi kỳ, mã giao dịch; chứng từ hủy chứ không xóa | Phí khác, giảm trừ chưa kiểm tra (TD-04); trả phòng chưa đầy đủ (TD-01); tháng lẻ (TD-02); trả nhiều hóa đơn một lần (TD-03) |
| Cơ sở dữ liệu | 6 migration có bước chuyển dữ liệu cũ; khóa ngoại phần lớn Restrict; bảng lịch sử cho thay đổi hợp đồng, chỉ số, tiền giữ hộ | Hai khóa ngoại Cascade (TD-10); chứng từ không chép thông tin lúc lập (TD-07); không sao lưu tự động (TD-08) |
| Bảo mật | Mật khẩu băm, khóa sau 5 lần sai, mã khôi phục băm, CSRF đủ, cookie Secure sau proxy, không còn mật khẩu mặc định ngoài Development, bí mật đọc từ biến môi trường | Khóa mã hóa cookie lưu không mã hóa trong database (TD-21); không có nhật ký thao tác (TD-11); kho mã công khai (TD-20) |
| Giao diện | Design System riêng, tiếng Việt có dấu, tương phản thấp nhất 6,28:1, dùng được trên điện thoại | Chưa kiểm tra tay hộp hỏi lại, bàn phím, nhiều trình duyệt (UAT-03, UAT-10, UAT-16) |
| Kiểm thử | Kịch bản 186 mục bao phủ luồng chính và các lỗi đã sửa, chạy trên cấu hình giống máy chủ | Nằm ngoài kho (TD-06); không chạy JavaScript; chưa chạy trên Render |
| Vận hành | Tự migrate khi khởi động; Dockerfile đặt múi giờ, proxy; hướng dẫn deploy, khôi phục tài khoản | Gói miễn phí ngủ, deploy thủ công (TD-18); không log nghiệp vụ (TD-11) |
| Quản lý mã nguồn | Có nhật ký thay đổi yêu cầu chi tiết (CR-01..CR-08) | Lịch sử Git dồn vào một commit, không tag (TD-19) |

## 13.3. Danh sách vấn đề và nợ kỹ thuật

Mức độ: **Cao**, **Trung bình**, **Thấp** (tương ứng High, Medium, Low ở tài liệu 06). Ưu tiên: **P1** làm ở đợt kế tiếp, **P2** làm trong GĐ1, **P3** làm khi có dịp.

| ID | Vấn đề | Mức độ | Tác động | Đề xuất | Ưu tiên |
|---|---|---|---|---|---|
| TD-01 | Trả phòng chưa đầy đủ (lỗi L3): không bắt chốt chỉ số, không có hóa đơn tất toán (6.1.2); hóa đơn nợ đã trừ vào tiền hoàn vẫn ở trạng thái chưa thu; chưa áp dụng mất cọc khi trả trước hạn không báo. Trái BR24, BR25, BR27. `ContractService.TerminateAsync`; DB-04, DB-05 | Cao | Công nợ hiện sai sau khi khách đi; có thể bỏ sót tiền điện nước, tiền phòng những ngày cuối; hoàn cọc sai với thỏa thuận | Đợt 5: hóa đơn tất toán, thanh lý theo BR24–BR27, đánh dấu hóa đơn đã cấn trừ | P1 |
| TD-02 | Tháng đầu, tháng cuối luôn tính đủ tháng tiền phòng và dịch vụ (BR38, BR39) | Cao | Thu sai khi khách vào hoặc ra giữa tháng; chủ trọ phải tự trừ bằng Giảm trừ | Đợt 4: tính theo số ngày ở | P1 |
| TD-03 | Mỗi khoản thu gắn đúng một hóa đơn; một lần chuyển khoản trả nhiều kỳ không ghi được cùng mã giao dịch (BR48, BR50) | Trung bình | Phải tách tay, sửa mã giao dịch thêm hậu tố; khó đối chiếu sao kê | Đợt 4: một khoản thu, phân bổ vào hóa đơn cũ nhất trước | P1 |
| TD-04 | Phí khác, giảm trừ ở màn hình lập hóa đơn không được kiểm tra ở máy chủ: số âm được cộng vào tổng nhưng không có dòng chi tiết; giảm trừ lớn hơn tổng làm tổng âm (BR42, DB-03). Chi tiết ở mục 13.4 | Trung bình | Hóa đơn có tổng không khớp các dòng; công nợ âm | Thêm `[Range(0, …)]` cho `OtherFeeAmount`, `DiscountAmount`, kiểm tra tổng không âm trong `InvoiceService.ConfirmBatchAsync`, thêm `min="0"` ở `Views/Invoice/Preview.cshtml` | P1 |
| TD-05 | Tổng quan chưa tách doanh thu phát sinh và tiền thực thu theo ngày (BR55, lỗi L11): "Đã thu" là số đã thu của các hóa đơn kỳ đó, không phải tiền nhận trong tháng | Trung bình | Dễ hiểu nhầm là tiền thu được trong tháng | Đợt 5 (9.1): hiện cả hai số; trang "Các lần thu tiền" đã có số thực thu | P2 |
| TD-06 | Không có kiểm thử tự động trong kho mã; kịch bản 186 mục nằm ngoài kho | Trung bình | Sửa mã dễ làm hỏng nghiệp vụ tiền mà không biết | Đưa kịch bản vào `tests/`; thêm kiểm thử đơn vị cho `InvoiceService`, `MeterReadingService`, `ContractService` | P1 |
| TD-07 | Chứng từ không chép thông tin tại thời điểm lập: hóa đơn không lưu tên khách, mã phòng; hợp đồng in lại dùng dữ liệu hiện tại (BR45, DB-02) | Trung bình | Sửa hồ sơ khách, mã phòng làm đổi bản in chứng từ cũ | Lưu bản chép tên, mã phòng, giá vào hóa đơn và hợp đồng khi lập | P2 |
| TD-08 | Không có sao lưu tự động; Neon gói miễn phí chỉ khôi phục được trong thời gian ngắn (DB-08, NFR18) | Cao | Mất dữ liệu không lấy lại được nếu phát hiện muộn | Sao lưu `pg_dump` hằng tháng theo tài liệu 10; cân nhắc tác vụ sao lưu định kỳ | P1 |
| TD-09 | Nạp toàn bộ hợp đồng kèm dữ liệu liên quan rồi lọc trong bộ nhớ; lập hóa đơn truy vấn từng hợp đồng trong vòng lặp | Trung bình | Chậm dần khi dữ liệu nhiều năm | Truy vấn có điều kiện ở Repository, `AsNoTracking` cho trang chỉ đọc | P3 |
| TD-10 | Khóa ngoại `Contracts` → `Rooms`, `Tenants` là Cascade (DB-01) | Thấp | Xóa tay trong database có thể xóa hợp đồng và chứng từ | Cấu hình Restrict bằng migration | P3 |
| TD-11 | Không có log nghiệp vụ, không có nhật ký thao tác (1.3, NFR21, DB-07) | Thấp | Khó điều tra sai lệch số liệu | Log các thao tác tiền bằng `ILogger`; làm 1.3 ở GĐ2 | P2 |
| TD-12 | Hủy hóa đơn không yêu cầu, không lưu lý do (BR43) | Trung bình | Không biết vì sao hóa đơn bị hủy | Thêm lý do hủy như khoản thu | P2 |
| TD-13 | Cảnh báo build MVC1004 ở `RepairController.Result`: tham số `RepairResultInput` có thuộc tính tên `Result` | Thấp | Dễ gắn sai dữ liệu nếu đổi form | Đổi tên thuộc tính hoặc tiền tố | P3 |
| TD-14 | Tên chưa thống nhất: `Views/DashBoard`, `IRoomReposity.cs`, `InvoiceItemType` trong `InvoiceStatus.cs`, thư mục `Validators` rỗng, ký hiệu 🆕 trong chú thích | Thấp | Khó tìm tệp | Đổi tên khi sửa các tệp đó | P3 |
| TD-15 | 38 chỗ `DateTime.Now`, 57 chỗ `DateTime.Today` dùng trực tiếp; cột thời gian không kèm múi giờ (DB-06) | Thấp | Khó kiểm thử theo ngày; lệch 7 giờ nếu máy chủ thiếu `TZ` | Dùng `TimeProvider`; giữ `TZ` trong Dockerfile | P3 |
| TD-16 | Chưa có ghi nhận thay đồng hồ (5.2.4); cách làm tạm là sửa chỉ số, không giữ được hai đồng hồ | Trung bình | Thay đồng hồ giữa kỳ thì số dùng sai | Đợt 8 | P2 |
| TD-17 | Giá trị `ContractRenewalStatus.Renewed` khai báo nhưng không dùng (gộp vào TD-14 khi sửa) | Thấp | Gây hiểu nhầm khi đọc mã | Bỏ hoặc dùng khi gia hạn | P3 |
| TD-18 | Gói miễn phí Render ngủ sau 15 phút, lần mở sau chờ khoảng 1 phút; việc tự dựng lại khi push chưa xác minh với kho công khai | Trung bình | Chậm khi mở; quên deploy thì web chạy bản cũ | Chấp nhận ở quy mô hiện tại; ghi rõ bước Manual Deploy (tài liệu 10) | P3 |
| TD-19 | Lịch sử Git dồn Đợt 0–3 và CR-08 vào một commit; không có tag phiên bản | Thấp | Khó quay lại một đợt cụ thể | Nhánh theo đợt, commit nhỏ, tag khi deploy (tài liệu 11 mục 11.7) | P3 |
| TD-20 | Kho mã trên GitHub để công khai | Thấp | Ai cũng đọc được mã; không lộ mật khẩu vì bí mật không nằm trong kho | Chủ dự án quyết định có chuyển sang riêng tư không | P3 |
| TD-21 | Khóa mã hóa cookie đăng nhập (DataProtection) lưu trong bảng `DataProtectionKeys` không được mã hóa. Log khi chạy: "No XML encryptor configured. Key … may be persisted to storage in unencrypted form" | Trung bình | Ai đọc được database (hoặc tệp sao lưu) có thể tạo cookie đăng nhập giả | Giữ database và tệp sao lưu riêng tư; cân nhắc mã hóa khóa bằng chứng chỉ hoặc khóa đặt trong biến môi trường | P2 |

## 13.4. Lỗi phát hiện trong lúc viết tài liệu

Theo yêu cầu của nhiệm vụ viết tài liệu, các lỗi dưới đây **chỉ được ghi nhận**, chưa sửa.

### TD-04: phí khác, giảm trừ

`InvoiceService.ConfirmBatchAsync`:

```csharp
var otherFee = adj?.OtherFeeAmount ?? 0;
var discount = adj?.DiscountAmount ?? 0;
var finalTotal = row.TotalAmount + otherFee - discount;
...
if (otherFee > 0) { /* thêm dòng chi tiết Phí khác */ }
if (discount > 0) { /* thêm dòng chi tiết Giảm trừ */ }
```

- `OtherFeeAmount`, `DiscountAmount` trong `InvoicePreviewViewModel.cs` không có thuộc tính kiểm tra khoảng giá trị; ô nhập ở `Preview.cshtml` không có `min`.
- Nhập Phí khác **âm**: tổng hóa đơn giảm nhưng không có dòng chi tiết nào giải thích.
- Nhập Giảm trừ **âm**: tổng tăng, không có dòng chi tiết.
- Giảm trừ **lớn hơn** số phải thu: tổng âm, trái BR42.
- Trạng thái: chưa chạy thử trường hợp này (UAT-06, Not Tested); kết luận rút ra từ đọc mã.
- Cách tránh tạm thời cho người dùng: chỉ nhập số dương, giảm trừ không lớn hơn số phải thu (tài liệu 09).

### TD-21: khóa DataProtection không mã hóa

- Dòng cảnh báo `XmlKeyManager[35]` xuất hiện trong log của lần chạy kiểm thử ngày 22/12/2026.
- `Program.cs` gọi `AddDataProtection().SetApplicationName("NhaTroManagement")` và lưu khóa qua `DatabaseXmlRepository`, không cấu hình mã hóa khóa.

## 13.5. Khác biệt giữa tài liệu và mã nguồn

| Tài liệu | Nội dung trong tài liệu | Thực tế trong mã hoặc vận hành | Xử lý đề xuất |
|---|---|---|---|
| `docs/business-analysis/05_Functional_Decomposition.md` | Trạng thái chức năng theo mã nguồn cũ (trước Đợt 0) | 31 chức năng đã đổi trạng thái sau Đợt 0–3 và CR-08 | Đã liệt kê ở tài liệu 04 mục 4.5; cập nhật tài liệu 05 ở lần sửa BFD tới |
| `docs/business-analysis/06_Business_Rules.md` | Cột hiện trạng ghi theo mã cũ (ví dụ BR22 "đang ghi đè", BR49 "chưa lưu mã giao dịch") | Nhiều quy tắc đã làm ở Đợt 0–3 | Đánh giá mới ở tài liệu 03 mục 3.5 |
| BFD, chức năng 5.1.3 | "Đăng ký dịch vụ cho phòng" | Đăng ký theo **hợp đồng** (bảng `ServiceRegistrations` gắn `ContractId`) | Đổi tên, giữ mã (tài liệu 04 mục 4.6) |
| BFD, chức năng 2.3.2 | Kiểm kê tình trạng tài sản là chức năng riêng | Làm trong biên bản bàn giao (4.4.1) và khi sửa chữa xong | Ghi chú trên BFD |
| BFD, chức năng 1.2 | Cập nhật hồ sơ và mật khẩu | Gồm cả lấy lại mật khẩu bằng mã khôi phục | Bổ sung mô tả |
| BR34 | Cảnh báo khi gấp 2 lần trung bình 3 kỳ, hoặc bằng 0 khi có người ở | Màn hình chỉ nhắc khi gấp đôi tháng trước | Hoàn thiện ở Đợt 8 hoặc chỉnh BR34 |
| `docs/HUONG_DAN_DEPLOY.md` mục 4 | "Mỗi lần push lên `main` thì Render tự dựng lại" | Dịch vụ được tạo bằng địa chỉ kho công khai; người dùng đã phải bấm Manual Deploy; việc tự dựng chưa xác minh | Sửa câu trong hướng dẫn sau khi xác minh |
| Mã nguồn và tài liệu BA 06 | Chú thích ở `MeterReadingService.cs` nhắc mã NFR-04; cột cuối tài liệu BA 06 nhắc mã cũ FR-12, BR-01, BR-03, BR-07 | Tài liệu gốc chứa các mã này không còn | Đã ghi ở tài liệu 03; không dùng lại các mã cũ |

## 13.6. Thứ tự xử lý đề xuất

1. **Ngay, không cần sửa mã:** sao lưu hằng tháng (TD-08); hướng dẫn chủ trọ tránh số âm ở phí khác, giảm trừ (TD-04) và làm trả phòng theo thứ tự (TD-01); xác minh website trên Render (KT-09).
2. **Đợt sửa nhỏ trước Đợt 4:** TD-04 (kiểm tra phí khác, giảm trừ), TD-12 (lý do hủy hóa đơn), đưa kịch bản kiểm thử vào kho (TD-06).
3. **Đợt 4:** TD-02 (tháng lẻ), TD-03 (phân bổ thanh toán).
4. **Đợt 5:** TD-01 (tất toán, thanh lý), TD-05 (Tổng quan tách hai số).
5. **GĐ2 hoặc khi có dịp:** TD-07, TD-11, TD-16, TD-21, rồi các mục mức Thấp.

Chi tiết từng đợt ở [tài liệu 14](14_Future_Development_Roadmap.md). Mọi việc sửa cần được chủ dự án xác nhận trước.
