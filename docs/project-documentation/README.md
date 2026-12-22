# Bộ tài liệu dự án NhaTroManagement

| Mục | Nội dung |
|---|---|
| Tên dự án | NhaTroManagement, website quản lý nhà trọ cho chủ nhà trọ |
| Mục đích | Mục lục và hướng dẫn đọc bộ tài liệu 01–15 |
| Đối tượng đọc | Mọi người dùng bộ tài liệu |
| Phạm vi | Mã nguồn tại commit `8a99a50` (CR-09, 22/12/2026), nhánh `main`, cộng thay đổi giao diện CR-11 chưa commit; tài liệu BA theo nhật ký thay đổi đến bản v1.10 |
| Phiên bản tài liệu | 1.2 (cập nhật theo CR-11: giao diện mới, ảnh màn hình chụp lại) |
| Ngày cập nhật | 22/12/2026 |

Bộ tài liệu được viết từ bằng chứng có thật: mã nguồn, cấu trúc database sinh từ migration, lịch sử Git, tài liệu BA trong `docs/business-analysis/`, kết quả chạy kiểm thử và ảnh chụp màn hình ngày 22/12/2026. Không sửa mã nguồn, database hay cấu hình trong lúc viết tài liệu; lỗi phát hiện được ghi ở tài liệu 13.

Tài liệu liên quan: các tài liệu BA trong [`../business-analysis/`](../business-analysis/), Design System, hướng dẫn deploy (mục Tài liệu khác trong dự án).

## Danh sách tài liệu

| Số | Tài liệu | Nội dung chính | Đối tượng chính |
|---|---|---|---|
| 01 | [Tổng quan dự án](01_Project_Overview.md) | Mục tiêu, phạm vi, người dùng, công nghệ, hiện trạng | Mọi người |
| 02 | [Lịch sử phát triển](02_Project_Development_History.md) | Các giai đoạn, đợt, yêu cầu thay đổi, commit, kiểm thử | Chủ dự án, lập trình viên |
| 03 | [Phân tích nghiệp vụ](03_Business_Analysis.md) | Quy trình, FR01–FR70, BR01–BR60, NFR01–NFR21 với trạng thái | Người phân tích |
| 04 | [Phân rã chức năng](04_Functional_Decomposition.md) | BFD 70 chức năng, đối chiếu từng chức năng với mã nguồn | Người phân tích, lập trình viên |
| 05 | [Đặc tả use case](05_Use_Case_Specification.md) | 16 use case UC01–UC16 với luồng chính, luồng phụ, ngoại lệ | Người phân tích, kiểm thử |
| 06 | [Kiến trúc hệ thống](06_System_Architecture.md) | Kiến trúc phân lớp, cấu trúc thư mục, luồng xử lý, đánh giá | Lập trình viên |
| 07 | [Cơ sở dữ liệu](07_Database_Documentation.md) | 21 bảng, ERD, từ điển dữ liệu, ràng buộc, migration, rủi ro DB-01..DB-08 | Lập trình viên |
| 08 | [Cài đặt và chạy](08_Installation_and_Setup.md) | Yêu cầu môi trường, cấu hình PostgreSQL, chạy, lỗi khi cài | Người cài đặt |
| 09 | [Hướng dẫn sử dụng](09_User_Manual.md) | Từng chức năng, tình huống thực tế, 36 ảnh màn hình | Chủ nhà trọ |
| 10 | [Bảo trì](10_Maintenance_Guide.md) | Kiểm tra định kỳ, sao lưu, log, xử lý nhập sai, sự cố, cập nhật | Người quản trị |
| 11 | [Hướng dẫn lập trình viên](11_Developer_Guide.md) | Quy ước mã, thêm chức năng, phân tích ảnh hưởng, migration, Git | Lập trình viên |
| 12 | [Kiểm thử](12_Testing_Documentation.md) | 186 trường hợp đã chạy (PASS), UAT chưa chạy, hồi quy | Kiểm thử, lập trình viên |
| 13 | [Đánh giá hệ thống, nợ kỹ thuật](13_System_Review_and_Technical_Debt.md) | Mức hoàn thiện, TD-01..TD-21, khác biệt tài liệu và mã | Chủ dự án |
| 14 | [Lộ trình tiếp theo](14_Future_Development_Roadmap.md) | Các đợt còn lại, MoSCoW, tiêu chí nghiệm thu | Chủ dự án |
| 15 | [Ma trận truy vết](15_Requirements_Traceability_Matrix.md) | FR → BFD → UC → BR → mã nguồn → bảng → giao diện → kiểm thử | Người phân tích, kiểm thử |

## Đọc theo vai trò

| Vai trò | Nên đọc |
|---|---|
| Chủ nhà trọ | 01, 09, phần giới hạn ở 13 |
| Người cài đặt, deploy | 08, 10, `docs/HUONG_DAN_DEPLOY.md` |
| Lập trình viên mới | 01, 06, 07, 11, 12, 13 |
| Người phân tích, lập kế hoạch | 02, 03, 04, 05, 14, 15 |

