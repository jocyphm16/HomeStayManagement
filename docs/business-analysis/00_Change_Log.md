# 00. Nhật ký thay đổi yêu cầu

Tệp này lưu lại mọi lần yêu cầu thay đổi: đổi gì, vì sao, ảnh hưởng tới đâu. Khi có tranh luận về một quyết định, tra ở đây trước.

## 1. Các phiên bản

| Phiên bản | Thời điểm | Nội dung chính | Phân hệ | Chức năng | MVP / GĐ2 / GĐ3 |
|---|---|---|---|---|---|
| v0.1 | 21/12/2026 23:11 | Phân tích mã nguồn, đề xuất cấu trúc BFD để duyệt | 10 | 81 | 41 / 33 / 7 |
| v1.0 | 21/12/2026 23:20 | Chốt câu hỏi Q1 đến Q12, vẽ BFD tổng thể và 10 BFD phân rã | 10 | 81 | 41 / 33 / 7 |
| v1.0 bổ sung | 21/12/2026 23:32 | Thêm BFD đầy đủ một trang, DFD ngữ cảnh đến mức 2 | 10 | 81 | 41 / 33 / 7 |
| v1.1 | 21/12/2026 23:49 | Chỉ chủ nhà trọ dùng hệ thống, bỏ hướng SaaS | 9 | 70 | 38 / 31 / 1 |
| v1.2 | 21/12/2026 23:54 | Bỏ kết nối ngân hàng, xác nhận chuyển khoản thủ công | 9 | 70 | 39 / 31 / 0 |
| v1.3 | 21/12/2026 | Thêm tài liệu 00, 01, 03, 04, 06, 08; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |
| v1.4 | 22/12/2026 | Chuyển sang PostgreSQL, sửa xong Đợt 0 trong mã nguồn; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |
| v1.5 | 22/12/2026 | Thiết kế lại giao diện (CR-07): chọn hướng B, xong Design System, khung chung và Dashboard mẫu; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |
| v1.6 | 22/12/2026 | Xong giao diện mọi màn hình; xong Đợt 1 (tài khoản, cơ sở, phòng) và Đợt 2 (khách thuê, hợp đồng, cọc và tạm ứng) trong mã nguồn; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |
| v1.7 | 22/12/2026 | CR-08: làm sớm đồ đạc trong phòng, biên bản nhận và trả phòng, sửa chữa, thu tiền chuyển khoản có mã giao dịch; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |
| v1.8 | 22/12/2026 | Xong Đợt 3 trong mã nguồn: danh mục dịch vụ, đơn giá theo ngày áp dụng, dịch vụ theo hợp đồng, chỉ số gắn với phòng (sửa L9), sửa chỉ số ghi sai. Làm đúng phạm vi Đợt 3 đã có, không phải thay đổi yêu cầu; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |
| v1.9 | 22/12/2026 | CR-09: nước tính theo người, 100.000đ mỗi người mỗi tháng; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |
| v1.10 | 22/12/2026 | CR-11: nâng cấp giao diện, hướng "Biển số phòng 2.0", xong hệ thiết kế, khung chung và Tổng quan mẫu; cấu trúc chức năng không đổi | 9 | 70 | 39 / 31 / 0 |

## 2. Các thay đổi yêu cầu

### CR-01. Bổ sung BFD đầy đủ và DFD

| | |
|---|---|
| Thời điểm | 21/12/2026 23:20 |
| Yêu cầu | Vẽ một BFD đầy đủ; DFD mức ngữ cảnh, mức 0, phân rã xuống mức 1 hoặc 2; tất cả là tệp draw.io |
| Trước | Chỉ có BFD tổng thể và BFD từng phân hệ |
| Sau | Thêm `BFD_Day_du.drawio` và 4 tệp DFD. Mức 2 chỉ vẽ cho hợp đồng, điện nước, hóa đơn |
| Tài liệu bị ảnh hưởng | 05 mục 9; thêm tài liệu 10 |

### CR-02. Chỉ chủ nhà trọ dùng hệ thống

| | |
|---|---|
| Thời điểm | 21/12/2026 23:34 |
| Yêu cầu | Hệ thống chỉ dành cho chủ nhà trọ, không dành cho người thuê. Khi được hỏi thêm, bạn chọn bỏ cả tài khoản nhân viên |
| Trước | Bốn đối tượng: chủ nhà trọ, nhân viên quản lý, người thuê, quản trị nền tảng |
| Sau | Một người dùng là chủ nhà trọ. Khách thuê chỉ là dữ liệu được quản lý |
| Chức năng | Bỏ phân quyền và cấp tài khoản; bỏ cổng người thuê; viết lại phân hệ 8 theo hướng chủ nhà trọ tự ghi và tự gửi |
| Quyết định | Đổi Q2, thêm Q13 |
| Tài liệu bị ảnh hưởng | 02, 05, 09, 10; mọi BFD và DFD. Tài liệu 07 (ma trận phân quyền) không còn cần |

