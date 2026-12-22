# 14. Lộ trình phát triển tiếp theo

| Mục | Nội dung |
|---|---|
| Mục đích | Liệt kê phần việc **chưa làm** theo thứ tự đề xuất, kèm mục tiêu, giá trị, phụ thuộc, rủi ro và tiêu chí nghiệm thu cho từng đợt |
| Đối tượng đọc | Chủ dự án, lập trình viên |
| Phạm vi | Chức năng Một phần và Chưa có trong BFD (tài liệu 04), nợ kỹ thuật (tài liệu 13). Không liệt kê chức năng đã hoàn thành |
| Phiên bản tài liệu | 1.0 |
| Ngày cập nhật | 22/12/2026 |

Tài liệu liên quan: `docs/business-analysis/08_Development_Roadmap.md` (lộ trình gốc v1.4, nội dung từng đợt, chuyển đổi dữ liệu), [04. Phân rã chức năng](04_Functional_Decomposition.md), [13. Đánh giá hệ thống](13_System_Review_and_Technical_Debt.md), [15. Ma trận truy vết](15_Requirements_Traceability_Matrix.md).

Tài liệu này **không** đặt ngày hoàn thành hay số phiên bản phát hành, vì chưa có quyết định nào về các mốc đó. Thứ tự đợt và mã chức năng giữ đúng lộ trình gốc; phần nào là đề xuất mới của tài liệu này thì ghi rõ.

## Mục lục