## Tài liệu khác trong dự án

| Thư mục, tệp | Nội dung | Quan hệ với bộ này |
|---|---|---|
| [`../business-analysis/`](../business-analysis/) | Tài liệu BA 00–10: nhật ký thay đổi, BFD, quy tắc, quy trình, lộ trình, DFD | Nguồn gốc của mã chức năng, mã BR, mã CR; bộ này không chép lại mà dẫn tới |
| [`../business-analysis/diagrams/`](../business-analysis/diagrams/) | BFD, DFD dạng draw.io và PNG | Sơ đồ chức năng, luồng dữ liệu dùng chung |
| [`../design/DESIGN_SYSTEM.md`](../design/DESIGN_SYSTEM.md) | Design System "Biển số phòng" | Quy tắc giao diện (tài liệu 11 mục 11.6) |
| [`../HUONG_DAN_DEPLOY.md`](../HUONG_DAN_DEPLOY.md) | Hướng dẫn deploy Render và Neon | Tài liệu 08, 10 bổ sung phần xử lý sự cố, sao lưu |

## Tài nguyên đi kèm

| Thư mục | Nội dung |
|---|---|
| [`assets/screenshots/`](assets/screenshots/) | 36 ảnh màn hình chụp ngày 22/12/2026 với dữ liệu thử (tên, CCCD, số điện thoại là giả) |
| [`assets/diagrams/ERD.mmd`](assets/diagrams/ERD.mmd) | ERD dạng Mermaid, sinh từ khóa ngoại thật của database (cùng nội dung với tài liệu 07) |

Sơ đồ kiến trúc, luồng xử lý, trạng thái được vẽ bằng Mermaid ngay trong tài liệu 06, 07, 14. GitHub và Visual Studio Code (với tiện ích Mermaid) hiển thị được.

## Quy ước dùng chung

**Trạng thái triển khai**

| Trạng thái | Ý nghĩa |
|---|---|
| Đã triển khai (Đã có) | Có trong mã nguồn, chạy được |
| Một phần | Có nhưng thiếu quy tắc hoặc thiếu một phần luồng |
| Thiết kế, chưa triển khai (Chưa có) | Có trong BFD, quy tắc hoặc lộ trình, chưa có mã |
| Đề xuất | Ý kiến của người viết tài liệu, chưa được chủ dự án chốt |
| Chưa xác minh | Chưa có bằng chứng để khẳng định đúng hay sai |

**Trạng thái kiểm thử:** PASS (đã chạy, đạt), FAIL (đã chạy, không đạt), Not Tested (chưa chạy).

**Các loại mã**

| Mã | Ý nghĩa | Nơi định nghĩa |
|---|---|---|
| 1.1 … 9.3.4 | Mã chức năng BFD (đã chốt, không đánh lại) | `../business-analysis/05_Functional_Decomposition.md`, tài liệu 04 |
| FR01–FR70 | Yêu cầu chức năng, theo thứ tự BFD | Tài liệu 03 |
| BR01–BR60 | Quy tắc nghiệp vụ | `../business-analysis/06_Business_Rules.md`, tài liệu 03 |
| NFR01–NFR21 | Yêu cầu phi chức năng | Tài liệu 03 |
| CR-01–CR-11 | Yêu cầu thay đổi (CR-10 đang chờ duyệt) | `../business-analysis/00_Change_Log.md` |
| L1–L14 | Lỗi của mã gốc | `../business-analysis/02_Current_System_Analysis.md`, tài liệu 02 |
| UC01–UC16 | Use case | Tài liệu 05 |
| DB-01–DB-08 | Rủi ro cơ sở dữ liệu | Tài liệu 07 |
| TD-01–TD-21 | Vấn đề, nợ kỹ thuật | Tài liệu 13 |
| TC-001–TC-186, KT-01–KT-09, UAT-01–UAT-17 | Trường hợp kiểm thử tự động, kiểm tra khác, kiểm thử tay | Tài liệu 12 |

## Điều chưa xác minh

- Website trên Render sau commit `7f225d6` đã chạy được hay chưa, và địa chỉ của website.
- Render có tự dựng lại khi push lên `main` hay không (kho được nối bằng địa chỉ công khai).
- Phiên bản PostgreSQL của project Neon.
- Các trường hợp UAT ở tài liệu 12 mục 12.6.

## Cập nhật bộ tài liệu

Khi thay đổi mã nguồn: ghi yêu cầu thay đổi vào `../business-analysis/00_Change_Log.md`, rồi cập nhật trạng thái ở tài liệu 04, 15, thêm trường hợp kiểm thử ở tài liệu 12, cập nhật tài liệu 13, 14. Ghi ngày cập nhật và tăng phiên bản ở bảng đầu mỗi tài liệu đã sửa.