### CR-03. Bỏ hướng SaaS

| | |
|---|---|
| Thời điểm | 21/12/2026 23:34 |
| Yêu cầu | Bỏ hẳn phân hệ 10, bạn chọn khi được hỏi lúc xử lý CR-02 |
| Trước | Phân hệ 10 Quản trị nền tảng SaaS, 6 chức năng ở giai đoạn 3 |
| Sau | Còn 9 phân hệ. Hệ thống phục vụ một chủ nhà trọ, có thể nhiều cơ sở |
| Quyết định | Thêm Q14 |
| Tài liệu bị ảnh hưởng | 05, 09, 10; BFD tổng thể, BFD đầy đủ, DFD |

### CR-04. Xác nhận chuyển khoản thủ công

| | |
|---|---|
| Thời điểm | 21/12/2026 23:50 |
| Yêu cầu | Chủ nhà trọ tự xác nhận chuyển khoản, giống web nhà thuốc |
| Lý do | Nhận xác nhận từ ngân hàng có rủi ro về bảo mật |
| Trước | 6.2.5 Đối soát thanh toán tự động ở giai đoạn 3, có tác nhân Ngân hàng |
| Sau | 6.2.3 Xác nhận chuyển khoản, thuộc MVP: tự kiểm tra tài khoản, nhập mã giao dịch, xác nhận. DFD chỉ còn một tác nhân. Không còn giai đoạn 3 |
| Quyết định | Thêm Q15 |
| Tài liệu bị ảnh hưởng | 02, 05, 09, 10; BFD phân hệ 6, BFD đầy đủ, mọi DFD có tiến trình 6.0 |

### CR-05. Lưu vết thay đổi yêu cầu

| | |
|---|---|
| Thời điểm | 21/12/2026 23:55 |
| Yêu cầu | Mọi cập nhật yêu cầu phải được lưu vết |
| Sau | Lập tài liệu này, ghi lại cả các thay đổi trước đó |
| Tài liệu bị ảnh hưởng | Thêm 00; tài liệu 05 và 09 dẫn chiếu về đây |

### CR-06. Chuyển sang PostgreSQL, chạy trên máy chủ miễn phí

| | |
|---|---|
| Thời điểm | 22/12/2026 00:11 |
| Yêu cầu | Chuyển hệ thống sang PostgreSQL trong lúc sửa mã nguồn, để đưa lên một nơi miễn phí đủ cho 3 đến 4 phòng |
| Trước | Quyết định Q11: dùng SQL Server, bỏ phần PostgreSQL đang sửa dở |
| Sau | Dùng PostgreSQL. Cơ sở dữ liệu ở Neon, web ở Render, đều gói miễn phí. Đợt 0 làm trên PostgreSQL |
| Quyết định | Đổi Q11 |
| Mã nguồn | Lần đầu sửa mã nguồn. Migration SQL Server chuyển ra `_backup_truoc_Dot0/`; dữ liệu cũ trong SQL Server LocalDB giữ nguyên, không tự chuyển sang |
| Tài liệu bị ảnh hưởng | 01, 02 (thêm mục 8), 06, 08, 09; thêm `docs/HUONG_DAN_DEPLOY.md`. Sơ đồ BFD và DFD không đổi |

### CR-07. Thiết kế lại giao diện

