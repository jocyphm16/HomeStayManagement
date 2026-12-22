# 04. Quy trình nghiệp vụ

> Bản v1.4, ngày 22/12/2026. Lịch sử thay đổi xem tài liệu 00.

Người thực hiện mọi quy trình là **chủ nhà trọ**. Khách thuê tham gia ngoài hệ thống: cung cấp thông tin, ký hợp đồng, trả tiền, báo hỏng. Số trong ngoặc là mã chức năng ở tài liệu 05; mã BR ở tài liệu 06.

## Quy trình 1. Tiếp nhận khách thuê mới

| | |
|---|---|
| Bắt đầu khi | Khách đồng ý thuê; có ít nhất một phòng trống |
| Dữ liệu vào | Phòng muốn thuê; họ tên, điện thoại, CCCD của khách; người ở cùng; ngày bắt đầu, thời hạn; giá thuê; tiền cọc, tạm ứng; dịch vụ sử dụng |
| Kết quả | Hợp đồng hiệu lực; phòng sang đang thuê; khoản thu cọc và tạm ứng; bản hợp đồng PDF |
| Quy tắc | BR05, BR08, BR10, BR11, BR16, BR17, BR18 |
| Chức năng | 2.2.3, 3.1.1, 3.2.1, 4.1.1, 4.1.2, 4.1.3, 4.2.1, 4.2.2, 4.4.1, 5.1.3 |

**Các bước**

1. Xem phòng trống và giá niêm yết (2.2.3)
2. Tìm hồ sơ khách đã có hoặc thêm hồ sơ mới (3.1.1)
3. Lập hợp đồng: chọn phòng, khách, thời hạn, giá thuê, mức cọc và tạm ứng (4.1.2)
4. Ghi người ở cùng nếu có (3.2.1)
5. Đăng ký dịch vụ cho phòng (5.1.3)
6. Thu cọc và tạm ứng, ghi hình thức thu (4.2.1)
7. In hợp đồng để hai bên ký (4.1.3)
8. GĐ2: lập biên bản bàn giao kèm tài sản và chỉ số đầu (4.4.1)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Phòng vừa được người khác thuê hoặc đang sửa chữa | Không lập được, chọn phòng khác |
| Trùng số CCCD | Cảnh báo, mở hồ sơ cũ để dùng lại |
| Khách chưa nộp đủ cọc | Vẫn lập hợp đồng; phần thiếu hiện ở số dư cọc (4.2.2) |
| Khách vào ở giữa tháng | Tháng đầu tính theo ngày ở |
| Khách đổi ý sau khi giữ chỗ (GĐ2) | Hủy phiếu giữ chỗ, chủ nhà trọ quyết định trả lại tiền hay không |

## Quy trình 2. Quản lý khách ở cùng

| | |
|---|---|
| Bắt đầu khi | Hợp đồng đang hiệu lực; có người vào ở thêm hoặc rời đi |
| Dữ liệu vào | Họ tên, điện thoại, CCCD; ngày đến hoặc ngày đi |
| Kết quả | Danh sách người ở đúng thực tế; phí theo đầu người tính đúng từ kỳ tới |
| Quy tắc | BR10, BR13, BR14 |
| Chức năng | 3.2.1, 3.2.2, 3.3, 4.5, 5.1.3 |

**Các bước**

1. Mở hợp đồng của phòng (4.5)
2. Thêm người ở kèm ngày đến (3.2.1), hoặc ghi ngày đi (3.2.2)
3. Kiểm tra lại số lượng dịch vụ tính theo người (5.1.3)
4. GĐ2: cập nhật tình trạng khai báo tạm trú (3.3)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Người đại diện rời đi, người ở cùng ở lại | Thanh lý hợp đồng cũ rồi lập hợp đồng mới cho người ở lại |
| Ghi nhầm ngày đến hoặc ngày đi | Sửa được khi kỳ đó chưa lập hóa đơn |
| Hóa đơn của kỳ đã lập | Thay đổi có hiệu lực từ kỳ sau |

## Quy trình 3. Lập hóa đơn định kỳ

