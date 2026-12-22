# 08. Lộ trình phát triển

> Bản v1.5, ngày 22/12/2026 (CR-09: nước tính theo người). Lịch sử thay đổi xem tài liệu 00.

## 1. Hai giai đoạn

| Giai đoạn | Mục tiêu | Số chức năng | Các đợt |
|---|---|---|---|
| Chuẩn bị | Mã hiện có chạy đúng | | Đợt 0 |
| MVP | Chủ nhà trọ dùng thật cho một cơ sở, không phải ghi sổ bên ngoài | 39 | Đợt 1 đến 5 |
| GĐ2 – Vận hành nâng cao | Nhiều cơ sở, tài sản, sửa chữa, thu chi, báo cáo | 31 | Đợt 6 đến 10 |

Giai đoạn 3 (SaaS và tích hợp) đã bỏ theo CR-03 và CR-04 ở tài liệu 00.

## 2. Thứ tự và phụ thuộc

```mermaid
flowchart LR
  B0["Đợt 0<br>Sửa gấp trên mã hiện có (đã xong 22/12/2026)"]
  B1["Đợt 1<br>Nền dữ liệu, tài khoản, phòng (đã xong 22/12/2026)"]
  B2["Đợt 2<br>Khách thuê và hợp đồng (đã xong 22/12/2026)"]
  B2b["Đợt 2b<br>Tài sản, bàn giao, sửa chữa (làm sớm theo CR-08, đã xong 22/12/2026)"]
  B3["Đợt 3<br>Điện, nước, dịch vụ (đã xong 22/12/2026)"]
  B4["Đợt 4<br>Hóa đơn, thanh toán, công nợ (6.2.2 đến 6.2.5 đã làm sớm theo CR-08)"]
  B5["Đợt 5<br>Trả phòng và tổng quan"]
  B6["Đợt 6<br>Nhiều cơ sở, nhật ký"]
  B7["Đợt 7<br>Giấy tờ, giữ chỗ, chuyển phòng"]
  B8["Đợt 8<br>Chỉ số nâng cao"]
  B9["Đợt 9<br>Thu chi, điều chỉnh hóa đơn"]
  B10["Đợt 10<br>Báo cáo, nhắc việc"]
  B0 --> B1
  B1 --> B2
  B2 --> B2b
  B1 --> B3
  B2 --> B3
  B2 --> B4
  B3 --> B4
  B4 --> B5
  B5 --> B6
  B5 --> B7
  B3 --> B8
  B5 --> B9
  B2b --> B9
  B9 --> B10
```

Phòng có trước hợp đồng, hợp đồng và chỉ số có trước hóa đơn, hóa đơn có trước tất toán. Thu chi có trước báo cáo lợi nhuận. Đợt 6 và 7 không phụ thuộc nhau, làm đợt nào trước cũng được. Đợt 2b gồm các chức năng giai đoạn 2 được làm sớm theo CR-08; các chức năng vẫn giữ nhãn GĐ2 trong BFD.

## 3. Nội dung từng đợt