| | |
|---|---|
| Thời điểm | 22/12/2026 00:29 |
| Yêu cầu | Thiết kế giao diện chất lượng như sản phẩm thương mại: đề xuất 3 hướng, chờ duyệt, lập Design System, làm Dashboard mẫu, chờ duyệt rồi mới làm các màn hình còn lại |
| Trước | Giao diện Bootstrap mặc định |
| Sau | Đề xuất ba hướng: A Sổ tháng, B Biển số phòng, C Lịch việc. **00:39 ngày 22/12/2026 bạn chọn hướng B** |
| Đã làm | Design System, khung giao diện chung (menu trái, thanh dưới trên điện thoại), Dashboard chạy trên dữ liệu thật. Sau khi bạn duyệt Dashboard (00:55 ngày 22/12/2026, "hãy tự làm hết"), làm tiếp mọi màn hình còn lại theo cùng bộ thiết kế. Đăng nhập xong vào thẳng Tổng quan; bỏ trang Home và Privacy mẫu |
| Khác với quyết định cũ | Bản yêu cầu ghi SQL Server và ba nhóm người dùng (chủ trọ, nhân viên, người thuê). Tạm giữ theo CR-06 (PostgreSQL) và CR-02 (chỉ chủ nhà trọ) cho tới khi bạn nói khác |
| Giới hạn | Không đổi nghiệp vụ và cơ sở dữ liệu. Lọc theo cơ sở, tầng, loại phòng chờ Đợt 6 vì chưa có dữ liệu |
| Tài liệu bị ảnh hưởng | Thêm `docs/design/DESIGN_SYSTEM.md` và `docs/design/thanh-phan.html` |

### CR-08. Làm sớm quản lý đồ đạc, bàn giao, sửa chữa và thu chuyển khoản

| | |
|---|---|
| Thời điểm | 22/12/2026 07:54 đến 08:02 |
| Yêu cầu | "thêm QR chuyển khoản, thêm phần ghi lại sửa chữa, quản lí các chi phí phụ thêm, yêu cầu bám sát với BFD và DFD đã thống nhất". Sau đó làm rõ: ghi lại phòng nào vừa sửa gì, thêm gì, nội thất có những gì để lúc cho thuê và lúc hết thuê kiểm tra hỏng hóc, bù trừ. 08:02 bạn đồng ý với cách hiểu và các mặc định tôi đề xuất |
| Lý do | Chủ trọ cần biết tình trạng đồ đạc từng phòng và trừ tiền đền vào cọc khi khách trả phòng |
| Trước | 2.3.1, 2.3.2, 4.4.1 ở Đợt 7; 8.1.1 đến 8.1.3, 8.2 ở Đợt 8 (giai đoạn 2). 6.2.2 đến 6.2.5 ở Đợt 4 |
| Sau | Làm ngay thành Đợt 2b, trước Đợt 3. Các chức năng vẫn giữ nhãn giai đoạn trong BFD. Làm luôn phần trừ tiền đền vào cọc của 4.2.3; hóa đơn tất toán (6.1.2) vẫn ở Đợt 5. "Chi phí phụ thêm" hiểu là chi phí sửa chữa, lắp thêm đồ và ai chịu; phiếu chi, sổ quỹ (phân hệ 7) chưa làm |
| Bám sát BFD, DFD | Không thêm chức năng ngoài BFD. Dữ liệu đi đúng kho trong DFD: đồ đạc ở D3, biên bản ở D5, sửa chữa ở D9; hóa đơn (6.1) đọc chi phí khách chịu từ D9; thu tiền (6.2) ghi D7. Không làm mã QR cho tiền cọc vì DFD 4.2 không có luồng này |
| Tài liệu bị ảnh hưởng | 02 (mục 8), 08 (Đợt 2b, mục 4 và 7), 10 (cột bảng hiện có). Sơ đồ BFD và DFD không đổi |

### CR-09. Tiền nước tính theo người

| | |
|---|---|
| Thời điểm | 22/12/2026 16:43 |
| Yêu cầu | "sửa lại cấu hình phòng là 100k/người tiền nước" |
| Lý do | Nhà trọ thu tiền nước theo đầu người, không theo số trên đồng hồ |
| Trước | BR29: nước 15.000đ mỗi số (giá tạm), luôn tính theo đồng hồ; mỗi tháng ghi số nước của từng phòng |
| Sau | Nước 100.000đ mỗi người mỗi tháng. Số người đếm vào ngày ghi chỉ số, gồm người đứng tên và người ở cùng (như BR14). Mỗi mức giá của nước ghi kèm cách tính (theo đồng hồ hoặc theo người) và ngày áp dụng, nên đổi qua lại được ở trang Dịch vụ, mục Nước; hóa đơn đã lập giữ nguyên. Khi nước tính theo người, trang Điện nước, trang sửa chỉ số và biên bản bàn giao không hỏi số nước; số nước của phòng giữ nguyên để sau này quay lại tính theo đồng hồ vẫn nối được |
| Mặc định tôi chọn | Dữ liệu đang có chuyển sang cách tính mới từ ngày 1 của tháng chạy bản cập nhật (01/12/2026 nếu cập nhật trong tháng 12/2026). Cơ sở dữ liệu tạo mới có sẵn nước 100.000đ mỗi người. Điện vẫn luôn tính theo đồng hồ. Đổi được ngày, giá, cách tính trên giao diện |
| Bám sát BFD, DFD | Không thêm chức năng: thay đổi nằm trong 5.1.2 Thiết lập đơn giá, 5.2.1 Ghi chỉ số định kỳ và 6.1.1 Lập hóa đơn định kỳ. Kho D6 không đổi; chỉ số nước chỉ được ghi và đưa vào 6.1 khi nước tính theo đồng hồ |
| Mã nguồn | Migration `WaterChargeByPerson`: thêm cột `ServicePrices.ChargeType` và chuyển dữ liệu. Sửa `ServiceType`, `DatabaseSeeder`, `ServiceTypeService`, `MeterReadingService`, `InvoiceService`, `HandoverService`, `RoomService`; các trang Dịch vụ, Điện nước, Hóa đơn, Biên bản, Phòng, Hợp đồng; PDF hóa đơn và biên bản |
| Kiểm thử | Chạy lại 172 mục cũ (mục giá khởi tạo đổi theo CR-09) và thêm 14 mục cho nước tính theo người: 186 mục đạt, ngày 22/12/2026 |
| Tài liệu bị ảnh hưởng | 06 (BR14, BR29, BR30, BR32), 08 (mục 7). Bộ tài liệu dự án: 03, 05, 07, 08, 09, 12, 15. Sơ đồ BFD và DFD không đổi |