| | |
|---|---|
| Bắt đầu khi | Đến ngày chốt chỉ số của kỳ |
| Dữ liệu vào | Chỉ số điện, nước mới của từng phòng; phí khác, giảm trừ nếu có |
| Kết quả | Mỗi hợp đồng hiệu lực có một hóa đơn trong kỳ; tạm ứng được trừ nếu khách sắp rời đi |
| Quy tắc | BR19, BR30, BR31, BR32, BR33, BR36, BR37, BR38, BR39, BR40, BR41, BR42 |
| Chức năng | 5.1.2, 5.1.3, 5.2.1, 5.2.2, 5.2.4, 6.1.1, 6.1.3, 6.1.6, 6.2.2, 6.3.1, 6.3.2 |

**Các bước**

1. Nhập chỉ số cho các phòng đang thuê (5.2.1)
2. Xem trước số tiền từng phòng: tiền phòng, điện, nước, dịch vụ (6.1.1)
3. Nhập phí khác hoặc giảm trừ kèm ghi chú (6.1.1)
4. Xác nhận lập hóa đơn cho cả kỳ (6.1.1)
5. In phiếu và mã QR để gửi khách (6.1.6, 6.2.2)
6. Theo dõi khoản chưa thu đến hạn thanh toán (6.3.1, 6.3.2)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Phòng chưa có chỉ số | Bỏ qua phòng đó, báo rõ; lập bổ sung sau |
| Chỉ số nhỏ hơn kỳ trước | Không cho lưu; kiểm tra lại hoặc ghi nhận thay đồng hồ (5.2.4) |
| Đã lập rồi mới phát hiện sai chỉ số | Hủy hóa đơn (6.1.3), sửa chỉ số (5.2.2), lập lại |
| Hợp đồng đã quá hạn | Vẫn lập theo giá cũ và nhắc xử lý |
| Đổi đơn giá giữa kỳ | Dùng đơn giá có hiệu lực vào ngày chốt chỉ số |

## Quy trình 4. Thanh toán hóa đơn

| | |
|---|---|
| Bắt đầu khi | Có hóa đơn chưa thu đủ; khách trả tiền |
| Dữ liệu vào | Hóa đơn; số tiền; hình thức; ngày nộp; mã giao dịch nếu chuyển khoản |
| Kết quả | Khoản thu được ghi; hóa đơn ở trạng thái thu một phần hoặc đã thu đủ; công nợ giảm |
| Quy tắc | BR47, BR48, BR49, BR50, BR51, BR52, BR53 |
| Chức năng | 6.1.3, 6.1.6, 6.2.1, 6.2.2, 6.2.3, 6.2.4, 6.2.5, 6.3.1 |

**Các bước**

1. Gửi phiếu hoặc mã QR cho khách (6.1.6, 6.2.2)
2. Nếu trả tiền mặt: nhập số tiền đã nhận (6.2.1)
3. Nếu chuyển khoản: tự kiểm tra tiền về trên ứng dụng ngân hàng, nhập số tiền và mã giao dịch, rồi xác nhận (6.2.3)
4. Hệ thống cập nhật số đã thu, số còn thiếu và công nợ (6.3.1)
5. Xem lại các lần thu khi cần (6.2.5)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Khách trả một phần | Ghi số đã trả; phần còn lại vẫn là công nợ |
| Khách trả một lần cho nhiều kỳ | Trừ vào hóa đơn cũ nhất trước |
| Khách nói đã chuyển nhưng tài khoản chưa có tiền | Không xác nhận; chờ tiền về |
| Trả nhiều hơn số còn thiếu | Không cho ghi vượt; phần dư trả lại hoặc để khách trả kỳ sau |
| Ghi nhầm số tiền hoặc nhầm phòng | Hủy khoản thu kèm lý do (6.2.4) rồi ghi lại |
| Hóa đơn sai sau khi đã thu | Hủy khoản thu, hủy hóa đơn, lập lại |

## Quy trình 5. Gia hạn hợp đồng