| Đợt | Tên | Giai đoạn | Chức năng | Lỗi được sửa | Cần xong trước | Xong khi |
|---|---|---|---|---|---|---|
| 0 | Sửa gấp trên mã hiện có (đã xong 22/12/2026) | Chuẩn bị | Không thêm chức năng | L1, L2, L4, L5, L6 | Không | Ứng dụng chạy được với PostgreSQL; tổng công nợ đúng khi khách nợ nhiều kỳ; không thu được tiền trên hóa đơn đã hủy; sửa được khách thuê; hợp đồng quá hạn hiện trong cảnh báo |
| 1 | Nền dữ liệu, tài khoản, phòng (đã xong 22/12/2026) | MVP | 1.1, 1.2, 2.1.1, 2.1.2, 2.2.2, 2.2.3 | L8, L13 | Đợt 0 | Có một cơ sở mặc định, mọi phòng và đơn giá thuộc cơ sở đó; đổi và lấy lại được mật khẩu; không đổi tay được trạng thái đang thuê |
| 2 | Khách thuê và hợp đồng (đã xong 22/12/2026) | MVP | 3.1.1, 3.2.1, 3.2.2, 4.1.2, 4.1.3, 4.2.1, 4.2.2, 4.3.1, 4.3.2, 4.3.3, 4.3.4, 4.5 | L7, L12 | Đợt 1 | Lập được hợp đồng có người ở cùng, in PDF; khoản thu khi ký được lưu; xem được lịch sử gia hạn và lịch sử thuê |
| 2b | Tài sản, bàn giao, sửa chữa (làm sớm theo CR-08, đã xong 22/12/2026) | GĐ2 | 2.3.1, 2.3.2, 4.4.1, 8.1.1, 8.1.2, 8.1.3, 8.2 |  | Đợt 2 | Mỗi phòng có danh sách đồ đạc; biên bản nhận và trả phòng so được từng món, tiền đền trừ vào cọc; sổ sửa chữa theo phòng và theo món đồ, chi phí khách chịu tự vào hóa đơn kế tiếp |
| 3 | Điện, nước, dịch vụ (đã xong 22/12/2026) | MVP | 5.1.1, 5.1.2, 5.1.3, 5.2.1, 5.2.2, 5.2.5 | L9, L10 | Đợt 1, 2 | Khách mới nối tiếp chỉ số của khách cũ; đổi giá không làm đổi hóa đơn cũ; sửa được chỉ số ghi sai |
| 4 | Hóa đơn, thanh toán, công nợ (6.2.2 đến 6.2.5 đã làm sớm theo CR-08) | MVP | 6.1.1, 6.1.3, 6.1.5, 6.1.6, 6.2.1, 6.2.2, 6.2.3, 6.2.4, 6.2.5, 6.3.1, 6.3.2 | L14 | Đợt 2, 3 | Tháng đầu tính theo ngày ở; xác nhận chuyển khoản có mã giao dịch; một lần trả nhiều kỳ trừ đúng hóa đơn cũ nhất; hủy được khoản thu ghi nhầm |
| 5 | Trả phòng và tổng quan | MVP | 4.2.3, 4.4.2, 6.1.2, 9.1 | L3, L11 | Đợt 4 | Thanh lý xong thì công nợ, cọc, trạng thái phòng khớp nhau; tổng quan tách doanh thu phát sinh và thực thu |
| 6 | Nhiều cơ sở, nhật ký | GĐ2 | 1.3, 2.1.3, 2.1.4, 2.2.1 |  | Đợt 5 | Thêm được cơ sở thứ hai có đơn giá và tài khoản riêng; tra được ai đổi gì, lúc nào |
| 7 | Giấy tờ, giữ chỗ, chuyển phòng | GĐ2 | 3.1.2, 3.3, 4.1.1, 4.3.5 |  | Đợt 5 | Lưu được ảnh giấy tờ; giữ chỗ trước khi ký; chuyển phòng không phải lập lại hợp đồng bằng tay |
| 8 | Chỉ số nâng cao | GĐ2 | 5.2.3, 5.2.4 |  | Đợt 3 | Cảnh báo chỉ số bất thường; ghi được thay đồng hồ |
| 9 | Thu chi, điều chỉnh hóa đơn | GĐ2 | 6.1.4, 7.1, 7.2, 7.3, 7.4 |  | Đợt 5, 2b (chi phí sửa chữa) | Sổ quỹ khớp với tổng khoản thu, phiếu thu, phiếu chi |
| 10 | Báo cáo, nhắc việc | GĐ2 | 8.3.1, 8.3.2, 9.2.1, 9.2.2, 9.2.3, 9.3.1, 9.3.2, 9.3.3, 9.3.4 |  | Đợt 9 (chi phí) | Báo cáo theo tháng, quý, năm, cơ sở; lợi nhuận khớp sổ quỹ và hóa đơn |

### Tên chức năng theo đợt

