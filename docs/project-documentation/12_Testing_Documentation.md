# 12. Tài liệu kiểm thử

| Mục | Nội dung |
|---|---|
| Mục đích | Ghi lại chiến lược kiểm thử, các trường hợp đã chạy thật với kết quả, các trường hợp còn phải kiểm tra tay, và cách kiểm thử lại khi sửa mã |
| Đối tượng đọc | Người kiểm thử, lập trình viên, chủ nhà trọ khi nghiệm thu |
| Phạm vi | Mã nguồn tại commit 7f225d6 cộng thay đổi CR-09 (nước tính theo người, chưa commit). Lần chạy kịch bản tự động ngày 22/12/2026 lúc 16:55 |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |

Tài liệu liên quan: [03. Phân tích nghiệp vụ](03_Business_Analysis.md) (FR, NFR, BR), [04. Phân rã chức năng](04_Functional_Decomposition.md), [15. Ma trận truy vết](15_Requirements_Traceability_Matrix.md), [13. Đánh giá hệ thống](13_System_Review_and_Technical_Debt.md).

Quy ước trạng thái: **PASS** là đã chạy và đạt; **FAIL** là đã chạy và không đạt; **Not Tested** là chưa chạy. Không ghi PASS cho trường hợp chưa chạy.

## Mục lục