| | |
|---|---|
| Bắt đầu khi | Hợp đồng còn từ 30 ngày trở xuống hoặc đã quá hạn |
| Dữ liệu vào | Quyết định của khách; ngày kết thúc mới; giá thuê mới nếu đổi |
| Kết quả | Hợp đồng có thời hạn mới và lưu lịch sử gia hạn, hoặc được đánh dấu không gia hạn |
| Quy tắc | BR19, BR20, BR21, BR22, BR23 |
| Chức năng | 4.1.3, 4.2.1, 4.3.1, 4.3.2, 4.3.3, 4.3.4 |

**Các bước**

1. Xem danh sách hợp đồng đến hạn (4.3.1)
2. Hỏi khách có ở tiếp không
3. Nếu ở tiếp: nhập ngày kết thúc và giá thuê mới (4.3.2)
4. Nếu không: xác nhận không gia hạn, hệ thống bắt đầu trừ tạm ứng từ hóa đơn kế tiếp (4.3.3)
5. In lại hợp đồng hoặc phụ lục khi cần (4.1.3)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Khách đổi ý ở tiếp sau khi đã trừ tạm ứng | Vẫn gia hạn được; số dư tạm ứng giữ ở mức hiện tại, muốn thu bù thì ghi ở 4.2.1 |
| Không liên lạc được với khách | Hợp đồng giữ hiệu lực theo giá cũ, tiếp tục nhắc |
| Hợp đồng không thời hạn | Không có nhắc hạn; đổi giá bằng 4.3.4 |

## Quy trình 6. Chuyển phòng (GĐ2)

| | |
|---|---|
| Bắt đầu khi | Hợp đồng đang hiệu lực; phòng mới đang trống |
| Dữ liệu vào | Phòng mới; ngày chuyển; giá thuê mới; chỉ số chốt phòng cũ; chỉ số đầu phòng mới |
| Kết quả | Phòng cũ trống, phòng mới đang thuê; hai hợp đồng liên kết với nhau trong lịch sử thuê |
| Quy tắc | BR11, BR28, BR32, BR38 |
| Chức năng | 4.2.1, 4.2.3, 4.3.5, 4.4.1, 5.2.1, 6.1.2 |

**Các bước**

1. Chọn hợp đồng và phòng mới (4.3.5)
2. Bàn giao phòng cũ, chốt chỉ số (4.4.1, 5.2.1)
3. Lập hóa đơn tất toán cho phòng cũ theo số ngày ở (6.1.2)
4. Chuyển cọc, tạm ứng, công nợ sang hợp đồng phòng mới; thu thêm hoặc hoàn phần cọc chênh lệch (4.2.1, 4.2.3)
5. Bàn giao phòng mới (4.4.1)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Phòng mới giá cao hơn | Thu thêm phần cọc chênh lệch |
| Khách còn nợ | Nợ chuyển theo khách, không chặn chuyển phòng |
| Đang ở MVP, chưa có 4.3.5 | Thanh lý rồi lập hợp đồng mới, ghi chú là chuyển phòng để không tính là trả trước hạn |

## Quy trình 7. Trả phòng và thanh lý hợp đồng

| | |
|---|---|
| Bắt đầu khi | Khách báo trả phòng, hoặc đã xác nhận không gia hạn và đến ngày đi |
| Dữ liệu vào | Ngày trả phòng; ngày khách báo trước; chỉ số chốt; tình trạng phòng; tiền đền bù nếu có |
| Kết quả | Hợp đồng kết thúc; hóa đơn nợ đã cấn trừ được đóng; khoản hoàn cọc được lưu; phòng trống |
| Quy tắc | BR06, BR24, BR25, BR26, BR27, BR38, BR60 |
| Chức năng | 2.2.3, 2.3.2, 4.2.3, 4.4.1, 4.4.2, 5.2.1, 6.1.2, 6.3.1 |

**Các bước**