- **Đợt 1:** 1.1 Đăng nhập, đăng xuất; 1.2 Cập nhật hồ sơ và mật khẩu; 2.1.1 Cập nhật thông tin cơ sở; 2.1.2 Thiết lập tài khoản nhận tiền; 2.2.2 Quản lý hồ sơ phòng; 2.2.3 Theo dõi trạng thái phòng.
- **Đợt 2:** 3.1.1 Quản lý thông tin khách thuê; 3.2.1 Đăng ký người ở cùng; 3.2.2 Kết thúc ở cùng; 4.1.2 Lập hợp đồng thuê; 4.1.3 Xuất hợp đồng PDF; 4.2.1 Ghi nhận thu cọc và tạm ứng; 4.2.2 Theo dõi số dư cọc và tạm ứng; 4.3.1 Theo dõi hợp đồng sắp hết hạn; 4.3.2 Gia hạn hợp đồng; 4.3.3 Xác nhận không gia hạn; 4.3.4 Cập nhật điều khoản hợp đồng; 4.5 Tra cứu lịch sử thuê.
- **Đợt 2b:** 2.3.1 Khai báo tài sản, thiết bị; 2.3.2 Kiểm kê tình trạng tài sản; 4.4.1 Lập biên bản bàn giao phòng; 8.1.1 Ghi nhận yêu cầu sửa chữa; 8.1.2 Giao việc cho thợ; 8.1.3 Cập nhật tiến độ và kết quả; 8.2 Tra cứu lịch sử bảo trì.
- **Đợt 3:** 5.1.1 Quản lý danh mục dịch vụ; 5.1.2 Thiết lập đơn giá; 5.1.3 Đăng ký dịch vụ cho phòng; 5.2.1 Ghi chỉ số định kỳ; 5.2.2 Điều chỉnh chỉ số ghi sai; 5.2.5 Tra cứu lịch sử chỉ số.
- **Đợt 4:** 6.1.1 Lập hóa đơn định kỳ; 6.1.3 Hủy hóa đơn; 6.1.5 Tra cứu hóa đơn; 6.1.6 Xuất hóa đơn PDF; 6.2.1 Ghi nhận thu tiền mặt; 6.2.2 Tạo mã QR thanh toán; 6.2.3 Xác nhận chuyển khoản; 6.2.4 Hủy khoản thu ghi nhầm; 6.2.5 Tra cứu lịch sử thanh toán; 6.3.1 Theo dõi công nợ; 6.3.2 Theo dõi hóa đơn quá hạn.
- **Đợt 5:** 4.2.3 Hoàn trả, khấu trừ tiền cọc; 4.4.2 Thanh lý hợp đồng; 6.1.2 Lập hóa đơn tất toán; 9.1 Theo dõi tổng quan.
- **Đợt 6:** 1.3 Theo dõi nhật ký thao tác; 2.1.3 Mở, ngừng hoạt động cơ sở; 2.1.4 Quản lý tòa nhà, tầng; 2.2.1 Quản lý loại phòng.
- **Đợt 7:** 3.1.2 Lưu trữ giấy tờ tùy thân; 3.3 Theo dõi khai báo tạm trú; 4.1.1 Ghi nhận giữ chỗ phòng; 4.3.5 Chuyển phòng.
- **Đợt 8:** 5.2.3 Cảnh báo chỉ số bất thường; 5.2.4 Ghi nhận thay đồng hồ.
- **Đợt 9:** 6.1.4 Điều chỉnh hóa đơn đã thu; 7.1 Quản lý danh mục thu chi; 7.2 Lập phiếu thu; 7.3 Lập phiếu chi; 7.4 Theo dõi sổ quỹ.
- **Đợt 10:** 8.3.1 Soạn thông báo cho khách thuê; 8.3.2 Thiết lập nhắc việc; 9.2.1 Thống kê tỷ lệ lấp đầy; 9.2.2 Thống kê khách thuê và hợp đồng; 9.2.3 Thống kê tiêu thụ điện, nước; 9.3.1 Thống kê doanh thu; 9.3.2 Thống kê chi phí; 9.3.3 Thống kê lợi nhuận; 9.3.4 Thống kê công nợ.

## 4. Chuyển đổi dữ liệu

Các bước này đụng tới dữ liệu đã có. Trước mỗi bước phải sao lưu cơ sở dữ liệu và chạy thử trên bản sao.

