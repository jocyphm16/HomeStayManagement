# 01. Tổng quan dự án

> Bản v1.4, ngày 22/12/2026. Lịch sử thay đổi xem tài liệu 00.

## 1. Sản phẩm

NhaTroManagement là ứng dụng web giúp **chủ nhà trọ** tự quản lý phòng, khách thuê, hợp đồng, điện nước, hóa đơn và thu chi của mình. Chủ nhà trọ là người dùng duy nhất. Hệ thống dùng được cho một cơ sở nhỏ và mở rộng được cho nhiều cơ sở của cùng một chủ.

Nền tảng: ASP.NET Core MVC, .NET 10, Entity Framework Core, PostgreSQL, QRCoder, QuestPDF. Dự kiến chạy trên Neon (cơ sở dữ liệu) và Render (web), gói miễn phí.

## 2. Mục tiêu

| Mục tiêu ban đầu | Trạng thái | Đáp ứng bằng |
|---|---|---|
| Số hóa hoạt động quản lý nhà trọ | Giữ | Toàn bộ 9 phân hệ |
| Giảm nhập liệu thủ công | Giữ | Ghi chỉ số cả loạt (5.2.1), lập hóa đơn cả loạt (6.1.1) |
| Tự động tính tiền và lập hóa đơn | Giữ | 5.1, 5.2, 6.1 |
| Quản lý chính xác dòng tiền và công nợ | Giữ | 4.2, 6.2, 6.3, phân hệ 7 |
| Hạn chế thất thoát doanh thu | Giữ | Hóa đơn tất toán (6.1.2), theo dõi quá hạn (6.3.2), chỉ số nối tiếp giữa các khách (BR32) |
| Theo dõi tình trạng phòng | Giữ | 2.2.3, 9.1 |
| Quản lý vòng đời hợp đồng | Giữ | Phân hệ 4 |
| Nâng cao trải nghiệm của chủ trọ và người thuê | Thu hẹp | Chỉ phục vụ chủ nhà trọ |
| Hỗ trợ ra quyết định qua báo cáo | Giữ | Phân hệ 9 |
| Nền tảng mở rộng thành SaaS | Bỏ | Xem thay đổi CR-03 ở tài liệu 00 |

## 3. Phạm vi

**Trong phạm vi:** 9 phân hệ, 70 chức năng; MVP 39, giai đoạn 2 31.

| Phân hệ | Tên | MVP | Giai đoạn 2 |
|---|---|---|---|
| 1 | Quản lý tài khoản | 2 | 1 |
| 2 | Quản lý cơ sở và phòng trọ | 4 | 5 |
| 3 | Quản lý khách thuê | 3 | 2 |
| 4 | Quản lý hợp đồng thuê | 11 | 3 |
| 5 | Quản lý điện, nước và dịch vụ | 6 | 2 |
| 6 | Quản lý hóa đơn và thanh toán | 12 | 1 |
| 7 | Quản lý thu chi | 0 | 4 |
| 8 | Quản lý vận hành và bảo trì | 0 | 6 |
| 9 | Báo cáo và thống kê | 1 | 7 |
| | **Tổng** | **39** | **31** |

**Ngoài phạm vi:**

- Tài khoản cho người thuê và nhân viên.
- Phục vụ nhiều chủ nhà trọ trên một hệ thống (SaaS), gói dịch vụ, thuê bao.
- Kết nối ngân hàng, tự động xác nhận chuyển khoản.
- Phát hành hóa đơn điện tử. Bản in chỉ là phiếu tính tiền nội bộ.
- Khai báo tạm trú với cơ quan công an. Hệ thống chỉ theo dõi và nhắc.

## 4. Thuật ngữ

| Thuật ngữ | Nghĩa dùng thống nhất trong tài liệu |
|---|---|
| Cơ sở | Một địa điểm cho thuê, có địa chỉ, đơn giá và tài khoản nhận tiền riêng |
| Khách thuê | Người đứng tên hợp đồng |
| Người ở cùng | Người ở trong phòng nhưng không đứng tên hợp đồng |
| Kỳ | Một tháng tính tiền, viết dạng `2026-12` |
| Tiền cọc | Khoản giữ để bảo đảm, hoàn lại khi trả phòng nếu đủ điều kiện |
| Tạm ứng | Tiền phòng trả trước khi ký, chỉ trừ khi khách sắp rời đi |
| Phát sinh | Số tiền tính trong kỳ, chưa gồm nợ kỳ trước |
| Thực thu | Tiền đã nhận, tính theo ngày thu |
| Tất toán | Lập hóa đơn cuối và quyết toán cọc, tạm ứng khi khách trả phòng |

## 5. Bản đồ tài liệu

| Tệp | Nội dung |
|---|---|
| `00_Change_Log.md` | Lịch sử thay đổi yêu cầu, bảng mã chức năng cũ và mới |
| `01_Project_Overview.md` | Tổng quan, mục tiêu, phạm vi, thuật ngữ |
| `02_Current_System_Analysis.md` | Hiện trạng mã nguồn, lỗi L1 đến L14 |
| `03_Actors_and_Roles.md` | Đối tượng sử dụng, thao tác được phép |
| `04_Business_Processes.md` | 9 quy trình nghiệp vụ |
| `05_Functional_Decomposition.md` | Danh mục chức năng, BFD |
| `06_Business_Rules.md` | Quy tắc nghiệp vụ BR01 đến BR60 |
| `08_Development_Roadmap.md` | Lộ trình phát triển |
| `09_Open_Questions.md` | Câu hỏi và quyết định đã chốt |
| `10_DFD_Description.md` | Mô tả DFD, kho dữ liệu |
| `diagrams/` | Sơ đồ draw.io và ảnh PNG |

Không có tài liệu 07 (ma trận phân quyền) vì chỉ còn một vai trò. Phần thao tác được phép nằm ở tài liệu 03.