1. Kiểm tra phòng và tài sản (GĐ2: biên bản 4.4.1, 2.3.2)
2. Chốt chỉ số điện, nước (5.2.1)
3. Lập hóa đơn tất toán theo số ngày ở (6.1.2)
4. Xem tổng công nợ (6.3.1)
5. Quyết toán cọc và tạm ứng: trừ nợ, trừ đền bù, ra số tiền hoàn hoặc khách trả thêm (4.2.3)
6. Thanh lý hợp đồng, phòng về trống (4.4.2)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Trả trước hạn, không báo trước 30 ngày | Mất cọc, vẫn hoàn tạm ứng còn dư |
| Công nợ lớn hơn cọc và tạm ứng | Phần thiếu giữ lại thành công nợ, theo dõi ở 6.3.1 |
| Hợp đồng không thời hạn | Đề xuất: áp dụng cùng quy định báo trước 30 ngày |
| Khách bỏ đi không báo | Chốt theo ngày phát hiện; cọc xử lý như trả trước hạn không báo |
| Phòng cần sửa trước khi cho thuê lại | Sau khi thanh lý, đổi trạng thái sang đang sửa chữa |

## Quy trình 8. Xử lý yêu cầu sửa chữa (GĐ2)

| | |
|---|---|
| Bắt đầu khi | Khách báo hỏng qua điện thoại hoặc tin nhắn, hoặc chủ nhà trọ tự phát hiện |
| Dữ liệu vào | Phòng; thiết bị; mô tả sự cố; ngày báo |
| Kết quả | Yêu cầu hoàn thành, có chi phí và bên chịu phí; lịch sử sửa chữa theo phòng, thiết bị |
| Quy tắc | BR07, BR58 |
| Chức năng | 6.1.1, 7.3, 8.1.1, 8.1.2, 8.1.3, 8.2 |

**Các bước**

1. Ghi yêu cầu (8.1.1)
2. Chọn thợ, hẹn ngày, ghi chi phí dự kiến (8.1.2)
3. Cập nhật tiến độ và kết quả, chi phí thật, bên chịu phí (8.1.3)
4. Chủ nhà trọ chịu: lập phiếu chi (7.3). Khách chịu: đưa vào hóa đơn kỳ sau (6.1.1)
5. Tra cứu lịch sử khi cần (8.2)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Sửa lại nhiều lần cùng một lỗi | Ghi thành yêu cầu mới, xem lại lịch sử thiết bị |
| Phòng đang có khách nhưng không ở được | Giữ trạng thái đang thuê; giảm trừ tiền phòng ở hóa đơn |
| Trong MVP chưa có phân hệ 8 | Ghi chi phí khách chịu ở mục phí khác của hóa đơn |

## Quy trình 9. Quản lý nhiều cơ sở (GĐ2)

| | |
|---|---|
| Bắt đầu khi | Chủ nhà trọ có thêm địa điểm cho thuê |
| Dữ liệu vào | Tên, địa chỉ, điện thoại; tài khoản nhận tiền; đơn giá; danh sách phòng |
| Kết quả | Cơ sở mới hoạt động; hóa đơn, mã QR, báo cáo đúng theo cơ sở |
| Quy tắc | BR03, BR04, BR31 |
| Chức năng | 2.1.1, 2.1.2, 2.1.3, 2.1.4, 2.2.2, 5.1.2, 9.2.1, 9.3.1 |

**Các bước**

1. Mở cơ sở mới (2.1.3)
2. Nhập thông tin in trên chứng từ và tài khoản nhận tiền (2.1.1, 2.1.2)
3. Đặt đơn giá điện, nước, dịch vụ của cơ sở (5.1.2)
4. Khai báo tòa, tầng nếu cần và thêm phòng (2.1.4, 2.2.2)
5. Lọc danh sách và báo cáo theo từng cơ sở hoặc xem gộp (9.2, 9.3)

**Ngoại lệ**

| Trường hợp | Xử lý |
|---|---|
| Hai cơ sở có phòng trùng mã | Cho phép, vì mã phòng chỉ cần khác nhau trong một cơ sở |
| Ngừng cơ sở còn hợp đồng hiệu lực | Không cho ngừng; phải thanh lý hoặc chuyển phòng trước |
| Khách chuyển sang cơ sở khác | Làm theo quy trình 6 |