### CR-10. Danh sách đồ hỏng và số người ở trên Tổng quan

Số này dành cho đề xuất ngày 22/12/2026 18:41 (danh sách gộp đồ đang hỏng hoặc mất, hiện số người ở trên Tổng quan và các danh sách). **Chưa duyệt**, chưa làm. Khi bạn trả lời sẽ ghi đủ ở đây.

### CR-11. Nâng cấp giao diện lần hai

| | |
|---|---|
| Thời điểm | 22/12/2026 20:40 đến 21:06 |
| Yêu cầu | Bản yêu cầu "Senior Product Designer, UI/UX Specialist & Frontend Engineer": nâng giao diện lên chất lượng sản phẩm thương mại, có logo, menu chia nhóm có biểu tượng, thanh trên, phông tiếng Việt, hệ thành phần; làm theo giai đoạn, dừng chờ duyệt sau phần đề xuất và sau Tổng quan mẫu |
| Quyết định của bạn | 20:49: giữ mã màu hiện có, không dùng các bảng màu gợi ý trong bản yêu cầu. 21:06: chọn Hướng 2 "Biển số phòng 2.0" |
| Đã làm | Đánh giá hiện trạng (`docs/design/UI_UX_AUDIT.md`), 3 hướng và đề xuất (`DESIGN_DIRECTION.md`). Sau khi chọn: hệ thiết kế bản 2 (phông Be Vietnam Pro, biểu tượng Lucide, logo, favicon), khung chung mới, Tổng quan dạng thẻ phòng |
| Khác với bản yêu cầu | Bản yêu cầu ghi SQL Server, nhiều nhóm người dùng có phân quyền, nhiều khu trọ, ảnh phòng, thu chi, biểu đồ doanh thu. Giữ theo CR-06 (PostgreSQL) và CR-02 (chỉ chủ nhà trọ); không vẽ chức năng chưa có; không làm biểu đồ vì chưa có dữ liệu theo tháng |
| Giới hạn | Chỉ sửa view, CSS, tài nguyên tĩnh. Không đổi nghiệp vụ, cơ sở dữ liệu, Controller, Service, Model. Không thêm gói thư viện |
| Kiểm thử | 186 mục đạt; đo tràn ngang 31 trang ở 4 bề rộng, không tệ hơn bản trước ở 1280 |
| Còn lại | Duyệt Tổng quan mẫu, sau đó làm lại từng nhóm trang (giai đoạn 6) |
| Tài liệu bị ảnh hưởng | `docs/design`: DESIGN_SYSTEM (bản 2), thêm UI_UX_AUDIT, DESIGN_DIRECTION, BRAND_GUIDELINES, COMPONENT_LIBRARY, ASSET_CREDITS, FRONTEND_ARCHITECTURE, FRONTEND_IMPLEMENTATION_PROGRESS. Tài liệu BA khác và sơ đồ BFD, DFD không đổi |

## 3. Mã chức năng thay đổi so với v1.0

Chỉ liệt kê mã có thay đổi. Mã không có trong bảng thì giữ nguyên cả mã và tên.