- [14.1. Tổng quan](#141-tổng-quan)
- [14.2. Phân loại MoSCoW](#142-phân-loại-moscow)
- [14.3. Chi tiết từng đợt](#143-chi-tiết-từng-đợt)
- [14.4. Đề xuất kỹ thuật ngoài BFD](#144-đề-xuất-kỹ-thuật-ngoài-bfd)
- [14.5. Phạm vi đã loại bỏ](#145-phạm-vi-đã-loại-bỏ)

## 14.1. Tổng quan

| Giai đoạn | Đã xong | Còn lại | Đợt còn lại |
|---|---|---|---|
| GĐ1 (MVP), 39 chức năng | 34 đã có | 4 một phần (4.2.3, 4.4.2, 6.1.1, 9.1), 1 chưa có (6.1.2) | Đợt 4, Đợt 5 |
| GĐ2 (vận hành nâng cao), 31 chức năng | 7 đã có (làm sớm ở Đợt 2b theo CR-08) | 1 một phần (5.2.3), 23 chưa có | Đợt 6 đến Đợt 10 |

Thứ tự và phụ thuộc của các đợt còn lại (đợt 0, 1, 2, 2b, 3 đã xong ngày 22/12/2026). "Đợt S" là đề xuất mới của tài liệu này.

```mermaid
flowchart LR
  S["Đợt S (đề xuất)<br>Sửa nhanh nợ kỹ thuật"]
  B4["Đợt 4<br>Hóa đơn, thanh toán:<br>tháng lẻ, phân bổ"]
  B5["Đợt 5<br>Trả phòng, tất toán,<br>tổng quan"]
  B6["Đợt 6<br>Nhiều cơ sở, nhật ký"]
  B7["Đợt 7<br>Giấy tờ, giữ chỗ,<br>chuyển phòng"]
  B8["Đợt 8<br>Chỉ số nâng cao"]
  B9["Đợt 9<br>Thu chi, điều chỉnh hóa đơn"]
  B10["Đợt 10<br>Báo cáo, nhắc việc"]
  S --> B4
  B4 --> B5
  B5 --> B6
  B5 --> B7
  B5 --> B9
  B9 --> B10
```

Đợt 8 chỉ phụ thuộc Đợt 3 (đã xong) nên làm lúc nào cũng được; nếu sắp thay đồng hồ điện nước thì nên làm sớm.

## 14.2. Phân loại MoSCoW

| Mức | Đợt | Chức năng còn lại |
|---|---|---|
| **Must** (bắt buộc cho MVP) | 4, 5 | 6.1.1 (phần tháng lẻ), 6.2.1, 6.2.3 (phần phân bổ), 4.2.3, 4.4.2, 6.1.2, 9.1 |
| **Should** (nên có) | 6, 7, 8 | 1.3, 2.1.3, 2.1.4, 2.2.1, 3.1.2, 3.3, 4.1.1, 4.3.5, 5.2.3, 5.2.4 |
| **Could** (có thể có) | 9, 10 | 6.1.4, 7.1–7.4, 8.3.1, 8.3.2, 9.2.1–9.2.3, 9.3.1–9.3.4 |
| **Won't** (không làm) | | Giai đoạn 3: SaaS, tài khoản cho người thuê, kết nối ngân hàng (mục 14.5) |

Cách xếp: đợt thuộc MVP là Must; đợt GĐ2 phục vụ vận hành hằng ngày là Should; thu chi và báo cáo là Could vì chủ trọ đã có số liệu thu tiền và công nợ để dùng tạm. Đây là cách xếp của tài liệu này, chủ dự án có thể đổi.

## 14.3. Chi tiết từng đợt

### Đợt S: Sửa nhanh nợ kỹ thuật (đề xuất mới)

| Mục | Nội dung |
|---|---|
| Mục tiêu | Chặn dữ liệu sai ở hóa đơn và có kiểm thử chạy lại được trước khi sửa phần tính tiền ở Đợt 4 |
| Giá trị | Tránh hóa đơn có tổng âm hoặc không khớp dòng chi tiết; mỗi lần sửa sau đều kiểm lại được |
| Ưu tiên | Must (P1 ở tài liệu 13) |
| Tiên quyết | Chủ dự án đồng ý mở đợt này |
| Phụ thuộc | Không |
| Phạm vi | TD-04 (kiểm tra phí khác, giảm trừ ở máy chủ, BR42); TD-12 (lý do hủy hóa đơn, BR43); TD-06 (đưa kịch bản 186 mục vào thư mục `tests/` của kho) |
| Rủi ro | Thêm cột lý do hủy cần migration; thấp |
| Tiêu chí nghiệm thu | Phí khác, giảm trừ âm bị từ chối; giảm trừ lớn hơn số phải thu bị từ chối; hủy hóa đơn phải nhập lý do, lý do hiện ở trang hóa đơn; kịch bản kiểm thử chạy được từ kho và đạt toàn bộ |

### Đợt 4: Hóa đơn, thanh toán (phần còn lại)

| Mục | Nội dung |
|---|---|
| Mục tiêu | Tiền phòng tháng đầu tính theo số ngày ở; một lần trả tiền phân bổ được vào nhiều hóa đơn |
| Giá trị | Bỏ việc tự trừ bằng Giảm trừ; một mã giao dịch ngân hàng ghi một lần đúng như sao kê |
| Ưu tiên | Must |
| Tiên quyết | Đợt S (đề xuất); sao lưu database trước khi deploy |
| Phụ thuộc | Đợt 2, Đợt 3 (đã xong) |
| Phạm vi | 6.1.1: BR38, BR39 (tháng lẻ cho tiền phòng và dịch vụ theo phòng, theo người). 6.2.1, 6.2.3: BR48, BR50 (một khoản thu, phân bổ vào hóa đơn cũ nhất trước; TD-03). Rà lại L14 (các bước tiền chung một giao dịch) cho phần mới |
| Rủi ro | Thay đổi cấu trúc khoản thu (một khoản thu – nhiều hóa đơn) cần migration chuyển dữ liệu cũ; ảnh hưởng Công nợ, Tổng quan, lịch sử thu tiền. Lộ trình gốc ghi "không phải chuyển dữ liệu" cho BR48, cần kiểm lại khi thiết kế |
| Tiêu chí nghiệm thu | Theo lộ trình gốc: tháng đầu tính theo ngày ở; một lần trả nhiều kỳ trừ đúng hóa đơn cũ nhất. Thêm: các trường hợp kiểm thử cũ vẫn đạt; hóa đơn đã lập trước đợt không đổi số |

### Đợt 5: Trả phòng, tất toán, tổng quan

| Mục | Nội dung |
|---|---|
| Mục tiêu | Thanh lý hợp đồng trọn vẹn: chốt chỉ số, hóa đơn tất toán, cấn trừ cọc, công nợ khớp |
| Giá trị | Sửa lỗi L3 (công nợ sai sau khi khách đi) và L11 (Tổng quan trộn hai loại số) |
| Ưu tiên | Must |
| Tiên quyết | Đợt 4 (tháng cuối tính theo ngày ở dùng chung cách tính với tháng đầu) |
| Phụ thuộc | Đợt 2b (biên bản trả phòng, đã xong) |
| Phạm vi | 6.1.2 hóa đơn tất toán; 4.4.2 thanh lý (BR25: chỉ thanh lý khi đã chốt chỉ số và có hóa đơn tất toán); 4.2.3 hoàn trả, khấu trừ cọc (BR24 mất cọc khi trả trước hạn không báo 30 ngày, BR26, BR27 hóa đơn được cấn trừ ghi là đã thanh toán); 9.1 tổng quan tách doanh thu phát sinh và tiền thực thu (BR55). Liên quan TD-01, TD-05 |
| Rủi ro | Hợp đồng đã trả phòng trước Đợt 5 có hóa đơn còn treo nợ: cần quyết định cách xử lý dữ liệu cũ (ví dụ ghi khoản cấn trừ cho các hóa đơn đó) |
| Tiêu chí nghiệm thu | Theo lộ trình gốc: thanh lý xong thì công nợ, cọc, trạng thái phòng khớp nhau; Tổng quan tách doanh thu phát sinh và thực thu |

### Đợt 6: Nhiều cơ sở, nhật ký

| Mục | Nội dung |
|---|---|
| Mục tiêu | Quản lý được cơ sở thứ hai; tra được ai đổi gì, lúc nào |
| Giá trị | Mở rộng khi chủ trọ có thêm nhà; điều tra sai lệch số liệu (TD-11) |
| Ưu tiên | Should |
| Tiên quyết | Đợt 5 |
| Phụ thuộc | Nền dữ liệu `PropertyId` đã có từ Đợt 1 |
| Phạm vi | 1.3 nhật ký thao tác; 2.1.3 mở, ngừng cơ sở; 2.1.4 tòa nhà, tầng; 2.2.1 loại phòng |
| Rủi ro | Mọi màn hình, truy vấn phải lọc theo cơ sở đang chọn; dễ sót. Nhật ký làm tăng dung lượng database (giới hạn 1 GB của Neon) |
| Tiêu chí nghiệm thu | Theo lộ trình gốc: thêm được cơ sở thứ hai có đơn giá và tài khoản riêng; tra được ai đổi gì, lúc nào |

### Đợt 7: Giấy tờ, giữ chỗ, chuyển phòng

| Mục | Nội dung |
|---|---|
| Mục tiêu | Lưu giấy tờ khách, giữ chỗ trước khi ký, chuyển phòng không phải làm lại hợp đồng bằng tay |
| Giá trị | Bỏ cách làm tạm "trả phòng rồi lập hợp đồng mới" khi chuyển phòng (tài liệu 09 mục 9.3) |
| Ưu tiên | Should |
| Tiên quyết | Đợt 5 (chuyển phòng dùng tất toán theo ngày ở, BR28) |
| Phụ thuộc | Không phụ thuộc Đợt 6 |
| Phạm vi | 3.1.2 lưu giấy tờ tùy thân; 3.3 theo dõi khai báo tạm trú; 4.1.1 giữ chỗ; 4.3.5 chuyển phòng |
| Rủi ro | Lưu ảnh giấy tờ: máy chủ miễn phí của Render không giữ tệp tải lên, cần nơi lưu tệp riêng; ảnh CCCD là dữ liệu cá nhân nhạy cảm, cần bảo vệ |
| Tiêu chí nghiệm thu | Theo lộ trình gốc: lưu được ảnh giấy tờ; giữ chỗ trước khi ký; chuyển phòng không phải lập lại hợp đồng bằng tay |

### Đợt 8: Chỉ số nâng cao

| Mục | Nội dung |
|---|---|
| Mục tiêu | Cảnh báo chỉ số bất thường đúng BR34; ghi nhận thay đồng hồ |
| Giá trị | Phát hiện ghi nhầm, rò rỉ; tính đúng khi thay đồng hồ (TD-16) |
| Ưu tiên | Should |
| Tiên quyết | Không (Đợt 3 đã xong) |
| Phụ thuộc | Đợt 3 |
| Phạm vi | 5.2.3 (hiện chỉ nhắc khi gấp đôi tháng trước; cần trung bình 3 kỳ và trường hợp bằng 0); 5.2.4 thay đồng hồ (BR33 ngoại lệ) |
| Rủi ro | Chỉ số đã ghi theo cách làm tạm (cộng số đồng hồ cũ) cần quy đổi |
| Tiêu chí nghiệm thu | Theo lộ trình gốc: cảnh báo chỉ số bất thường; ghi được thay đồng hồ |

### Đợt 9: Thu chi, điều chỉnh hóa đơn

| Mục | Nội dung |
|---|---|
| Mục tiêu | Sổ quỹ đầy đủ: khoản thu từ hóa đơn, phiếu thu, phiếu chi |
| Giá trị | Biết lãi lỗ thật; chi phí sửa chữa chủ trọ chịu vào phiếu chi (BR58) |
| Ưu tiên | Could |
| Tiên quyết | Đợt 5 |
| Phụ thuộc | Đợt 2b (chi phí sửa chữa) |
| Phạm vi | 6.1.4 điều chỉnh hóa đơn đã thu (BR44); 7.1 danh mục thu chi; 7.2 phiếu thu; 7.3 phiếu chi; 7.4 sổ quỹ (BR54, BR56, BR57) |
| Rủi ro | Dễ ghi trùng tiền đã thu qua hóa đơn, cọc (BR56); cách tính tiền cọc là doanh thu hay tiền giữ hộ (BR54) cần chủ trọ xác nhận |
| Tiêu chí nghiệm thu | Theo lộ trình gốc: sổ quỹ khớp với tổng khoản thu, phiếu thu, phiếu chi |

### Đợt 10: Báo cáo, nhắc việc

| Mục | Nội dung |
|---|---|
| Mục tiêu | Báo cáo theo tháng, quý, năm; soạn thông báo, nhắc việc |
| Giá trị | Thay bảng tính tay; nhắc thu tiền, hết hạn hợp đồng |
| Ưu tiên | Could |
| Tiên quyết | Đợt 9 (chi phí, lợi nhuận) |
| Phụ thuộc | Đợt 5 (doanh thu tách hai số) |
| Phạm vi | 8.3.1 soạn thông báo (chủ trọ tự gửi, BR59); 8.3.2 nhắc việc; 9.2.1–9.2.3 thống kê vận hành; 9.3.1–9.3.4 thống kê tài chính |
| Rủi ro | Truy vấn báo cáo nhiều năm chậm nếu chưa xử lý TD-09 |
| Tiêu chí nghiệm thu | Theo lộ trình gốc: báo cáo theo tháng, quý, năm, cơ sở; lợi nhuận khớp sổ quỹ và hóa đơn |

## 14.4. Đề xuất kỹ thuật ngoài BFD

Các việc dưới đây không phải chức năng trong BFD; làm xen vào các đợt khi phù hợp. Tất cả là **đề xuất**.

| Việc | Vấn đề | Đề xuất gắn vào |
|---|---|---|
| Sao lưu định kỳ | TD-08 | Làm tay ngay (tài liệu 10); tự động hóa khi có điều kiện |
| Kiểm thử đơn vị cho tính tiền | TD-06 | Đợt S, Đợt 4 |
| Chứng từ chép thông tin lúc lập | TD-07, BR45 | Đợt 5 (hóa đơn tất toán) hoặc Đợt 9 |
| Log thao tác tiền | TD-11 | Đợt 6 cùng 1.3 |
| Mã hóa khóa DataProtection | TD-21 | Khi có dịp |
| Truy vấn có điều kiện, `AsNoTracking` | TD-09 | Trước Đợt 10 |
| Khóa ngoại Restrict cho `Contracts` | TD-10 | Migration kế tiếp |
| Nhánh, tag, commit nhỏ | TD-19 | Từ đợt kế tiếp |

## 14.5. Phạm vi đã loại bỏ

Theo nhật ký thay đổi (`docs/business-analysis/00_Change_Log.md`) và lộ trình gốc, **Giai đoạn 3** (SaaS và tích hợp) đã bỏ theo CR-03 và CR-04. Các quyết định liên quan:

- CR-02: hệ thống chỉ dành cho chủ nhà trọ; người thuê, nhân viên không đăng nhập; không có phân quyền.
- CR-03: bỏ hướng SaaS (phân hệ 10 cũ).
- CR-04: chuyển khoản do chủ trọ tự xác nhận; không kết nối ngân hàng (BR49).
- Hệ thống chỉ soạn thông báo; chủ trọ tự gửi (BR59).

Muốn đưa lại các mục này, ghi yêu cầu thay đổi mới vào tài liệu 00 trước.