| Đợt | Thay đổi | Dữ liệu cũ xử lý thế nào | Quy tắc |
|---|---|---|---|
| 0 | Tổng hóa đơn không còn gồm nợ kỳ trước; chuyển sang PostgreSQL | Cơ sở dữ liệu PostgreSQL bắt đầu trống nên không phải chuyển. Nếu cần mang dữ liệu từ SQL Server sang: trừ phần nợ kỳ trước khỏi tổng của hóa đơn cũ; khoản đã thu vượt phần phát sinh được phân bổ lại cho hóa đơn cũ hơn | BR40, BR48, BR53 |
| 1 | Thêm cơ sở (đã làm) | Bảng cấu hình chung đổi thành bảng cơ sở, giữ nguyên đơn giá, thông tin chủ trọ và tài khoản nhận tiền; mọi phòng gán vào cơ sở đó. Trạng thái phòng tính lại theo hợp đồng đang hiệu lực. Tài khoản đang có phải đổi mật khẩu một lần để nhận mã khôi phục | BR03, BR04 |
| 2 | Khoản thu khi ký, lịch sử gia hạn (đã làm) | Cọc và tạm ứng của mọi hợp đồng thành dòng "số dư chuyển từ dữ liệu cũ", coi như khách đã nộp đủ, hình thức chưa rõ. Phần tạm ứng đã trừ vào hóa đơn thành dòng trừ riêng; hợp đồng đã kết thúc có thêm dòng tất toán. Mức tạm ứng thỏa thuận lấy bằng 2 tháng tiền phòng, đúng cách phần mềm cũ đã thu. Hợp đồng cũ chưa có lịch sử gia hạn | BR18, BR22 |
| 3 | Chỉ số gắn với phòng, đơn giá theo ngày (đã làm) | Chỉ số giữ nguyên: số cũ tự nối theo phòng của hợp đồng nên không phải chuyển. Đơn giá điện, nước, phí dịch vụ trong bảng cơ sở thành mức giá đầu tiên của ba dịch vụ Điện, Nước, Dịch vụ chung, rồi bỏ ba cột đó. Mọi hợp đồng cũ được đăng ký Dịch vụ chung từ ngày bắt đầu; hợp đồng đã kết thúc dừng ở ngày trả phòng. Hóa đơn cũ giữ nguyên | BR31, BR32 |
| 2b | Đồ đạc, biên bản, sửa chữa, hình thức thu (đã làm) | Bảng đồ đạc, biên bản, sửa chữa bắt đầu trống. Khoản thu cũ ghi hình thức chưa rõ, mã giao dịch để trống | BR26, BR49, BR50, BR58 |
| 4 | Phân bổ một lần trả cho nhiều hóa đơn | Không phải chuyển dữ liệu | BR48 |

## 5. Cách làm tạm trong MVP

| Chưa có đến GĐ2 | Trong MVP làm thế nào |
|---|---|
| Chuyển phòng (4.3.5) | Thanh lý rồi lập hợp đồng mới, ghi chú là chuyển phòng |
| Điều chỉnh hóa đơn đã thu (6.1.4) | Hủy khoản thu, hủy hóa đơn, lập lại |
| Thay đồng hồ (5.2.4) | Từ Đợt 3 số cũ luôn nối theo phòng nên không nhập lại được số đầu của đồng hồ mới. Cách tạm: mỗi kỳ ghi số bằng số cuối của đồng hồ cũ cộng số đang chỉ trên đồng hồ mới. Nếu phải thay đồng hồ sớm, nên làm 5.2.4 trước Đợt 8 |
| Nhiều cơ sở (2.1.3) | Dùng một cơ sở mặc định |

## 6. Rủi ro

| Rủi ro | Cách giảm |
|---|---|
| Gói miễn phí có giới hạn và có thể đổi điều khoản | Sao lưu ra máy mỗi tháng sau khi thu tiền; chuyển nơi khác chỉ cần đổi chuỗi kết nối |
| Trang đăng nhập mở trên mạng | Đã làm ở Đợt 1: nhập sai 5 lần thì khóa đăng nhập 15 phút. Vẫn nên đặt mật khẩu dài và đổi tên đăng nhập `admin` |
| Chỉ có một người dùng, quên mật khẩu là mất quyền vào | Đã làm ở Đợt 1: mã khôi phục 16 ký tự. Mất cả mã thì đặt lại bằng biến môi trường, xem `docs/HUONG_DAN_DEPLOY.md` |
| Ghi nhiều bước tiền không cùng một giao dịch (L14) | Gộp giao dịch ở Đợt 4; Đợt 2 và 5 áp dụng luôn cho phần mới. Đợt 2 đã gộp: lập hợp đồng, trả phòng, lập hóa đơn có trừ tạm ứng, hủy hóa đơn |

## 7. Quyết định khi làm Đợt 1, 2, 2b, 3 và CR-09

Các điểm dưới đây chưa có trong quy tắc đã chốt, hoặc làm khác một chút so với quy tắc. Tất cả là **đề xuất**, sửa được nếu bạn muốn khác.