| Mã v1.0 | Tên v1.0 | Mã hiện tại | Tên hiện tại | Thay đổi | Theo |
|---|---|---|---|---|---|
| 1 | Quản lý tài khoản và phân quyền | 1 | Quản lý tài khoản | Đổi tên | CR-02 |
| 1.1 | Quản lý tài khoản |  |  | Bỏ | CR-02 |
| 1.1.1 | Đăng nhập, đăng xuất | 1.1 | Đăng nhập, đăng xuất | Đổi mã | CR-02 |
| 1.1.2 | Cấp tài khoản người dùng |  |  | Bỏ | CR-02 |
| 1.1.3 | Khóa, mở khóa tài khoản |  |  | Bỏ | CR-02 |
| 1.1.4 | Cập nhật hồ sơ và mật khẩu | 1.2 | Cập nhật hồ sơ và mật khẩu | Đổi mã | CR-02 |
| 1.2 | Quản lý phân quyền |  |  | Bỏ | CR-02 |
| 1.2.1 | Gán vai trò cho tài khoản |  |  | Bỏ | CR-02 |
| 1.2.2 | Thiết lập quyền theo vai trò |  |  | Bỏ | CR-02 |
| 1.2.3 | Phân công cơ sở cho nhân viên |  |  | Bỏ | CR-02 |
| 6.2.1 | Ghi nhận thanh toán | 6.2.1 | Ghi nhận thu tiền mặt | Đổi tên | CR-04 |
| 6.2.3 | Hủy khoản thu ghi nhầm | 6.2.4 | Hủy khoản thu ghi nhầm | Đổi mã | CR-04 |
|  |  | 6.2.3 | Xác nhận chuyển khoản | Thêm mới | CR-04 |
| 6.2.4 | Tra cứu lịch sử thanh toán | 6.2.5 | Tra cứu lịch sử thanh toán | Đổi mã | CR-04 |
| 6.2.5 | Đối soát thanh toán tự động |  |  | Bỏ | CR-04 |
| 8.1 | Xử lý yêu cầu sửa chữa | 8.1 | Quản lý sửa chữa | Đổi tên | CR-02 |
| 8.1.1 | Tiếp nhận yêu cầu sửa chữa | 8.1.1 | Ghi nhận yêu cầu sửa chữa | Đổi tên | CR-02 |
| 8.1.2 | Phân công xử lý | 8.1.2 | Giao việc cho thợ | Đổi tên | CR-02 |
| 8.3.1 | Gửi thông báo cho khách thuê | 8.3.1 | Soạn thông báo cho khách thuê | Đổi tên | CR-02 |
| 8.3.2 | Thiết lập nhắc tự động | 8.3.2 | Thiết lập nhắc việc | Đổi tên | CR-02 |
| 10 | Quản trị nền tảng SaaS |  |  | Bỏ | CR-03 |
| 10.1 | Quản lý đơn vị sử dụng |  |  | Bỏ | CR-03 |
| 10.1.1 | Duyệt đăng ký sử dụng |  |  | Bỏ | CR-03 |
| 10.1.2 | Tạm ngưng, khôi phục đơn vị |  |  | Bỏ | CR-03 |
| 10.2 | Quản lý gói và thuê bao |  |  | Bỏ | CR-03 |
| 10.2.1 | Quản lý gói dịch vụ |  |  | Bỏ | CR-03 |
| 10.2.2 | Quản lý thuê bao |  |  | Bỏ | CR-03 |
| 10.3 | Quản lý kết nối dịch vụ ngoài |  |  | Bỏ | CR-03 |
| 10.4 | Thống kê toàn nền tảng |  |  | Bỏ | CR-03 |

Lưu ý: các mã 1.1, 1.2, 6.2.3, 6.2.4 và 6.2.5 có nghĩa khác với v1.0. Nếu gặp các mã này trong ghi chú cũ, tra bảng trên trước khi dùng.

## 4. Cách ghi một thay đổi mới

1. Thêm một mục CR tiếp theo ở phần 2: thời điểm, yêu cầu, lý do, trước, sau, tài liệu bị ảnh hưởng.
2. Thêm một dòng phiên bản ở phần 1.
3. Nếu đổi mã hoặc tên chức năng, cập nhật bảng ở phần 3.
4. Sửa quyết định tương ứng ở tài liệu 09, quy tắc ở tài liệu 06, rồi tới các tài liệu và sơ đồ khác.
5. Không xóa mục cũ. Nếu đổi ý, ghi một mục CR mới và nói rõ nó thay cho mục nào.

Tệp sơ đồ không còn dùng được chuyển vào `_to_delete/`.