- [12.1. Chiến lược kiểm thử](#121-chiến-lược-kiểm-thử)
- [12.2. Môi trường của lần chạy ngày 22/12/2026](#122-môi-trường-của-lần-chạy-ngày-22122026)
- [12.3. Tổng hợp kết quả](#123-tổng-hợp-kết-quả)
- [12.4. Danh sách trường hợp đã chạy](#124-danh-sách-trường-hợp-đã-chạy)
- [12.5. Các kiểm tra khác đã chạy](#125-các-kiểm-tra-khác-đã-chạy)
- [12.6. Trường hợp kiểm thử tay chưa chạy (UAT)](#126-trường-hợp-kiểm-thử-tay-chưa-chạy-uat)
- [12.7. Chức năng chưa có trường hợp kiểm thử](#127-chức-năng-chưa-có-trường-hợp-kiểm-thử)
- [12.8. Danh sách nghiệm thu](#128-danh-sách-nghiệm-thu)
- [12.9. Ma trận kiểm thử hồi quy](#129-ma-trận-kiểm-thử-hồi-quy)

## 12.1. Chiến lược kiểm thử

| Mức | Hiện trạng | Ghi chú |
|---|---|---|
| Kiểm thử đơn vị | **Không có** | Kho mã không có dự án test (TD-06) |
| Kiểm thử tích hợp, đầu cuối qua HTTP | **Có, nằm ngoài kho mã** | Kịch bản Python gửi yêu cầu như trình duyệt (đăng nhập, mở trang, điền form có mã chống giả mạo, đọc kết quả), kiểm tra cả trang trả về lẫn dữ liệu trong database. 186 mục, chạy nối tiếp trên một bộ dữ liệu |
| Kiểm thử giao diện | Một phần | Chụp 36 màn hình bằng Chromium (tài liệu 09), đo tương phản chữ. Chưa kiểm tra hộp hỏi lại, ô lọc, thao tác bàn phím bằng tay |
| Kiểm thử chấp nhận (UAT) | **Chưa làm** | Mục 12.6 |
| Kiểm thử trên môi trường thật (Render, Neon) | **Chưa làm** | Render dựng image thành công; trạng thái chạy cuối cùng chưa xác minh |

Kịch bản tự động **không chạy JavaScript**: hộp hỏi lại `data-confirm`, ô lọc `data-filter`, tính tiền tạm trên màn hình lập hóa đơn chỉ được kiểm qua ảnh chụp, không qua kịch bản.

Mỗi lần sửa mã nên chạy lại toàn bộ kịch bản. Đề xuất đưa kịch bản vào kho mã (thư mục `tests/`) để ai cũng chạy được (TD-06).

## 12.2. Môi trường của lần chạy ngày 22/12/2026

| Thành phần | Giá trị |
|---|---|
| Máy | Máy Linux trong môi trường làm việc của Claude (không phải máy của chủ trọ, không phải Render) |
| Ứng dụng | Bản publish Release từ mã nguồn commit 7f225d6 cộng thay đổi CR-09 |
| Cấu hình | `ASPNETCORE_ENVIRONMENT=Production`, `TZ=Asia/Ho_Chi_Minh`, `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`, cổng qua biến `PORT`, chuỗi kết nối dạng `postgresql://…?sslmode=require&channel_binding=require` (giống Neon) |
| Database | PostgreSQL 16.15 trên cùng máy, bật SSL, bắt đầu từ database trống |
| Dữ liệu | Do kịch bản tự nhập: 3 phòng, khách, hợp đồng, chỉ số, hóa đơn giả lập. Không dùng dữ liệu cá nhân thật |
| Kết quả | 186 mục đạt, 0 mục hỏng. Lần chạy trước CR-09 (15:40 cùng ngày): 172 mục đạt |

## 12.3. Tổng hợp kết quả

| Phân hệ | Số trường hợp | PASS | FAIL | Not Tested |
|---|---|---|---|---|
| 1. Quản lý tài khoản | 22 | 22 | 0 | 0 |
| 2. Quản lý cơ sở và phòng trọ | 20 | 20 | 0 | 0 |
| 3. Quản lý khách thuê | 12 | 12 | 0 | 0 |
| 4. Quản lý hợp đồng thuê | 36 | 36 | 0 | 0 |
| 5. Quản lý điện, nước và dịch vụ | 39 | 39 | 0 | 0 |
| 6. Quản lý hóa đơn và thanh toán | 37 | 37 | 0 | 0 |
| 8. Quản lý vận hành và bảo trì | 11 | 11 | 0 | 0 |
| 9. Báo cáo và thống kê | 1 | 1 | 0 | 0 |
| Yêu cầu phi chức năng | 8 | 8 | 0 | 0 |
| **Cộng** | **186** | **186** | **0** | **0** |

Theo nguồn gốc mục kiểm thử: Đợt 0 14 mục, Đợt 1 28 mục, Đợt 2 32 mục, Đợt 3 35 mục, CR-08 33 mục, CR-09 14 mục, Chung 30 mục. "Đợt 0" là các mục kiểm tra lỗi L1, L4, L5, L6; các mã lỗi khác (L7, L8, L9, L12) được tính vào đợt đã sửa lỗi đó.

Các trường hợp kiểm thử tay ở mục 12.6 (Not Tested) không tính vào bảng trên.

## 12.4. Danh sách trường hợp đã chạy

Mã `TC-nnn` theo đúng thứ tự dòng trong kết quả chạy (dòng thứ nnn). Các trường hợp chạy nối tiếp nhau: điều kiện trước của một trường hợp là dữ liệu do các trường hợp trước tạo ra (ví dụ TC-088 cần hóa đơn kỳ 1 ở TC-086 còn nợ sau TC-087). Cột **Tham chiếu** ghi mã quy tắc BR, mã lỗi L đã sửa ở Đợt 0, mã NFR hoặc mã yêu cầu thay đổi CR.

Database mới có nước tính theo người (TC-027). Ngay sau TC-028, kịch bản thêm mức giá nước 15.000đ mỗi số theo đồng hồ, áp dụng từ 400 ngày trước, để các trường hợp TC-029 đến TC-172 kiểm luồng tính theo đồng hồ như trước CR-09. TC-173 đến TC-186 đổi lại nước tính theo người từ hôm nay và kiểm luồng mới.

### 1. Quản lý tài khoản

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-001 | 1.1 |  | Mở trang Phòng khi chưa đăng nhập | Bị chuyển về trang Đăng nhập | Như mong đợi | PASS |
| TC-002 | 1.1 | NFR03 | Môi trường Production, đăng nhập `admin` / `Admin@123` | Báo sai tài khoản; mật khẩu mặc định không dùng được | Như mong đợi | PASS |
| TC-003 | 1.1 |  | Đăng nhập đúng mật khẩu, gõ tên đăng nhập `Admin` (chữ hoa) | Đăng nhập được | Như mong đợi | PASS |
| TC-004 | 1.1 | NFR06 | Đăng nhập qua proxy gửi `X-Forwarded-Proto: https` | Cookie đăng nhập có cờ Secure và HttpOnly | Như mong đợi | PASS |
| TC-005 | 1.2 |  | Mở trang Phòng sau khi đăng nhập bằng mật khẩu ban đầu | Bị chuyển tới trang Đổi mật khẩu | Như mong đợi | PASS |
| TC-006 | 1.2 |  | Mở trang Đổi mật khẩu lần đầu | Trang không có menu | Như mong đợi | PASS |
| TC-007 | 1.2 |  | Đổi mật khẩu, nhập sai mật khẩu hiện tại | Báo mật khẩu hiện tại không đúng, không đổi | Như mong đợi | PASS |
| TC-008 | 1.2 |  | Mật khẩu mới dưới 8 ký tự | Báo cần ít nhất 8 ký tự | Như mong đợi | PASS |
| TC-009 | 1.2 |  | Nhập lại mật khẩu không khớp | Báo hai mật khẩu không giống nhau | Như mong đợi | PASS |
| TC-010 | 1.2 |  | Đổi mật khẩu hợp lệ | Hiện mã khôi phục 16 ký tự, 4 nhóm | Như mong đợi (mã thử không ghi vào tài liệu) | PASS |
| TC-011 | 1.2 |  | Mở lại trang mã khôi phục | Không hiện lại mã | Như mong đợi | PASS |
| TC-012 | 1.2 | NFR04 | Đổi mật khẩu khi một máy khác đang đăng nhập | Máy kia bị đăng xuất | Như mong đợi | PASS |
| TC-013 | 1.2 | NFR04 | Đọc cột `RecoveryCodeHash` trong database | Không chứa mã khôi phục dạng đọc được | Như mong đợi | PASS |
| TC-014 | 1.1 | NFR04 | Nhập sai mật khẩu 5 lần, lần 6 nhập đúng | Tạm khóa, nhập đúng cũng không vào | Như mong đợi | PASS |
| TC-015 | 1.1 |  | Phiên đang đăng nhập ở máy khác khi tài khoản bị tạm khóa | Không bị ảnh hưởng | Như mong đợi | PASS |
| TC-016 | 1.2 |  | Quên mật khẩu, nhập mã khôi phục sai | Bị từ chối | Như mong đợi | PASS |
| TC-017 | 1.2 |  | Quên mật khẩu, nhập mã đúng nhưng gõ chữ thường, có khoảng trắng | Đặt lại được, cấp mã mới | Như mong đợi | PASS |
| TC-018 | 1.2 |  | Dùng lại mã khôi phục vừa dùng | Bị từ chối | Như mong đợi | PASS |
| TC-019 | 1.1 |  | Đăng nhập bằng mật khẩu mới sau khi đặt lại | Vào được, hết tạm khóa | Như mong đợi | PASS |
| TC-020 | 1.2 |  | Đổi tên đăng nhập | Lưu được | Như mong đợi | PASS |
| TC-021 | 1.1 |  | Đăng nhập bằng tên mới | Vào được | Như mong đợi | PASS |
| TC-022 | 1.2 |  | Tạo mã khôi phục mới ở trang Tài khoản | Hiện mã mới | Như mong đợi | PASS |

### 2. Quản lý cơ sở và phòng trọ

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-024 | 2.1.2 |  | Lưu tài khoản nhận tiền thiếu số tài khoản hoặc tên chủ tài khoản | Báo cần đủ ba ô, không lưu | Như mong đợi | PASS |
| TC-025 | 2.1.1 |  | Lưu thông tin cơ sở và tài khoản nhận tiền đầy đủ | Lưu được | Như mong đợi | PASS |
| TC-026 | 2.1.1 |  | Mở lại trang Cấu hình rồi lưu, không sửa gì | Dữ liệu không đổi | Như mong đợi | PASS |
| TC-029 | 2.2.2 |  | Thêm 3 phòng P101 (20,5 m²), P102, P103 | Đọc lại đúng diện tích và giá | Như mong đợi: P101 20,50 m², 3.000.000đ | PASS |
| TC-030 | 2.2.2 |  | Thêm phòng mã `p101` khi đã có `P101` | Báo mã phòng đã tồn tại | Như mong đợi | PASS |
| TC-031 | 2.2.2 |  | Sửa phòng, giữ diện tích 20,5 | Diện tích vẫn 20,5 | Như mong đợi: 20,50 | PASS |
| TC-032 | 2.2.2 |  | Đọc phòng mới trong database | Phòng thuộc cơ sở mặc định | Như mong đợi | PASS |
| TC-033 | 2.2.3 | L8 | Mở form thêm phòng | Ô trạng thái không có "Đang thuê" | Như mong đợi | PASS |
| TC-034 | 2.2.3 | L8 | Gửi thẳng trạng thái "Đang thuê" qua form | Bị bỏ qua | Như mong đợi | PASS |
| TC-035 | 2.2.2 |  | Xóa phòng nhập nhầm (chưa có hợp đồng) | Phòng bị xóa | Như mong đợi | PASS |
| TC-063 | 2.3.1 |  | Khai báo đồ đạc của phòng | Lưu được | Như mong đợi | PASS |
| TC-064 | 2.3.1 |  | Món đồ thiếu tên, số lượng 0 | Báo lỗi | Như mong đợi | PASS |
| TC-066 | 2.3.2 |  | Số hỏng, mất lớn hơn số lượng | Bị từ chối | Như mong đợi | PASS |
| TC-080 | 2.2.3 | L8 | Mở trang sửa phòng đang có khách | Không có ô trạng thái | Như mong đợi | PASS |
| TC-081 | 2.2.3 | L8 | Gửi trạng thái "Trống" cho phòng đang có khách | Trạng thái không đổi | Như mong đợi | PASS |
| TC-082 | 2.2.2 |  | Ngừng hoặc xóa phòng đang có khách | Bị từ chối | Như mong đợi | PASS |
| TC-152 | 2.2.3 |  | Ngừng sử dụng phòng đã từng thuê | Không còn trong sơ đồ phòng và trong danh sách lập hợp đồng | Như mong đợi | PASS |
| TC-153 | 2.2.3 |  | Dùng lại phòng đã ngừng | Phòng trở lại | Như mong đợi | PASS |
| TC-155 | 2.3.1 |  | Bỏ món đồ đã có trong biên bản | Chỉ ghi ngày bỏ, giữ lịch sử | Như mong đợi | PASS |
| TC-156 | 2.3.1 |  | Bỏ món đồ nhập nhầm | Xóa hẳn | Như mong đợi | PASS |

### 3. Quản lý khách thuê

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-036 | 3.1.1 |  | Thêm khách trùng số CCCD với khách đã có | Cảnh báo, chưa lưu | Như mong đợi | PASS |
| TC-037 | 3.1.1 |  | Số CCCD sai định dạng | Bị từ chối | Như mong đợi | PASS |
| TC-038 | 3.1.1 | L5 | Mở trang sửa khách thuê | Mở được (mã 200) | Như mong đợi | PASS |
| TC-039 | 3.1.1 | L5 | Lưu thông tin khách đã sửa | Lưu được | Như mong đợi | PASS |
| TC-040 | 3.1.1 | L5 | Số điện thoại sai định dạng | Báo lỗi | Như mong đợi | PASS |
| TC-052 | 3.2.1 |  | Thêm người ở cùng không có số điện thoại | Lưu được | Như mong đợi | PASS |
| TC-053 | 3.2.1 |  | Ngày đến trước ngày bắt đầu hợp đồng | Bị từ chối | Như mong đợi | PASS |
| TC-054 | 3.2.1 |  | Chọn người đã có hồ sơ làm người ở cùng | Lưu được | Như mong đợi | PASS |
| TC-055 | 3.2.1 |  | Đếm số người đang ở | Gồm cả người đứng tên | Như mong đợi | PASS |
| TC-056 | 3.2.2 |  | Ngày đi trước ngày đến | Bị từ chối | Như mong đợi | PASS |
| TC-057 | 3.2.2 |  | Ghi ngày đi | Vẫn giữ trong lịch sử; không còn tính vào số người | Như mong đợi | PASS |
| TC-058 | 3.1.1 |  | Xem danh sách khách | Người ở cùng hiện phòng đang ở | Như mong đợi | PASS |

### 4. Quản lý hợp đồng thuê

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-041 | 4.1.2 |  | Mở form lập hợp đồng | Cọc điền sẵn 1 tháng, tạm ứng 2 tháng tiền phòng | Như mong đợi | PASS |
| TC-042 | 4.2.2 | L7 | Xem hợp đồng vừa lập | Chưa ghi tiền, báo còn thiếu | Như mong đợi | PASS |
| TC-043 | 4.2.1 |  | Ghi tạm ứng vượt mức thỏa thuận | Bị từ chối | Như mong đợi | PASS |
| TC-044 | 4.2.1 |  | Ngày nhận tiền ở tương lai | Bị từ chối | Như mong đợi | PASS |
| TC-045 | 4.2.1 | L7 | Ghi tiền cọc và tạm ứng khách nộp | Lưu được | Như mong đợi | PASS |
| TC-046 | 4.2.1 |  | Chọn chuyển khoản, bỏ trống mã giao dịch | Bị từ chối | Như mong đợi | PASS |
| TC-047 | 4.2.1 |  | Chuyển khoản có mã giao dịch | Lưu được | Như mong đợi | PASS |
| TC-048 | 4.2.1 |  | Dùng lại mã giao dịch đã ghi | Bị từ chối | Như mong đợi | PASS |
| TC-049 | 4.2.2 |  | Khách nộp thiếu | Vẫn hiện số còn thiếu | Như mong đợi | PASS |
| TC-050 | 4.2.2 |  | Hủy khoản tiền cọc, tạm ứng không ghi lý do | Bị từ chối | Như mong đợi | PASS |
| TC-051 | 4.2.2 |  | Hủy khoản ghi nhầm có lý do | Không xóa dòng; số dư tính lại | Như mong đợi | PASS |
| TC-059 | 4.5 |  | Xem hồ sơ khách | Ghi các lần ở cùng | Như mong đợi | PASS |
| TC-060 | 4.3.4 |  | Đổi giá và mức cọc giữa hạn | Lưu lịch sử; giá tháng này giữ nguyên | Như mong đợi: tháng này 3.000.000đ, từ tháng 1/2027 3.300.000đ | PASS |
| TC-061 | 4.3.4 |  | Lưu form đổi điều khoản mà không đổi gì | Không ghi lịch sử | Như mong đợi | PASS |
| TC-062 | 4.1.3 |  | In hợp đồng PDF | Có bên thuê, người ở cùng, phụ lục thay đổi | Như mong đợi | PASS |
| TC-065 | 4.4.1, 2.3.2 |  | Lưu biên bản nhận phòng | Cập nhật tình trạng đồ; không tính tiền đền | Như mong đợi | PASS |
| TC-067 | 4.4.1 |  | Sửa biên bản đã lưu | Không nhân đôi dòng kiểm kê | Như mong đợi | PASS |
| TC-068 | 4.4.1 |  | In biên bản nhận phòng | Có tệp PDF | Như mong đợi | PASS |
| TC-079 | 4.1.2 |  | Lập 3 hợp đồng | Lưu được, ghi ngày giờ | Như mong đợi | PASS |
| TC-083 | 4.3.1 | L6 | Hợp đồng đã quá hạn | Hiện trong cảnh báo | Như mong đợi | PASS |
| TC-084 | 4.3.1 | L6 | Hợp đồng sắp hết hạn | Hiện trong cảnh báo | Như mong đợi | PASS |
| TC-110 | 4.3.1 | L6 | Hợp đồng quá hạn và khách không gia hạn | Nhắc làm trả phòng | Như mong đợi | PASS |
| TC-134 | 4.3.3 |  | Khách không gia hạn, lập hóa đơn kế tiếp | Tạm ứng trừ vào hóa đơn và ghi vào sổ | Như mong đợi | PASS |
| TC-135 | 4.3.3 |  | Hợp đồng khác cùng kỳ | Không bị trừ tạm ứng | Như mong đợi | PASS |
| TC-136 | 4.3.3 |  | Ghi thêm tạm ứng sau khi khách báo không gia hạn | Không cho | Như mong đợi | PASS |
| TC-147 | 4.4.1 |  | Lập biên bản trả phòng | So với lúc nhận, tính tiền đền | Như mong đợi | PASS |
| TC-148 | 4.4.1 |  | Mở form biên bản trả phòng | Hiện tình trạng lúc nhận | Như mong đợi | PASS |
| TC-149 | 4.4.2, 4.2.3 |  | Trả phòng P102 còn nợ, có tiền đền | Hoàn cọc và tạm ứng sau khi trừ nợ và tiền đền | Như mong đợi: số hoàn −194.000đ, tức khách trả thêm | PASS |
| TC-150 | 4.4.2 |  | Trả phòng | Lưu tiền đền bù và tiền hoàn vào hợp đồng | Như mong đợi | PASS |
| TC-151 | 4.4.1 |  | Sửa biên bản của hợp đồng đã kết thúc | Không cho | Như mong đợi | PASS |
| TC-157 | 4.1.2 |  | Lập hợp đồng với người đứng tên thiếu CCCD | Bị từ chối | Như mong đợi | PASS |
| TC-160 | 4.3.2 |  | Gia hạn với ngày mới không sau ngày cũ | Bị từ chối | Như mong đợi | PASS |
| TC-161 | 4.3.2 |  | Gia hạn kèm giá mới 2.100.000đ | Lưu vào lịch sử | Như mong đợi | PASS |
| TC-162 | 4.3.2 | L12 | Lập hóa đơn khi kỳ hạn cũ chưa hết | Giá mới chưa áp dụng | Như mong đợi | PASS |
| TC-163 | 4.3.2 | L12 | Lập hóa đơn từ tháng có hiệu lực | Tính giá mới | Như mong đợi: tiền phòng 3.300.000đ | PASS |
| TC-183 | 4.4.1 | CR-09 | Mở form biên bản nhận phòng khi nước tính theo người | Không có ô chỉ số nước, vẫn có ô chỉ số điện | Như mong đợi | PASS |

### 5. Quản lý điện, nước và dịch vụ

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-027 | 5.1.2 | BR29, CR-09 | Kiểm tra dữ liệu khởi tạo của database mới | Điện 3.800đ mỗi số; Nước 100.000đ mỗi người; Dịch vụ chung 150.000đ mỗi phòng | Như mong đợi: đúng 3 dịch vụ, nước có cách tính theo người | PASS |
| TC-028 | 5.1.1 |  | Mở trang Dịch vụ | Hiện đơn giá và cách tính hiện hành, gồm "100.000đ mỗi người" | Như mong đợi | PASS |
| TC-078 | 5.1.3 |  | Lập hợp đồng mới | Tự có Dịch vụ chung từ ngày bắt đầu | Như mong đợi | PASS |
| TC-085 | 5.2.1 |  | Ghi chỉ số có phần lẻ 150,5 | Lưu đúng 150,5 | Như mong đợi: 150,50 | PASS |
| TC-111 | 5.1.1 |  | Thêm dịch vụ tính theo số lượng kèm đơn giá | Lưu được | Như mong đợi | PASS |
| TC-112 | 5.1.1 |  | Thêm dịch vụ trùng tên | Bị chặn | Như mong đợi | PASS |
| TC-113 | 5.1.1 |  | Thêm dịch vụ không có đơn giá | Bị từ chối | Như mong đợi | PASS |
| TC-114 | 5.1.3 |  | Đăng ký Gửi xe 2 xe cho hợp đồng | Lưu được | Như mong đợi | PASS |
| TC-115 | 5.1.3 |  | Đăng ký trùng dịch vụ đang dùng | Bị chặn | Như mong đợi | PASS |
| TC-116 | 5.1.3 |  | Thêm dịch vụ cho hợp đồng từ trang dịch vụ | Lưu được | Như mong đợi | PASS |
| TC-117 | 5.1.3 |  | Đăng ký Điện như dịch vụ thường | Không cho | Như mong đợi | PASS |
| TC-118 | 5.1.2 |  | Đổi giá điện từ hôm nay | Lưu được | Như mong đợi | PASS |
| TC-119 | 5.1.2 |  | Ghi giá Internet áp dụng từ ngày mai | Lưu được, chưa áp dụng | Như mong đợi | PASS |
| TC-120 | 5.1.2 |  | Hai mức giá trùng ngày áp dụng | Bị chặn | Như mong đợi | PASS |
| TC-123 | 5.1.2 | BR31 | Đổi giá sau khi đã lập hóa đơn | Hóa đơn đã lập không đổi | Như mong đợi | PASS |
| TC-127 | 5.1.2 |  | Xóa mức giá đã áp dụng | Không xóa được | Như mong đợi | PASS |
| TC-128 | 5.1.2 |  | Xóa mức giá chưa áp dụng | Xóa được | Như mong đợi | PASS |
| TC-129 | 5.1.1 |  | Ngừng một dịch vụ | Các hợp đồng thôi dùng từ hôm nay | Như mong đợi | PASS |
| TC-130 | 5.1.1 |  | Ngừng dịch vụ Điện | Không cho | Như mong đợi | PASS |
| TC-131 | 5.1.1 |  | Xóa dịch vụ đã có hợp đồng dùng | Không cho | Như mong đợi | PASS |
| TC-132 | 5.1.1 |  | Xóa dịch vụ nhập nhầm chưa ai dùng | Xóa được | Như mong đợi | PASS |
| TC-133 | 5.1.3 |  | Thôi dùng Gửi xe từ trang hợp đồng | Lưu được | Như mong đợi | PASS |
| TC-140 | 5.2.2 | BR35 | Sửa chỉ số khi tháng đó đã lập hóa đơn | Báo phải hủy hóa đơn trước | Như mong đợi | PASS |
| TC-141 | 5.2.2 | BR35 | Sửa lần ghi không phải gần nhất của phòng | Không cho | Như mong đợi | PASS |
| TC-142 | 5.2.2 |  | Gửi thẳng lệnh sửa khi đã có hóa đơn | Bị chặn | Như mong đợi | PASS |
| TC-143 | 5.2.1 | BR33 | Số mới nhỏ hơn số cũ | Bị từ chối | Như mong đợi | PASS |
| TC-144 | 5.2.2 |  | Sửa chỉ số không ghi lý do | Bị từ chối | Như mong đợi | PASS |
| TC-145 | 5.2.2 |  | Sửa chỉ số hợp lệ | Lưu số trước khi sửa và lý do; số cũ của tháng không đổi | Như mong đợi | PASS |
| TC-146 | 5.2.5 |  | Mở trang phòng | Hiện lịch sử chỉ số và các lần sửa | Như mong đợi | PASS |
| TC-158 | 5.1.3 |  | Lập hợp đồng mới | Chỉ tự có dịch vụ đánh dấu tự thêm | Như mong đợi | PASS |
| TC-159 | 5.2.1 | BR32, L9 | Khách mới ở phòng vừa đổi khách, mở trang ghi chỉ số | Số cũ nối tiếp chỉ số của khách trước (sau khi sửa) | Như mong đợi: điện cũ 110, nước cũ 8 | PASS |
| TC-173 | 5.1.2 | BR29, CR-09 | Ở trang Nước, đổi cách tính sang theo số người ở, 100.000đ, áp dụng từ hôm nay | Lưu mức giá mới kèm cách tính; danh sách dịch vụ hiện "Theo số người ở", "100.000đ mỗi người" | Như mong đợi | PASS |
| TC-174 | 5.2.1 | CR-09 | Mở trang Điện nước khi nước tính theo người | Không có ô số nước; ghi rõ nước tính theo người | Như mong đợi | PASS |
| TC-175 | 5.2.1 | BR32, CR-09 | Lưu chỉ số chỉ nhập số điện | Lưu được; số nước của phòng giữ nguyên (số mới bằng số cũ) | Như mong đợi: P101 nước 22 đến 22, P102 nước 8 đến 8 | PASS |
| TC-176 | 5.2.2 | CR-09 | Mở trang sửa chỉ số của lần ghi khi nước tính theo người | Không có ô số nước | Như mong đợi | PASS |
| TC-177 | 5.2.2 | BR35, CR-09 | Sửa số điện của lần ghi đó | Số điện đổi, số nước không đổi | Như mong đợi | PASS |
| TC-184 | 5.1.2 | CR-09 | Xem trang hợp đồng | Ghi "100.000đ mỗi người" | Như mong đợi | PASS |
| TC-185 | 5.2.5 | CR-09 | Xem chỉ số trên trang phòng | Lần ghi khi nước tính theo người hiện "Tính theo người" | Như mong đợi | PASS |
| TC-186 | 5.1.2 | CR-09 | Gửi thẳng cách tính "theo người" cho điện | Điện vẫn lưu theo đồng hồ | Như mong đợi | PASS |

### 6. Quản lý hóa đơn và thanh toán

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-086 | 6.1.1 |  | Lập hóa đơn kỳ 1 phòng P101 | Tổng tiền đúng theo cách tính | Như mong đợi: 3.401.900đ | PASS |
| TC-087 | 6.2.1 |  | Thu một phần 1.000.000đ | Lưu được, hóa đơn còn nợ | Như mong đợi | PASS |
| TC-088 | 6.1.1 | L1 | Lập hóa đơn kỳ 2 khi kỳ 1 còn nợ | Hóa đơn kỳ 2 **không** cộng nợ kỳ 1 | Như mong đợi: tổng 3.400.000đ, nợ cũ 2.401.900đ chỉ ghi kèm | PASS |
| TC-089 | 6.1.1 | L1 | Màn hình xem trước khi lập | Có ghi nợ cũ để biết | Như mong đợi | PASS |
| TC-090 | 6.3.1 | L1 | Tổng công nợ | Không tính trùng nợ cũ | Như mong đợi: 16.083.900đ (cách tính cũ ra 23.626.800đ) | PASS |
| TC-092 | 6.1.5 |  | Xem chi tiết hóa đơn | Nợ cũ tách riêng, không nằm trong tổng | Như mong đợi | PASS |
| TC-093 | 6.2.1 |  | Thu vượt số còn thiếu | Bị từ chối | Như mong đợi | PASS |
| TC-094 | 6.2.1 |  | Thu đủ kỳ 2 | Hóa đơn kỳ 2 Đã thu đủ | Như mong đợi | PASS |
| TC-095 | 6.3.1 | L1 | Công nợ sau khi thu đủ kỳ 2 | Giảm đúng bằng số vừa thu | Như mong đợi: 12.683.900đ | PASS |
| TC-096 | 6.2.2 |  | Mở trang hóa đơn còn nợ | Có mã QR và nút Tải ảnh QR | Như mong đợi | PASS |
| TC-097 | 6.2.2 |  | Tải ảnh QR | Trả về ảnh | Như mong đợi | PASS |
| TC-098 | 6.2.3 |  | Chọn chuyển khoản, bỏ trống mã giao dịch | Bị từ chối | Như mong đợi | PASS |
| TC-099 | 6.2.3 |  | Dùng mã giao dịch đã ghi cho tiền cọc | Bị từ chối | Như mong đợi | PASS |
| TC-100 | 6.2.3 |  | Ghi nhận chuyển khoản có mã | Lưu được | Như mong đợi | PASS |
| TC-101 | 6.2.3 |  | Mã giao dịch trùng | Bị từ chối | Như mong đợi | PASS |
| TC-102 | 6.2.4 |  | Hủy khoản thu ghi nhầm | Số còn phải thu tính lại | Như mong đợi | PASS |
| TC-103 | 6.2.4 |  | Dùng lại mã giao dịch của khoản đã hủy | Lưu được | Như mong đợi | PASS |
| TC-104 | 6.2.5 |  | Xem lịch sử thu tiền theo tháng | Tách tiền mặt, chuyển khoản | Như mong đợi | PASS |
| TC-105 | 6.1.3 |  | Hủy hóa đơn chưa thu | Hủy được | Như mong đợi | PASS |
| TC-106 | 6.1.3 | L4 | Hóa đơn đã hủy | Không còn form thu tiền | Như mong đợi | PASS |
| TC-107 | 6.1.3 | L4 | Gửi thẳng lệnh thu cho hóa đơn đã hủy | Bị chặn | Như mong đợi | PASS |
| TC-108 | 6.1.3 | L4 | Hóa đơn đã hủy | Không có QR; PDF ghi đã hủy | Như mong đợi | PASS |
| TC-109 | 6.1.3 |  | Lập lại hóa đơn cho kỳ đã hủy | Lập được | Như mong đợi | PASS |
| TC-121 | 6.1.1 | BR30 | Lập hóa đơn có dịch vụ theo phòng, theo số lượng, theo số người | Tính đúng; số người gồm người đứng tên | Như mong đợi: Dịch vụ chung 1 × 150.000; Gửi xe 2 × 100.000; Internet 2 × 50.000 | PASS |
| TC-122 | 6.1.1 | BR31 | Giá áp dụng từ ngày mai và giá điện từ hôm nay | Giá ngày mai chưa tính; giá điện hôm nay đã tính | Như mong đợi: 49,5 số × 4.000 | PASS |
| TC-124 | 6.1.1 |  | Hợp đồng không đăng ký dịch vụ | Không tính dịch vụ đó | Như mong đợi | PASS |
| TC-125 | 6.1.5 |  | Xem chi tiết hóa đơn | Ghi tên dịch vụ và cách tính | Như mong đợi | PASS |
| TC-126 | 6.1.6 |  | Xuất PDF hóa đơn | Ghi tên từng dịch vụ | Như mong đợi | PASS |
| TC-137 | 6.1.1 |  | Sửa chữa khách chịu, lập hóa đơn kế tiếp | Cộng vào hóa đơn đúng một lần | Như mong đợi | PASS |
| TC-139 | 6.1.3 |  | Hủy hóa đơn đã trừ tạm ứng | Tạm ứng trả lại sổ | Như mong đợi | PASS |
| TC-164 | 6.1.6 | NFR12 | Xuất PDF khi chạy trên Linux | Tạo được tệp, đủ chữ tiếng Việt | Như mong đợi | PASS |
| TC-165 | 6.2.2 |  | Đọc nội dung ảnh QR | Đọc được, đúng số tiền còn nợ | Như mong đợi | PASS |
| TC-178 | 6.1.1 | BR14, CR-09 | Lập hóa đơn phòng có 2 người ở, gồm người đứng tên | Dòng nước = 2 × 100.000, không có số cũ, số mới | Như mong đợi: 200.000đ | PASS |
| TC-179 | 6.1.1 | BR14, CR-09 | Lập hóa đơn phòng 1 người ở | Dòng nước 1 × 100.000 | Như mong đợi: 100.000đ | PASS |
| TC-180 | 6.1.5 | CR-09 | Xem chi tiết hóa đơn và sổ tháng | Ghi "2 người × 100.000" và "2 người" | Như mong đợi | PASS |
| TC-181 | 6.1.6 | CR-09 | Xuất PDF hóa đơn | Có dòng "Tiền nước (theo người)", số lượng "2 người" | Như mong đợi | PASS |
| TC-182 | 6.1.1 | BR31, CR-09 | Xem lại hóa đơn lập trước khi đổi cách tính | Vẫn tính theo đồng hồ, tổng không đổi | Như mong đợi: 4 số × 15.000 | PASS |

### 8. Quản lý vận hành và bảo trì

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-069 | 8.1.2 |  | Ghi việc sửa chữa kèm hẹn thợ | Trạng thái Đang làm | Như mong đợi | PASS |
| TC-070 | 8.1.3 |  | Ngày làm xong ở tương lai | Bị từ chối | Như mong đợi | PASS |
| TC-071 | 8.1.3 |  | Ghi kết quả, khách chịu tiền | Báo sẽ cộng vào hóa đơn kế tiếp | Như mong đợi | PASS |
| TC-072 | 8.1.3 |  | Sửa xong một món đồ | Món đồ trở lại Tốt | Như mong đợi | PASS |
| TC-073 | 8.1.3 |  | Lắp thêm đồ xong | Món mới vào danh sách đồ của phòng | Như mong đợi | PASS |
| TC-074 | 8.1.1 |  | Lắp thêm không có tên đồ | Bị từ chối | Như mong đợi | PASS |
| TC-075 | 8.1.3 |  | Hủy việc chưa làm, có lý do | Hủy được | Như mong đợi | PASS |
| TC-076 | 8.2 |  | Xem sổ sửa chữa | Hiện lịch sử | Như mong đợi | PASS |
| TC-077 | 8.2 |  | Mở trang phòng | Hiện các lần sửa gần đây | Như mong đợi | PASS |
| TC-138 | 8.1.3 |  | Sửa kết quả sửa chữa đã vào hóa đơn | Không cho | Như mong đợi | PASS |
| TC-154 | 8.1.3 |  | Phòng trống, chọn khách chịu tiền sửa | Không cho | Như mong đợi | PASS |

### 9. Báo cáo và thống kê

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-091 | 9.1 | L1 | Tổng công nợ trên trang Tổng quan | Bằng số ở trang Công nợ | Như mong đợi | PASS |

### Yêu cầu phi chức năng

| Mã | Chức năng | Tham chiếu | Trường hợp | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|---|---|
| TC-023 | NFR |  | Mở lần lượt mọi trang trong menu (chạy trên Linux) | Mọi trang trả về bình thường | Như mong đợi | PASS |
| TC-166 | NFR | NFR20 | Đọc thời điểm lưu trong database | Là giờ Việt Nam | Như mong đợi: 22/12/2026 15:40 | PASS |
| TC-167 | NFR | NFR06 | Khởi động lại máy chủ | Người dùng vẫn còn đăng nhập (khóa cookie lưu trong database) | Như mong đợi | PASS |
| TC-168 | NFR | NFR05 | Mở form trước khi khởi động lại, gửi sau | Gửi được (mã 200) | Như mong đợi | PASS |
| TC-169 | NFR | NFR03 | Khởi động lần hai | Không tạo trùng tài khoản, cơ sở, dịch vụ | Như mong đợi | PASS |
| TC-170 | NFR | NFR19 | Không dùng hơn 1 phút | Không còn giữ kết nối rảnh tới database, để Neon được ngủ | Như mong đợi: 1 kết nối còn 0 | PASS |
| TC-171 | NFR | NFR19 | Dùng lại sau khi database ngủ | Vào được bình thường | Như mong đợi | PASS |
| TC-172 | NFR | NFR02 | Đo bộ nhớ sau toàn bộ kịch bản | Dưới 512 MB | Như mong đợi: 186 MB | PASS |

## 12.5. Các kiểm tra khác đã chạy

| Mã | Kiểm tra | Cách làm | Kết quả thực tế | Trạng thái |
|---|---|---|---|---|
| KT-01 | Nâng cấp dữ liệu cũ qua 6 migration | Khôi phục bản dữ liệu của phiên bản trước Đợt 1 vào PostgreSQL, chạy ứng dụng để tự migrate, mở các trang chính | Migrate xong, các trang mở được. Lần chạy lại sau CR-09 (22/12/2026 16:52): nước giữ mức 15.000đ mỗi số từ ban đầu và có thêm mức 100.000đ mỗi người từ 01/12/2026 | PASS |
| KT-02 | Database tạo mới chỉ từ migration | Chạy ứng dụng trên database trống, đọc cấu trúc bảng | 21 bảng và `__EFMigrationsHistory`; cấu trúc ghi ở tài liệu 07 | PASS |
| KT-03 | Tương phản chữ trên các trang mới | Đo màu chữ và nền tính toán trong trình duyệt | Thấp nhất 6,28:1 (mức AA cần 4,5:1) | PASS |
| KT-04 | Mọi action POST có `[ValidateAntiForgeryToken]` | Đếm `[HttpPost]` và `[ValidateAntiForgeryToken]` trong từng controller | Số lượng khớp ở 14 controller | PASS |
| KT-05 | Đọc chuỗi kết nối nhiều dạng | Chạy ứng dụng với 6 dạng giá trị (URL, có chữ `psql`, có dấu nháy, có khoảng trắng, key=value, sai dạng) | 5 dạng khởi động được; dạng sai dừng với thông báo rõ, log không lộ chuỗi | PASS |
| KT-06 | Ảnh chụp 36 màn hình | Chromium tự động, dữ liệu giả lập | Không có lỗi trang khi chụp | PASS |
| KT-07 | Nội dung kho GitHub sau commit 6c73ee0 | So từng tệp trong kho với bản làm việc | Khớp; không có `appsettings.Development.json`, `.env`, tệp `.user` | PASS |
| KT-08 | Dựng image Docker trên Render | Render dựng từ `Dockerfile` | Dựng thành công (theo log người dùng gửi) | PASS |
| KT-09 | Website chạy trên Render với Neon | Mở địa chỉ Render, đăng nhập | Chưa có kết quả cuối sau commit 7f225d6 | Not Tested |

Các kiểm tra KT-01 đến KT-07 chạy ngày 22/12/2026 trong môi trường mục 12.2.

## 12.6. Trường hợp kiểm thử tay chưa chạy (UAT)

Chủ nhà trọ hoặc người kiểm thử làm trên trình duyệt thật, ghi kết quả vào cột Trạng thái.

| Mã | Chức năng | Điều kiện trước | Các bước | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|---|
| UAT-01 | 1.1 | Website trên Render đã chạy | Mở địa chỉ Render lần đầu trong ngày | Trang đăng nhập hiện sau tối đa khoảng 1 phút | Not Tested |
| UAT-02 | 1.2 | Mới deploy | Đăng nhập bằng `AdminPassword`, đổi mật khẩu, chép mã khôi phục | Vào được Tổng quan | Not Tested |
| UAT-03 | Chung | Đã đăng nhập | Bấm Trả phòng, Hủy hóa đơn, Xóa phòng | Hộp hỏi lại hiện đúng câu hỏi; bấm Không thì không làm gì | Not Tested |
| UAT-04 | 3.1.1 | Có từ 3 khách | Gõ một phần tên vào ô tìm kiếm | Bảng lọc ngay | Not Tested |
| UAT-05 | 6.1.1 | Đã ghi chỉ số | Ở màn hình lập hóa đơn, nhập Phí khác, Giảm trừ | Số Cộng trên màn hình đổi ngay, khớp với hóa đơn sau khi lập | Not Tested |
| UAT-06 | 6.1.1 | Đã ghi chỉ số | Nhập Giảm trừ là số âm, hoặc lớn hơn số phải thu, rồi lập | Bị từ chối (BR42). **Đọc mã cho thấy hiện sẽ không bị từ chối** (TD-04) | Not Tested |
| UAT-07 | 6.1.6, 4.1.3 | Có hóa đơn, hợp đồng | In PDF hóa đơn, hợp đồng, biên bản ra giấy A4 | Chữ tiếng Việt đủ dấu, không tràn trang | Not Tested |
| UAT-08 | 6.2.2 | Đã khai báo tài khoản nhận tiền thật | Quét mã QR bằng ứng dụng ngân hàng (không chuyển) | Ứng dụng hiện đúng ngân hàng, số tài khoản, số tiền, nội dung | Not Tested |
| UAT-09 | Chung | Điện thoại thật | Dùng các trang chính trên điện thoại | Bảng thành dạng thẻ, thanh menu dưới dùng được | Not Tested |
| UAT-10 | Chung | | Dùng chỉ bàn phím: Tab qua form lập hợp đồng, Enter để lưu | Thấy rõ ô đang chọn; lưu được | Not Tested |
| UAT-11 | 4.4.2 | Hợp đồng còn nợ, đã lập biên bản trả phòng | Trả phòng theo hướng dẫn 9.3 | Số trả lại khách khớp tính tay | Not Tested |
| UAT-12 | 9.1 | Có dữ liệu nhiều tháng | Đối chiếu "Tiền tháng" ở Tổng quan với sổ tay | Ghi lại chênh lệch nếu có (TD-05) | Not Tested |
| UAT-13 | Vận hành | Có dữ liệu trên Neon | Sao lưu bằng `pg_dump`, khôi phục vào database riêng | Đủ dữ liệu, website chạy được trên bản khôi phục | Not Tested |
| UAT-14 | Vận hành | Có bản mới | Push, deploy trên Render, xem log | Migrate xong, đăng nhập được | Not Tested |
| UAT-15 | 1.2 | Render | Làm thủ tục `AdminPasswordReset` (tài liệu 10 mục 10.8), sau đó xóa biến | Vào được; sau khi xóa biến, khởi động lại không đổi mật khẩu | Not Tested |
| UAT-16 | Chung | | Mở website bằng Chrome, Edge, Safari trên điện thoại | Hiển thị đúng | Not Tested |
| UAT-17 | 5.1.2, 6.1.1 | Đã deploy bản có CR-09 lên Render | Mở Dịch vụ, mục Nước; ghi điện tháng này; lập hóa đơn | Nước 100.000đ mỗi người từ 01/12/2026; trang Điện nước không hỏi số nước; hóa đơn tính đúng số người | Not Tested |

## 12.7. Chức năng chưa có trường hợp kiểm thử

Chức năng ở trạng thái Đã có hoặc Một phần (tài liệu 04) mà kịch bản tự động chưa có mục nào:

| Mã | Chức năng | Trạng thái | Ghi chú |
|---|---|---|---|
| 5.2.3 | Cảnh báo chỉ số bất thường | Một phần | Nhắc dùng gấp đôi chạy bằng JavaScript, chỉ thấy qua ảnh chụp |
| 6.3.2 | Theo dõi hóa đơn quá hạn | Đã có | Nhãn trễ hạn chỉ được xem qua ảnh chụp |

Chức năng ở trạng thái Chưa có không có trường hợp kiểm thử. Khi làm các chức năng đó (tài liệu 14), viết trường hợp kiểm thử cùng lúc.

## 12.8. Danh sách nghiệm thu

Dùng khi bàn giao một bản cho chủ nhà trọ. Đánh dấu khi đã tự làm và thấy đúng.

- [ ] Toàn bộ kịch bản tự động chạy lại đạt (186 mục hoặc hơn).
- [ ] Đăng nhập, đổi mật khẩu, quên mật khẩu bằng mã khôi phục.
- [ ] Thêm phòng, đồ đạc; thêm khách; lập hợp đồng; ghi cọc và tạm ứng; in hợp đồng.
- [ ] Lập biên bản nhận phòng, in.
- [ ] Ghi chỉ số tháng; sửa một chỉ số ghi sai.
- [ ] Trang Dịch vụ, mục Nước: đúng cách tính và đơn giá nhà trọ đang thu (hiện tại 100.000đ mỗi người).
- [ ] Lập hóa đơn tháng; kiểm tra từng khoản đúng thỏa thuận; xuất PDF; quét QR.
- [ ] Thu tiền mặt, thu chuyển khoản có mã; hủy một khoản ghi nhầm.
- [ ] Công nợ, Tổng quan đúng với sổ tay.
- [ ] Gia hạn; đổi giá; khách không gia hạn.
- [ ] Biên bản trả phòng; trả phòng; số trả lại khách đúng.
- [ ] Ghi sửa chữa khách chịu; tiền vào hóa đơn kế tiếp.
- [ ] Dùng được trên điện thoại.
- [ ] Đã sao lưu và khôi phục thử một lần.
- [ ] Các giới hạn đã biết đã được giải thích cho chủ nhà trọ (tài liệu 09 mục 9.3, tài liệu 13).

## 12.9. Ma trận kiểm thử hồi quy

Khi sửa phần ở cột đầu, chạy lại các nhóm có dấu ✔. Mã trong ngoặc là các trường hợp tiêu biểu.

| Phần sửa | 1 | 2 | 3 | 4 | 5 | 6 | 8 | 9 | NFR | Trường hợp tiêu biểu |
|---|---|---|---|---|---|---|---|---|---|---|
| Đăng nhập, tài khoản, `SignInCookie` | ✔ |  |  |  |  |  |  |  |  | TC-001..022, TC-167 |
| Phòng, trạng thái phòng |  | ✔ |  | ✔ | ✔ |  |  | ✔ |  | TC-029..035, TC-080..082, TC-152..153 |
| Khách thuê, người ở cùng |  |  | ✔ | ✔ |  | ✔ |  |  |  | TC-036..040, TC-052..059, TC-121 |
| Hợp đồng: lập, gia hạn, đổi điều khoản |  |  |  | ✔ | ✔ | ✔ |  | ✔ |  | TC-041..062, TC-160..163 |
| Tiền cọc, tạm ứng |  |  |  | ✔ |  | ✔ |  |  |  | TC-042..051, TC-134..136, TC-139, TC-149 |
| Đồ đạc, biên bản |  | ✔ |  | ✔ |  |  | ✔ |  |  | TC-063..068, TC-147..151, TC-155..156 |
| Dịch vụ, đơn giá |  |  |  |  | ✔ | ✔ |  |  |  | TC-111..133, TC-158 |
| Chỉ số điện nước |  |  |  |  | ✔ | ✔ |  |  |  | TC-085, TC-140..146, TC-159, TC-174..177 |
| Cách tính nước (CR-09) |  |  |  | ✔ | ✔ | ✔ |  |  |  | TC-027, TC-173..186 |
| Tính hóa đơn (`InvoiceService`) |  |  |  | ✔ | ✔ | ✔ | ✔ | ✔ |  | TC-086..095, TC-121..126, TC-134, TC-137, TC-163 |
| Thu tiền (`PaymentService`) |  |  |  | ✔ |  | ✔ |  | ✔ |  | TC-087, TC-093..104 |
| Hủy hóa đơn |  |  |  |  | ✔ | ✔ | ✔ |  |  | TC-105..109, TC-139..142 |
| Sửa chữa |  | ✔ |  |  |  | ✔ | ✔ |  |  | TC-069..077, TC-137..138, TC-154 |
| Tổng quan, Công nợ |  |  |  |  |  | ✔ |  | ✔ |  | TC-083..084, TC-090..091, TC-110 |
| PDF, QR |  |  |  | ✔ |  | ✔ |  |  |  | TC-062, TC-068, TC-096..097, TC-108, TC-126, TC-164..165 |
| Migration, `ApplicationDbContext` | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ | Toàn bộ, kèm KT-01, KT-02 |
| `Program.cs`, Dockerfile, cấu hình | ✔ |  |  |  |  |  |  |  | ✔ | TC-001..004, TC-164..172, KT-05 |
| CSS, `site.js`, layout |  |  |  |  |  |  |  | ✔ |  | TC-023, KT-03, KT-06, UAT-03, UAT-04, UAT-09 |

Cột: 1 Tài khoản, 2 Cơ sở và phòng, 3 Khách thuê, 4 Hợp đồng, 5 Điện nước và dịch vụ, 6 Hóa đơn và thanh toán, 8 Sửa chữa, 9 Tổng quan, NFR phi chức năng.
