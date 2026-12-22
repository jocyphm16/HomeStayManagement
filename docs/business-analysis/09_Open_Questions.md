# 09. Câu hỏi và quyết định đã chốt

> Bản v1.4, ngày 22/12/2026. Phạm vi đã chốt: chỉ chủ nhà trọ dùng hệ thống; hệ thống không kết nối ngân hàng, chủ nhà trọ tự xác nhận chuyển khoản. Lịch sử thay đổi xem tài liệu 00.

Gồm những điểm mã nguồn không trả lời được. Chủ dự án chốt ngày 21/12/2026: Q2, Q13, Q14, Q15 theo phạm vi mới, các câu còn lại theo đề xuất mặc định. Muốn đổi quyết định nào thì ghi vào tài liệu 00 trước, rồi sửa tại đây và các tài liệu, sơ đồ liên quan.

## 1. Quyết định ảnh hưởng tới cấu trúc chức năng

| Mã | Câu hỏi | Ảnh hưởng tới | Mã nguồn hiện tại | Đã chốt |
|---|---|---|---|---|
| Q1 | Có cho thuê theo giường không, tức một phòng nhiều hợp đồng cùng lúc? | Sơ đồ, dữ liệu | Hiện chặn: một phòng một hợp đồng, một người thuê | Không. Một phòng một hợp đồng, một người đại diện và danh sách người ở cùng |
| Q2 | Có tài khoản cho nhân viên không? | Sơ đồ, phân quyền | Chỉ có một tài khoản, chưa có vai trò | Không. Chỉ chủ nhà trọ dùng hệ thống (đổi so với bản v1.0) |
| Q3 | Ngoài điện, nước và 150.000đ phí cố định, có dịch vụ nào tính theo người hoặc số lượng (gửi xe, rác, internet)? | Sơ đồ, dữ liệu | Một mức phí chung cho mọi phòng | Hỗ trợ 3 cách tính: theo đồng hồ, theo phòng, theo người hoặc số lượng |
| Q4 | Có nhận tiền giữ chỗ trước khi ký hợp đồng không? | Sơ đồ | Không có | Để GĐ2, tiền giữ chỗ chuyển thành cọc khi ký |
| Q13 | Người thuê có đăng nhập vào hệ thống không? | Sơ đồ, phạm vi | Không, chỉ có hồ sơ khách thuê | Không. Bỏ cổng thông tin người thuê |
| Q14 | Có phát triển thành nền tảng SaaS cho nhiều chủ nhà trọ không? | Sơ đồ, phạm vi | Không có | Không. Bỏ phân hệ 10 |
| Q15 | Có tự động xác nhận chuyển khoản qua ngân hàng không? | Sơ đồ, phạm vi | Không; chỉ tạo mã QR và nhắc tự kiểm tra | Không, vì rủi ro bảo mật. Chủ nhà trọ tự kiểm tra tài khoản, nhập mã giao dịch rồi xác nhận, giống web nhà thuốc |

## 2. Quyết định ảnh hưởng tới quy tắc nghiệp vụ

| Mã | Câu hỏi | Ảnh hưởng tới | Mã nguồn hiện tại | Đã chốt |
|---|---|---|---|---|
| Q5 | Mức 1 tháng cọc và 2 tháng tạm ứng có áp dụng cho mọi hợp đồng không? | Quy tắc 4.1.2, 4.2.1 | Cố định trong mã nguồn | Là mức mặc định, sửa được trên từng hợp đồng |
| Q6 | Khách vào ở hoặc trả phòng giữa tháng thì tính tiền phòng thế nào? | Quy tắc 6.1.1, 6.1.2, 4.3.5 | Luôn tính đủ tháng | Tính theo số ngày ở trên số ngày của tháng, chỉ cho tháng đầu và tháng cuối |
| Q7 | Khách trả phòng trước hạn thì cọc và tạm ứng xử lý ra sao? Phải báo trước bao nhiêu ngày? | Quy tắc 4.2.3, 4.4.2 | Luôn hoàn đủ, không xét ngày hết hạn | Báo trước 30 ngày thì hoàn đủ; không báo thì mất cọc, vẫn hoàn tạm ứng còn dư |
| Q8 | Hóa đơn mới có tiếp tục in nợ kỳ trước không, và tiền khách trả trừ vào hóa đơn nào trước? | Quy tắc 6.2.1, 6.2.3, 6.3.1; cách sửa lỗi L1 | Cộng nợ cũ vào tổng hóa đơn mới | Vẫn in dòng nợ kỳ trước, nhưng mỗi hóa đơn chỉ giữ phát sinh của kỳ; tiền trả trừ hóa đơn cũ nhất trước |
| Q9 | Hợp đồng hết hạn mà chưa gia hạn, chưa thanh lý thì sao? | Quy tắc 4.3.1, 6.1.1 | Vẫn lập hóa đơn theo giá cũ, không cảnh báo | Tiếp tục theo giá cũ, đánh dấu quá hạn và nhắc đến khi xử lý |
| Q10 | Phát hiện hóa đơn sai sau khi khách đã trả tiền thì xử lý thế nào? | Quy tắc 6.1.3, 6.2.4 | Không hủy được, cũng không sửa được | Chủ nhà trọ hủy khoản thu kèm lý do, hủy hóa đơn, rồi lập lại |
| Q11 | Dùng SQL Server hay PostgreSQL? | Lỗi L2 | Mã nguồn đã commit dùng SQL Server, bản sửa dở chuyển sang PostgreSQL | PostgreSQL, để chạy được trên máy chủ miễn phí (đổi so với bản v1.0, xem CR-06) |
| Q12 | Bạn còn giữ tài liệu Phase 1 (có BR-01, BR-03, BR-04, BR-07, FR-12, NFR-04) không? | Tài liệu 06 | Mã nguồn có nhắc nhưng thư mục không có tệp | Không còn lưu trữ. Quy tắc cũ lấy theo mã nguồn, xem tài liệu 02 mục 6 |