| Chỗ | Đã làm | Lý do |
|---|---|---|
| Đăng nhập sai | Sai 5 lần liền thì khóa 15 phút. Máy đang đăng nhập không bị ảnh hưởng. Mã khôi phục vẫn dùng được khi đang khóa | Trang đăng nhập nằm trên mạng; khóa ngắn đủ làm chậm người dò mật khẩu mà chủ nhà trọ không bị kẹt lâu |
| Mật khẩu | Ít nhất 8 ký tự, không dùng lại mật khẩu có sẵn trong mã nguồn. Lần đầu đăng nhập phải đổi. Đổi xong thì máy khác đang đăng nhập phải đăng nhập lại | Mật khẩu ban đầu có thể đã bị người khác biết |
| Quên mật khẩu | Mã khôi phục 16 ký tự, chỉ hiện một lần, chỉ lưu bản băm. Dùng xong thì cấp mã mới | Chỉ có một người dùng, không có email hay tin nhắn để gửi mã |
| Phòng | Phòng chưa từng có hợp đồng thì xóa được; đã từng có thì chỉ ngừng sử dụng, dùng lại được | Theo BR09; thêm phần dùng lại cho trường hợp ngừng nhầm |
| Số điện thoại (BR15) | Người đứng tên hợp đồng và khách thêm ở trang Khách thuê phải có. Người ở cùng thêm từ trang hợp đồng được để trống | Trẻ nhỏ ở cùng chưa có điện thoại |
| Số CCCD (BR16) | 12 chữ số, hoặc 9 chữ số cho CMND cũ. Trùng số thì cảnh báo, vẫn cho lưu nếu chủ nhà trọ xác nhận | Gõ sai số là lỗi thường gặp |
| Tiền cọc và tạm ứng | Sổ riêng cho từng hợp đồng: khách nộp, trừ vào hóa đơn, tất toán. Không ghi vượt mức thỏa thuận. Chuyển khoản phải có mã giao dịch, mỗi mã một lần. Ghi nhầm thì hủy kèm lý do | BR18, BR49, BR50, BR54, BR60 |
| Tạm ứng khi không gia hạn | Không thu thêm tạm ứng sau khi khách báo không gia hạn. Khách đổi ý gia hạn thì được ghi nộp bù phần đã trừ | Theo quy trình 5: số dư giữ ở mức hiện tại, muốn thu bù thì ghi thêm |
| Ngày giá mới có hiệu lực | Bỏ trống khi gia hạn thì lấy ngày liền sau hạn cũ | BR23; sửa L12 |
| Đổi mức cọc giữa chừng | Chỉ đổi mức thỏa thuận; tiền nộp bù ghi như một khoản nộp mới | Không tự sinh khoản tiền khách chưa đưa |
| Đồ đạc trong phòng (2.3.1) | Mỗi món có số lượng, tình trạng tốt, hỏng hoặc mất, và tiền đền mỗi cái. Đồ đã có trong biên bản hoặc lần sửa thì chỉ bỏ khỏi phòng, không xóa | BR60 |
| Biên bản bàn giao (4.4.1, 2.3.2) | Mỗi hợp đồng một biên bản nhận phòng và một biên bản trả phòng, sửa được tới khi trả phòng. Chỉ số điện nước lấy từ lần ghi gần nhất, sửa tay được. Lưu biên bản thì cập nhật tình trạng hiện tại của từng món | DFD 4.4 đọc "chỉ số chốt" từ D6 |
| Tiền đền bù | Chỉ tính ở biên bản trả phòng, với món hỏng hoặc mất mà chủ trọ đánh dấu do khách; hao mòn thì không. Số gợi ý bằng tiền đền mỗi cái nhân số cái, sửa được. Khi trả phòng, tiền đền trừ vào số hoàn; số tiền đền và số hoàn được lưu vào hợp đồng | BR26 |
| Trả phòng khi chưa có biên bản | Vẫn cho trả phòng, nhưng màn hình báo chưa trừ tiền đền | BR25 chưa áp dụng, chờ Đợt 5 |
| Sửa chữa (8.1) | Bốn tình trạng: chưa làm, đang làm (đã hẹn thợ), đã xong, đã hủy. Ghi được việc đã làm xong trong một lần. Sửa xong thì món đồ về tình trạng tốt; lắp thêm thì món mới tự vào danh sách đồ. Không làm danh sách thợ riêng | |
| Ai chịu tiền sửa | Khách chịu: cộng vào hóa đơn đầu tiên của kỳ có ngày làm xong trở về trước, thành dòng "Sửa chữa". Phòng trống thì không chọn khách chịu. Đã vào hóa đơn thì không sửa kết quả, phải hủy hóa đơn trước. Chủ trọ chịu: chỉ ghi chi phí, sẽ nối sang phiếu chi ở Đợt 9 | BR58 |
| Thu tiền hóa đơn (6.2.1 đến 6.2.5) | Chọn tiền mặt hoặc chuyển khoản. Chuyển khoản bắt buộc mã giao dịch; mã được viết hoa, bỏ khoảng trắng, không được trùng với khoản thu nào khác kể cả tiền cọc. Hủy khoản thu kèm lý do. Trang các lần thu tính theo ngày nhận tiền. Có nút tải ảnh QR để gửi khách | BR49, BR50, BR52 |
| Ảnh chụp hiện trạng | Chưa làm: máy chủ miễn phí không giữ tệp tải lên | |
| Chỉ số theo phòng (5.2.1) | Số cũ lấy từ lần ghi gần nhất của **phòng** trước kỳ đang ghi, kể cả lần ghi của khách trước. Mỗi lần ghi vẫn gắn với hợp đồng để biết của khách nào; trong cùng một kỳ, khách cũ và khách mới mỗi người ghi một lần | BR32, BR33; sửa L9 |
| Ngày chốt chỉ số | Là ngày ghi chỉ số trên phần mềm. Đơn giá (BR31), dịch vụ đang dùng và số người ở (BR14) đều lấy theo ngày này | Chưa có ô ngày chốt riêng; ghi bù kỳ cũ thì ngày chốt là ngày ghi |
| Danh mục dịch vụ (5.1.1) | Điện, nước luôn có, không ngừng được. Điện tính theo đồng hồ; nước tính theo đồng hồ hoặc theo người (CR-09). Dịch vụ khác tính theo phòng, theo số người ở hoặc theo số lượng. Dịch vụ đã có hợp đồng dùng thì không xóa, không đổi cách tính, chỉ ngừng; ngừng thì các hợp đồng thôi dùng từ hôm đó. "Phí dịch vụ cố định" cũ thành dịch vụ "Dịch vụ chung" tính theo phòng | BR30 |
| Đơn giá (5.1.2) | Mỗi dịch vụ có lịch sử giá theo ngày áp dụng; mỗi ngày một mức. Chỉ xóa được mức giá chưa tới ngày áp dụng | BR29, BR31 |
| Dịch vụ của hợp đồng (5.1.3) | Đăng ký theo từng hợp đồng, có ngày bắt đầu và ngày thôi dùng; dịch vụ đánh dấu "tự thêm" thì hợp đồng mới tự có. Hóa đơn tính dịch vụ đang dùng vào ngày chốt, đủ tháng; tính theo ngày ở chờ Đợt 4 (BR39). Muốn đổi số lượng thì thôi dùng rồi đăng ký lại | DFD 5.1.3 đọc hợp đồng hiệu lực ở D5, ghi "Dịch vụ đã đăng ký" vào D6 |
| Tính theo người (BR14) | Đếm người đứng tên và người ở cùng có mặt vào ngày chốt | |
| Nước tính theo người (CR-09) | 100.000đ mỗi người mỗi tháng, đếm như BR14. Mỗi mức giá của nước ghi cách tính và ngày áp dụng, đổi ở trang Dịch vụ, mục Nước. Khi tính theo người: không hỏi số nước ở trang Điện nước, trang sửa chỉ số và biên bản; số nước của phòng giữ nguyên. Dữ liệu đang có chuyển sang từ ngày 1 của tháng chạy bản cập nhật; hóa đơn đã lập không đổi | BR14, BR29, BR30, BR32 |
| Sửa chỉ số ghi sai (5.2.2) | Chỉ sửa lần ghi gần nhất của phòng, vì số cũ của kỳ sau nối từ kỳ này. Kỳ đó đã có hóa đơn chưa hủy thì phải hủy hóa đơn trước. Số cũ chỉ sửa được ở lần ghi đầu tiên của phòng. Bắt buộc ghi lý do; số trước khi sửa được lưu lại và hiện ở trang phòng | BR35; DFD 5.2.2 đọc tình trạng lập hóa đơn từ D7 |
| Tra cứu chỉ số (5.2.5) | Trang phòng hiện 12 lần ghi gần nhất của phòng qua các khách; trang Điện nước hiện 6 tháng của mọi phòng | |
| Bản in hợp đồng | Mẫu có thông tin hai bên, người ở cùng, thời hạn, giá, đơn giá điện nước và dịch vụ hợp đồng đang dùng theo giá hôm in, cọc, tạm ứng. Điều khoản lấy từ BR19, BR24, BR26, BR41, chừa một dòng để hai bên ghi thêm; có phụ lục gia hạn | Phần mềm không có mẫu hợp đồng sẵn; điều khoản pháp lý khác do hai bên tự bổ sung |
