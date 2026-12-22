# 05. Đặc tả Use Case

| Mục | Nội dung |
|---|---|
| Mục đích | Đặc tả các tình huống sử dụng cốt lõi theo đúng cách hệ thống đang xử lý, gồm luồng chính, luồng thay thế và luồng lỗi |
| Đối tượng đọc | BA, lập trình viên, người viết kiểm thử |
| Phạm vi | 16 use case của các nghiệp vụ đã triển khai: tài khoản, hợp đồng, điện nước, dịch vụ, hóa đơn, thanh toán, trả phòng, sửa chữa. Các thao tác thêm, sửa, xem đơn giản (phòng, khách, đồ đạc) không đặc tả thành use case, xem tài liệu 09 |
| Phiên bản tài liệu | 1.1 (cập nhật theo CR-09) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | Mã nguồn commit `7f225d6` cộng thay đổi CR-09 (nước tính theo người). Thông báo lỗi trong luồng lỗi được chép đúng chữ từ Service, Controller hoặc ViewModel |

Tài liệu liên quan: [03. Phân tích nghiệp vụ](03_Business_Analysis.md) (quy trình, BR), [04. Danh mục chức năng](04_Functional_Decomposition.md), [12. Kiểm thử](12_Testing_Documentation.md) (mã kiểm thử ở cột "Kiểm thử").

**Use case** là một tình huống người dùng làm một việc có ý nghĩa với hệ thống, từ khi bắt đầu đến khi có kết quả. **Precondition** là điều kiện phải đúng trước khi bắt đầu, **postcondition** là trạng thái sau khi xong. **Trigger** là sự kiện khiến người dùng bắt đầu.

## Mục lục

- [Sơ đồ tổng quát](#sơ-đồ-tổng-quát)
- [UC01. Đăng nhập](#uc01-đăng-nhập)
- [UC02. Đổi mật khẩu, lấy lại mật khẩu](#uc02-đổi-mật-khẩu-lấy-lại-mật-khẩu)
- [UC03. Lập hợp đồng thuê](#uc03-lập-hợp-đồng-thuê)
- [UC04. Ghi tiền cọc, tạm ứng khách nộp](#uc04-ghi-tiền-cọc-tạm-ứng-khách-nộp)
- [UC05. Thêm người ở cùng, ghi ngày đi](#uc05-thêm-người-ở-cùng-ghi-ngày-đi)
- [UC06. Gia hạn hợp đồng, đổi giá và mức cọc](#uc06-gia-hạn-hợp-đồng-đổi-giá-và-mức-cọc)
- [UC07. Lập biên bản nhận phòng, trả phòng](#uc07-lập-biên-bản-nhận-phòng-trả-phòng)
- [UC08. Ghi chỉ số điện nước định kỳ](#uc08-ghi-chỉ-số-điện-nước-định-kỳ)
- [UC09. Sửa chỉ số ghi sai](#uc09-sửa-chỉ-số-ghi-sai)
- [UC10. Quản lý dịch vụ, đơn giá và đăng ký cho hợp đồng](#uc10-quản-lý-dịch-vụ-đơn-giá-và-đăng-ký-cho-hợp-đồng)
- [UC11. Lập hóa đơn định kỳ](#uc11-lập-hóa-đơn-định-kỳ)
- [UC12. Hủy hóa đơn](#uc12-hủy-hóa-đơn)
- [UC13. Ghi nhận thanh toán](#uc13-ghi-nhận-thanh-toán)
- [UC14. Hủy khoản thu ghi nhầm](#uc14-hủy-khoản-thu-ghi-nhầm)
- [UC15. Xác nhận không gia hạn và trả phòng](#uc15-xác-nhận-không-gia-hạn-và-trả-phòng)
- [UC16. Ghi và xử lý sửa chữa](#uc16-ghi-và-xử-lý-sửa-chữa)

## Sơ đồ tổng quát

Mermaid không có ký hiệu use case chuẩn UML; sơ đồ dưới dùng hình bầu dục cho use case và hình người là chủ nhà trọ.

```mermaid
flowchart LR
    CT(["👤 Chủ nhà trọ"])
    subgraph TK[Tài khoản]
        UC01([UC01 Đăng nhập])
        UC02([UC02 Đổi, lấy lại mật khẩu])
    end
    subgraph HD[Hợp đồng]
        UC03([UC03 Lập hợp đồng])
        UC04([UC04 Ghi tiền cọc, tạm ứng])
        UC05([UC05 Người ở cùng])
        UC06([UC06 Gia hạn, đổi điều khoản])
        UC07([UC07 Biên bản nhận, trả phòng])
        UC15([UC15 Không gia hạn, trả phòng])
    end
    subgraph DN[Điện nước, dịch vụ]
        UC08([UC08 Ghi chỉ số])
        UC09([UC09 Sửa chỉ số ghi sai])
        UC10([UC10 Dịch vụ, đơn giá])
    end
    subgraph HDT[Hóa đơn, thanh toán]
        UC11([UC11 Lập hóa đơn])
        UC12([UC12 Hủy hóa đơn])
        UC13([UC13 Ghi nhận thanh toán])
        UC14([UC14 Hủy khoản thu])
    end
    UC16([UC16 Sửa chữa])
    CT --- UC01 & UC02 & UC03 & UC04 & UC05 & UC06 & UC07 & UC15
    CT --- UC08 & UC09 & UC10 & UC11 & UC12 & UC13 & UC14 & UC16
    UC11 -. cần .-> UC08
    UC13 -. trên .-> UC11
    UC09 -. phải trước .-> UC12
```

Bảng tóm tắt:

| ID | Use case | Chức năng BFD | Trạng thái |
|---|---|---|---|
| UC01 | Đăng nhập | 1.1 | Đã triển khai |
| UC02 | Đổi mật khẩu, lấy lại mật khẩu | 1.2 | Đã triển khai |
| UC03 | Lập hợp đồng thuê | 4.1.2, 4.1.3, 5.1.3 | Đã triển khai |
| UC04 | Ghi tiền cọc, tạm ứng khách nộp | 4.2.1, 4.2.2 | Đã triển khai |
| UC05 | Thêm người ở cùng, ghi ngày đi | 3.2.1, 3.2.2 | Đã triển khai |
| UC06 | Gia hạn hợp đồng, đổi giá và mức cọc | 4.3.2, 4.3.4 | Đã triển khai |
| UC07 | Lập biên bản nhận phòng, trả phòng | 4.4.1, 2.3.2 | Đã triển khai |
| UC08 | Ghi chỉ số điện nước định kỳ | 5.2.1 | Đã triển khai |
| UC09 | Sửa chỉ số ghi sai | 5.2.2 | Đã triển khai |
| UC10 | Quản lý dịch vụ, đơn giá và đăng ký cho hợp đồng | 5.1.1, 5.1.2, 5.1.3 | Đã triển khai |
| UC11 | Lập hóa đơn định kỳ | 6.1.1 | Một phần (chưa tính tháng lẻ) |
| UC12 | Hủy hóa đơn | 6.1.3 | Đã triển khai (chưa bắt ghi lý do) |
| UC13 | Ghi nhận thanh toán | 6.2.1, 6.2.2, 6.2.3 | Đã triển khai (chưa phân bổ nhiều hóa đơn) |
| UC14 | Hủy khoản thu ghi nhầm | 6.2.4 | Đã triển khai |
| UC15 | Xác nhận không gia hạn và trả phòng | 4.3.3, 4.2.3, 4.4.2 | Một phần |
| UC16 | Ghi và xử lý sửa chữa | 8.1.1, 8.1.2, 8.1.3 | Đã triển khai |

Actor chính của mọi use case là **chủ nhà trọ**. Actor phụ là **hệ thống** (tự tính toán) khi có ghi.

---

## UC01. Đăng nhập

| Mục | Nội dung |
|---|---|
| Mục tiêu | Vào được phần mềm an toàn |
| Actor phụ | Không |
| Trigger | Mở địa chỉ web khi chưa đăng nhập; mọi trang khác tự chuyển về `/Account/Login` |
| Precondition | Có tài khoản. Lần chạy đầu tài khoản `admin` được tạo với mật khẩu từ biến `AdminPassword` (trên máy cá nhân ở chế độ Development là `Admin@123`) |
| Postcondition | Có cookie đăng nhập 8 giờ; `FailedLoginCount` về 0 |
| Dữ liệu | `Users` |
| Mã nguồn | `AccountController.Login`, `AuthService.LoginAsync`, `SignInCookie.SignInAsync` |
| Kiểm thử | TC-001..004, TC-014..015, TC-019, TC-021 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Chủ trọ nhập tên đăng nhập, mật khẩu, bấm **Đăng nhập**.
2. Hệ thống tìm tài khoản theo tên, không phân biệt hoa thường; kiểm tra mật khẩu băm.
3. Đúng: tạo cookie, chuyển về trang đang muốn mở hoặc Tổng quan.

**Alternative flow**
- 3a. Tài khoản có `MustChangePassword = true` (lần đầu): mọi trang bị chuyển tới **Đổi mật khẩu** cho đến khi đổi xong (UC02). Trang này không hiện menu.

**Exception flow**
- 2a. Sai tên hoặc mật khẩu: "Sai tài khoản hoặc mật khẩu", tăng số lần sai.
- 2b. Sai lần thứ 5: khóa 15 phút. Kể cả nhập đúng mật khẩu trong thời gian này cũng báo "Nhập sai nhiều lần nên tạm khóa đăng nhập. Thử lại sau … phút, hoặc dùng mã khôi phục." Máy đang đăng nhập sẵn không bị ảnh hưởng.

**Business rules:** BR01, BR02. Khóa 5 lần, 15 phút là mức đề xuất (`AuthService.MaxFailedLogins`, `LockTime`).

## UC02. Đổi mật khẩu, lấy lại mật khẩu

| Mục | Nội dung |
|---|---|
| Mục tiêu | Thay mật khẩu ban đầu; vào lại được khi quên mật khẩu |
| Trigger | Lần đăng nhập đầu; chủ trọ muốn đổi; quên mật khẩu |
| Precondition | Đổi: đã đăng nhập. Lấy lại: có mã khôi phục |
| Postcondition | Mật khẩu mới có hiệu lực; `SecurityStamp` đổi nên các máy khác bị đăng xuất; cấp **mã khôi phục mới** và hiện **một lần** |
| Dữ liệu | `Users.PasswordHash`, `RecoveryCodeHash`, `SecurityStamp`, `MustChangePassword` |
| Mã nguồn | `AccountController.ChangePassword`, `ForgotPassword`, `NewRecoveryCode`, `RecoveryCode`; `AuthService.ChangePasswordAsync`, `ResetPasswordAsync`, `CreateRecoveryCodeAsync` |
| Kiểm thử | TC-005..013, TC-016..018, TC-020, TC-022 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow (đổi mật khẩu)**
1. Mở **Tài khoản → Đổi mật khẩu** (hoặc bị chuyển tới ở lần đầu).
2. Nhập mật khẩu hiện tại, mật khẩu mới (ít nhất 8 ký tự), nhập lại.
3. Hệ thống lưu mật khẩu băm, đổi `SecurityStamp`, tạo mã khôi phục, chuyển tới trang **Ghi lại mã khôi phục**.
4. Chủ trọ ghi mã ra giấy, bấm **Tôi đã ghi lại mã**.

**Alternative flow**
- A1. Quên mật khẩu: ở trang đăng nhập bấm liên kết quên mật khẩu, nhập tên đăng nhập, mã khôi phục, mật khẩu mới. Mã gõ thường hay có khoảng trắng vẫn được. Thành công thì đăng nhập luôn, gỡ khóa, cấp mã mới; mã cũ hết hiệu lực.
- A2. Tạo mã khôi phục mới ở trang Tài khoản (phải nhập mật khẩu hiện tại).
- A3. Đổi tên đăng nhập, họ tên ở trang Tài khoản.

**Exception flow**
- "Mật khẩu hiện tại không đúng"; "Mật khẩu mới phải khác mật khẩu hiện tại"; "Mật khẩu mới dài ít nhất 8 ký tự"; "Hai lần nhập mật khẩu mới không giống nhau".
- "Tên đăng nhập hoặc mã khôi phục không đúng".
- "Tên đăng nhập này đã có người dùng" (đổi tên).
- Mất cả mật khẩu lẫn mã khôi phục: không có trên giao diện; làm ở máy chủ bằng biến `AdminPasswordReset` (tài liệu 10).

**Business rules:** BR02.

## UC03. Lập hợp đồng thuê

| Mục | Nội dung |
|---|---|
| Mục tiêu | Ghi nhận khách thuê một phòng với thời hạn, giá, mức cọc, tạm ứng |
| Actor phụ | Hệ thống (đổi trạng thái phòng, đăng ký dịch vụ mặc định) |
| Trigger | Khách đồng ý thuê |
| Precondition | Phòng ở trạng thái Trống và không có hợp đồng hiệu lực; người đứng tên đã có hồ sơ với số điện thoại và CCCD |
| Postcondition | Hợp đồng `Status = 0`; phòng `DangThue`; các dịch vụ có "tự thêm vào hợp đồng mới" được đăng ký từ ngày bắt đầu. Chưa có dòng tiền nào trong sổ cọc |
| Dữ liệu | `Contracts`, `Rooms`, `ServiceRegistrations` |
| Mã nguồn | `ContractController.Create` (GET điền sẵn, POST), `ContractService.CreateAsync`, `ContractController.Print`, `ContractPdfGenerator.Generate` |
| Kiểm thử | TC-041, TC-062, TC-078..079, TC-114..117, TC-133, TC-157..158 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Từ trang Phòng, Khách thuê hoặc Hợp đồng bấm **Lập hợp đồng**.
2. Chọn phòng, người đứng tên; nhập ngày bắt đầu, ngày hết hạn (bỏ trống nếu không thời hạn), giá thuê. Mức cọc 1 tháng và tạm ứng 2 tháng được điền sẵn theo giá, sửa được.
3. Bấm **Lập hợp đồng**. Hệ thống kiểm tra, rồi trong một giao dịch: thêm hợp đồng, đăng ký dịch vụ mặc định, đổi phòng sang Đang thuê.
4. Chuyển tới trang hợp đồng với thông báo gợi ý bước tiếp: lập biên bản nhận phòng, ghi tiền cọc và tạm ứng.
5. Bấm **In hợp đồng** để tải PDF cho hai bên ký.

**Exception flow**
- "Phòng … không còn trống, hãy chọn phòng khác".
- "Hồ sơ của … chưa có số CCCD hoặc số điện thoại. Bổ sung ở trang Khách thuê rồi lập hợp đồng".
- "Ngày hết hạn phải sau ngày bắt đầu".
- "Giá thuê phải lớn hơn 0"; "Tiền cọc không hợp lệ"; "Tạm ứng không hợp lệ".

**Business rules:** BR05, BR08, BR10, BR11, BR16, BR17, BR18.

## UC04. Ghi tiền cọc, tạm ứng khách nộp

| Mục | Nội dung |
|---|---|
| Mục tiêu | Lưu số tiền khách thực nộp khi ký, tách khỏi doanh thu |
| Trigger | Khách nộp tiền cọc, tạm ứng (một lần hoặc nhiều lần) |
| Precondition | Hợp đồng hiệu lực |
| Postcondition | Dòng `Kind = Thu` trong sổ; số còn thiếu trên trang hợp đồng giảm |
| Dữ liệu | `HeldMoneyEntries` |
| Mã nguồn | `ContractController.Collect`, `CancelHeld`; `HeldMoneyService.CollectAsync`, `CancelAsync` |
| Kiểm thử | TC-042..051 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Trên trang hợp đồng, mục **Tiền cọc và tạm ứng**, nhập tiền cọc nhận, tạm ứng nhận, hình thức, ngày nhận, ghi chú.
2. Bấm **Ghi tiền đã nhận**. Thông báo "Đã ghi tiền khách nộp."

**Alternative flow**
- A1. Chuyển khoản: chọn **Chuyển khoản**, nhập mã giao dịch ngân hàng.
- A2. Ghi nhầm: ở **Sổ tiền cọc và tạm ứng** mở **Hủy** trên dòng đó, nhập lý do, bấm **Hủy khoản này**. Dòng bị gạch, không xóa.

**Exception flow**
- "Nhập số tiền đã nhận, lớn hơn 0"; "Ngày nhận tiền không được ở tương lai".
- "Tiền cọc chỉ ghi thêm được tối đa …đ"; "Tạm ứng chỉ ghi thêm được tối đa …đ".
- "Khách đã báo không gia hạn, tạm ứng đang được trừ dần nên không thu thêm".
- "Chuyển khoản phải có mã giao dịch"; "Mã giao dịch … đã được ghi trước đó".
- Hủy: "Nhập lý do hủy"; "Khoản này do phần mềm tự ghi, không hủy riêng được"; "Một phần tiền này đã trừ vào hóa đơn. Hủy hóa đơn đó trước"; "Hợp đồng đã kết thúc, không hủy được khoản thu".

**Business rules:** BR18, BR49, BR50, BR54, BR60.

## UC05. Thêm người ở cùng, ghi ngày đi

| Mục | Nội dung |
|---|---|
| Mục tiêu | Biết ai đang ở trong phòng, từ khi nào, để tính phí theo người |
| Trigger | Có người dọn vào hoặc rời đi |
| Precondition | Hợp đồng hiệu lực |
| Postcondition | Dòng `ContractOccupants`; số người ở vào một ngày = 1 người đứng tên + người ở cùng có mặt ngày đó |
| Dữ liệu | `ContractOccupants`, `Tenants` |
| Mã nguồn | `ContractController.AddOccupant`, `EditOccupant`; `OccupantService.AddAsync`, `UpdateDatesAsync` |
| Kiểm thử | TC-052..057 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Trang hợp đồng, mục **Người ở**, bấm **Thêm người ở cùng**.
2. Chọn người đã có hồ sơ, hoặc nhập họ tên (điện thoại, CCCD không bắt buộc với người ở cùng), nhập ngày đến.
3. Bấm **Thêm người ở cùng**.

**Alternative flow**
- A1. Rời đi: bấm **Ghi ngày đi** trên dòng người đó, nhập ngày đi, **Lưu**. Người đó vẫn ở trong lịch sử.

**Exception flow**
- "Ngày đến không được trước ngày bắt đầu hợp đồng (…)"; "Ngày đi không được trước ngày đến".
- "… đang đứng tên hợp đồng này"; "… đã có trong danh sách người ở".
- "Số CCCD này là của …, đã có hồ sơ. Chọn ở ô Người đã có hồ sơ".
- "Nhập họ tên người ở cùng, hoặc chọn người đã có hồ sơ".

**Business rules:** BR10, BR13, BR14.

## UC06. Gia hạn hợp đồng, đổi giá và mức cọc

| Mục | Nội dung |
|---|---|
| Mục tiêu | Kéo dài thời hạn hoặc ghi thỏa thuận mới, giữ lịch sử |
| Trigger | Hợp đồng sắp hết hạn (Tổng quan, tab Sắp hết, quá hạn) hoặc hai bên thỏa thuận lại |
| Precondition | Hợp đồng hiệu lực |
| Postcondition | Dòng `ContractChanges`; `EndDate` mới (gia hạn); `RenewalStatus` về 0 nếu trước đó là không gia hạn; giá mới áp dụng từ tháng hiệu lực |
| Dữ liệu | `Contracts`, `ContractChanges` |
| Mã nguồn | `ContractController.Renew`, `Terms`; `ContractService.RenewAsync`, `ChangeTermsAsync`, `SetNewRent`; `Contract.RentPriceFor` |
| Kiểm thử | TC-060..061, TC-160..163 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow (gia hạn)**
1. Trang hợp đồng bấm **Gia hạn**.
2. Nhập ngày kết thúc mới; giá thuê mới (bỏ trống nếu giữ); ngày giá mới có hiệu lực (bỏ trống thì lấy ngày liền sau thời hạn cũ, hoặc hôm nay nếu thời hạn cũ đã qua); ghi chú.
3. Bấm **Gia hạn**. "Đã gia hạn hợp đồng. Tiền cọc và tạm ứng giữ nguyên."

**Alternative flow**
- A1. Đổi điều khoản giữa hạn: bấm **Đổi giá, mức cọc**, nhập giá mới và/hoặc mức cọc mới, ngày hiệu lực, nội dung thỏa thuận (bắt buộc), **Lưu thay đổi**.
- Giá mới chỉ tính từ tháng đầu tiên bắt đầu vào hoặc sau ngày hiệu lực; tháng đang dở giữ giá cũ.

**Exception flow**
- "Ngày kết thúc mới phải sau ngày kết thúc hiện tại (…)"; "Ngày kết thúc mới phải sau ngày bắt đầu hợp đồng".
- "Chưa có gì thay đổi so với hợp đồng hiện tại"; "Ghi lý do hoặc nội dung hai bên thỏa thuận".

**Business rules:** BR21, BR22, BR23.

## UC07. Lập biên bản nhận phòng, trả phòng

| Mục | Nội dung |
|---|---|
| Mục tiêu | Ghi tình trạng phòng và từng món đồ khi nhận và khi trả, tính tiền đền |
| Trigger | Khách nhận phòng; khách trả phòng |
| Precondition | Hợp đồng hiệu lực; phòng đã khai báo đồ đạc (có thể thêm món ngay trong biên bản) |
| Postcondition | Một biên bản mỗi loại (`IX_Handovers_ContractId_Type`). Biên bản nhận phòng cập nhật tình trạng hiện tại của món đồ. Biên bản trả phòng có tổng tiền đền, được trừ khi trả phòng (UC15) |
| Dữ liệu | `Handovers`, `HandoverItems`, `RoomAssets` |
| Mã nguồn | `ContractController.Handover`, `HandoverPrint`; `HandoverService.PrepareAsync`, `SaveAsync`; `HandoverPdfGenerator` |
| Kiểm thử | TC-065..068, TC-147..148, TC-151, TC-183 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Trang hợp đồng, mục **Biên bản bàn giao**, bấm **Lập biên bản** ở dòng Nhận phòng hoặc Trả phòng.
2. Hệ thống điền sẵn ngày, chỉ số điện nước gần nhất, danh sách đồ đang có (biên bản trả phòng hiện thêm tình trạng lúc nhận).
3. Với mỗi món: chọn tình trạng; món hỏng hoặc mất thì nhập số cái, (trả phòng) đánh dấu do khách và tiền đền.
4. Bấm **Lưu biên bản**. Có thể **In biên bản** ra PDF.

**Alternative flow**
- A1. Món chưa có trong danh sách: **Thêm món chưa có**, quay lại biên bản.
- A2. Sửa biên bản đã lưu: bấm **Sửa**; lưu lại thay toàn bộ dòng, không nhân đôi.

**Exception flow**
- "Ngày lập biên bản không được ở tương lai".
- "…: số cái hỏng hoặc mất phải từ 1 đến …"; "…: tiền đền không hợp lệ".
- "Hợp đồng đã kết thúc, không sửa biên bản được nữa".

**Business rules:** BR26, BR45.

## UC08. Ghi chỉ số điện nước định kỳ

| Mục | Nội dung |
|---|---|
| Mục tiêu | Có chỉ số kỳ này của các phòng đang thuê |
| Trigger | Cuối kỳ (tháng) |
| Precondition | Có hợp đồng hiệu lực |
| Postcondition | Mỗi hợp đồng có tối đa một lần ghi mỗi kỳ; `RecordedAt` là ngày chốt |
| Dữ liệu | `MeterReadings`; đọc đơn giá ở `ServiceTypes`, `ServicePrices` để hiện số tiền dự tính |
| Mã nguồn | `MeterReadingController.Index` (GET, POST); `MeterReadingService.PrepareBatchFormAsync`, `SaveBatchAsync`; `MeterReadingRepository.GetLatestBeforeAsync` |
| Kiểm thử | TC-085, TC-143, TC-159, TC-174..175 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Mở **Điện nước**; mặc định là tháng hiện tại, chuyển bằng **Tháng trước**, **Tháng sau**.
2. Mỗi phòng đang thuê hiện số cũ (nối từ lần ghi gần nhất của phòng, kể cả của khách trước). Nhập số điện mới, và số nước mới nếu nước tính theo đồng hồ; trang tự tính số dùng và nhắc khi dùng gấp đôi tháng trước.
3. Bấm **Lưu chỉ số**. Phòng nào chưa nhập thì bỏ qua, ghi sau được.

**Alternative flow**
- A1. Lần ghi đầu tiên của phòng: nhập cả số cũ.
- A2. Ghi bù tháng đã qua: chọn tháng đó; số cũ lấy từ lần ghi trước tháng đó.
- A3. Nước tính theo người vào ngày ghi (CR-09): trang không có cột nước; số nước mới được lưu bằng số nước cũ của phòng.

**Exception flow**
- "Phòng …: Số điện mới (…) không được nhỏ hơn số cũ (…)" (tương tự với nước). Dòng lỗi không được lưu.
- Phòng đã ghi kỳ này: hiện số đã ghi và nút **Sửa** (UC09) thay cho ô nhập.

**Business rules:** BR14, BR31, BR32, BR33, BR34 (một phần); CR-09.

## UC09. Sửa chỉ số ghi sai

| Mục | Nội dung |
|---|---|
| Mục tiêu | Sửa số đọc nhầm mà vẫn giữ được dấu vết |
| Trigger | Phát hiện số sai |
| Precondition | Là lần ghi gần nhất của phòng; kỳ đó chưa có hóa đơn hiệu lực |
| Postcondition | Chỉ số mới; dòng `MeterReadingAdjustments` lưu 4 số trước khi sửa và lý do |
| Dữ liệu | `MeterReadings`, `MeterReadingAdjustments`, đọc `Invoices` |
| Mã nguồn | `MeterReadingController.Edit`; `MeterReadingService.PrepareAdjustAsync`, `AdjustAsync`, `CheckAdjustAsync` |
| Kiểm thử | TC-140..142, TC-144..145, TC-176..177 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Bấm **Sửa** trên dòng đã ghi (trang Điện nước hoặc trang phòng).
2. Nhập số mới đúng; số cũ chỉ sửa được ở lần ghi đầu tiên của phòng. Nhập lý do. Lần ghi có nước tính theo người thì chỉ sửa được số điện.
3. Bấm **Lưu chỉ số đã sửa**. Trang phòng hiện "Đã sửa … lần" kèm lý do gần nhất.

**Exception flow**
- Trang hiện cảnh báo, không có form: "Chỉ sửa được lần ghi gần nhất của phòng (…), vì số cũ của kỳ sau nối từ kỳ này"; hoặc "Đã lập hóa đơn … theo chỉ số này. Hủy hóa đơn đó trước rồi sửa". Gửi thẳng lệnh sửa cũng bị chặn.
- "Số điện mới không được nhỏ hơn số cũ (…)"; "Ghi lý do sửa"; "Chưa có số nào thay đổi".

**Business rules:** BR33, BR35.

## UC10. Quản lý dịch vụ, đơn giá và đăng ký cho hợp đồng

| Mục | Nội dung |
|---|---|
| Mục tiêu | Khai báo khoản thu ngoài tiền phòng, giá theo thời gian, hợp đồng nào dùng |
| Trigger | Mở thêm dịch vụ (gửi xe, internet…), đổi giá điện, khách đăng ký dịch vụ |
| Precondition | Đã đăng nhập; đăng ký cần hợp đồng hiệu lực |
| Postcondition | Dịch vụ, mức giá, đăng ký có ngày bắt đầu; hóa đơn lập sau dùng đúng giá theo ngày chốt chỉ số |
| Dữ liệu | `ServiceTypes`, `ServicePrices`, `ServiceRegistrations` |
| Mã nguồn | `ServiceController` (Index, Create, Edit, Save, Details, AddPrice, DeletePrice, Register, Stop, Restart, Delete); `ContractController.AddService`, `EndService`; `ServiceTypeService` |
| Kiểm thử | TC-027..028, TC-078, TC-111..120, TC-123, TC-127..133, TC-158, TC-173, TC-184, TC-186 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow (thêm dịch vụ)**
1. **Dịch vụ → Thêm dịch vụ**. Nhập tên, chọn cách tính (theo phòng, theo số người ở, theo số lượng), đơn vị, đơn giá, ngày áp dụng, có tự thêm vào hợp đồng mới không.
2. Bấm **Thêm dịch vụ**.

**Alternative flow**
- A1. Đổi giá: trang dịch vụ, mục **Đổi giá**, nhập đơn giá mới, ngày áp dụng (mặc định ngày 1 tháng sau), ghi chú, **Ghi đơn giá mới**. Mức chưa tới ngày áp dụng hiện nhãn "Sắp áp dụng" và xóa được.
- A1b. Đổi cách tính nước (CR-09): trang **Nước**, mục **Đổi giá**, chọn **Theo số người ở** hoặc **Theo số trên đồng hồ**, nhập đơn giá và ngày áp dụng. Lần ghi chỉ số từ ngày đó tính theo cách mới; hóa đơn đã lập không đổi.
- A2. Đăng ký cho hợp đồng: ở trang hợp đồng mục **Dịch vụ** (hoặc ở trang dịch vụ mục **Thêm cho hợp đồng**), chọn dịch vụ, số lượng nếu tính theo số lượng, ngày bắt đầu, **Thêm dịch vụ**.
- A3. Thôi dùng: mở **Thôi dùng**, chọn ngày dùng đến hết, bấm nút thôi dùng.
- A4. Ngừng dịch vụ cho mọi hợp đồng: **Ngừng dịch vụ**; mọi đăng ký kết thúc hôm nay. **Dùng lại** để mở lại.
- A5. Xóa dịch vụ nhập nhầm chưa ai dùng: **Xóa dịch vụ**.

**Exception flow**
- "Đã có dịch vụ tên …"; "Nhập đơn giá"; "Chọn cách tính theo phòng, theo người hoặc theo số lượng".
- "Đã có đơn giá áp dụng từ …. Xóa mức đó trước nếu nhập nhầm"; "Mức giá này đã áp dụng nên không xóa được. Muốn đổi thì thêm mức giá mới"; "Dịch vụ phải có ít nhất một mức giá".
- "Dịch vụ đã có hợp đồng dùng nên không đổi cách tính được…"; "…không xóa được, chỉ ngừng"; "Điện, nước luôn được tính tiền nên không ngừng được. Nước muốn tính theo người thì đổi ở mục Đổi giá"; "Không xóa được điện, nước".
- "Hợp đồng đã dùng …. Muốn đổi số lượng thì ngừng rồi đăng ký lại"; "Dịch vụ … đã ngừng"; "Số lượng phải từ 1 trở lên".

**Business rules:** BR14, BR29, BR30, BR31; CR-09.

## UC11. Lập hóa đơn định kỳ

| Mục | Nội dung |
|---|---|
| Mục tiêu | Lập cùng lúc hóa đơn của mọi phòng đủ điều kiện trong kỳ |
| Actor phụ | Hệ thống (tính tiền, trừ tạm ứng) |
| Trigger | Đã ghi chỉ số cuối kỳ |
| Precondition | Hợp đồng hiệu lực có chỉ số kỳ đó và chưa có hóa đơn kỳ đó |
| Postcondition | Mỗi hợp đồng một hóa đơn chưa thu, hạn 10 ngày; dòng chi tiết chép đơn giá; tạm ứng đã trừ ghi vào sổ; sửa chữa khách chịu được gắn vào hóa đơn |
| Dữ liệu | `Invoices`, `InvoiceDetails`, `HeldMoneyEntries`; đọc `Contracts`, `MeterReadings`, `ServiceTypes`, `ServicePrices`, `ServiceRegistrations`, `ContractOccupants`, `Repairs` |
| Mã nguồn | `InvoiceController.Preview`, `Confirm`; `InvoiceService.PreparePreviewAsync`, `CalculateInvoiceAmounts`, `ConfirmBatchAsync` |
| Kiểm thử | TC-086, TC-088..089, TC-121..122, TC-124, TC-137, TC-178..179, TC-182 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. **Hóa đơn → Lập hóa đơn** (hoặc nút **Lập … hóa đơn** trên sổ tháng).
2. Màn hình xem trước mỗi phòng: tiền phòng theo giá của tháng, điện (số dùng × đơn giá ngày chốt), nước (số dùng × đơn giá, hoặc số người ở × đơn giá nếu nước tính theo người, CR-09), từng dịch vụ (kèm số người hoặc số lượng), sửa chữa khách chịu, nợ các kỳ trước (chỉ để biết), cộng.
3. Nhập **Phí khác**, **Giảm trừ** kèm ghi chú nếu cần.
4. Bấm **Lập … hóa đơn**. Hệ thống tính lại toàn bộ ở máy chủ, lưu từng hóa đơn trong một giao dịch, sinh mã `HD{yyyyMM}-{phòng}-{số}`.

**Alternative flow**
- A1. Khách đã báo không gia hạn: trừ tạm ứng vào tiền phòng, tối đa bằng tiền phòng kỳ đó.
- A2. Phòng chưa có chỉ số: màn hình báo "Chưa có chỉ số nên chưa lập được: …" kèm liên kết **Ghi điện nước**; phòng đó không được lập.
- A3. Phòng đã có hóa đơn kỳ đó: bỏ qua.

**Exception flow**
- "Phòng …: Không tìm thấy hợp đồng" (hợp đồng bị thay đổi giữa lúc xem và lúc lập).
- Không chặn phí khác, giảm trừ là số âm, hoặc giảm trừ lớn hơn tổng (xem TD-04, tài liệu 13).

**Business rules:** BR14, BR19, BR23, BR30, BR31, BR36, BR37, BR40, BR41, BR58. Chưa có: BR38, BR39, BR42.

## UC12. Hủy hóa đơn

| Mục | Nội dung |
|---|---|
| Mục tiêu | Bỏ hóa đơn lập nhầm để lập lại |
| Trigger | Phát hiện hóa đơn sai, hoặc cần sửa chỉ số của kỳ đã lập |
| Precondition | Hóa đơn chưa thu đồng nào (nếu đã thu: hủy các khoản thu trước, UC14) |
| Postcondition | `Status = 3`; tạm ứng đã trừ được trả lại sổ; lập lại được hóa đơn cùng kỳ; hóa đơn hủy không còn ô thu tiền, không có QR, PDF ghi đã hủy |
| Dữ liệu | `Invoices`, `HeldMoneyEntries` |
| Mã nguồn | `InvoiceController.Cancel`; `InvoiceService.CancelAsync` |
| Kiểm thử | TC-105..109, TC-139 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Trang hóa đơn, mở **Hủy**, bấm **Hủy hóa đơn**, xác nhận trong hộp hỏi lại.
2. "Đã hủy hóa đơn. Bạn có thể tạo lại hóa đơn cho kỳ này nếu cần."

**Exception flow**
- "Không thể hủy hóa đơn đã có thanh toán."; "Hóa đơn này đã được hủy trước đó".

**Business rules:** BR43 (chưa bắt lý do), BR44.

## UC13. Ghi nhận thanh toán

| Mục | Nội dung |
|---|---|
| Mục tiêu | Ghi tiền khách trả cho một hóa đơn |
| Trigger | Khách trả tiền mặt, hoặc chủ trọ thấy tiền chuyển khoản về tài khoản |
| Precondition | Hóa đơn chưa hủy, còn nợ; với chuyển khoản: chủ trọ đã tự kiểm tra tiền về trên ứng dụng ngân hàng |
| Postcondition | Dòng `Payments`; `PaidAmount` tăng; trạng thái Thu một phần hoặc Đã thu đủ |
| Dữ liệu | `Payments`, `Invoices` |
| Mã nguồn | `PaymentController.Create`; `PaymentService.RecordPaymentAsync`; `InvoiceController.QrImage`, `VietQrHelper` |
| Kiểm thử | TC-087, TC-093..094, TC-096..101, TC-165 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Trang hóa đơn (từ Hóa đơn, Công nợ hoặc Tổng quan). Gửi khách PDF (**Xuất PDF**) hoặc ảnh QR (**Tải ảnh QR**); QR có sẵn số tiền còn thiếu và mã hóa đơn.
2. Mục **Thu tiền**: chọn **Tiền mặt** hoặc **Chuyển khoản**; số tiền nhận (mặc định số còn thiếu); ngày nhận; với chuyển khoản nhập **Mã giao dịch ngân hàng**; ghi chú.
3. Bấm **Ghi nhận đã thu**. "Đã ghi nhận thu tiền mặt …đ." hoặc "Đã ghi nhận chuyển khoản …đ."

**Alternative flow**
- A1. Thu nhiều lần cho một hóa đơn: lặp lại; mỗi lần một dòng trong **Các lần thu**.
- A2. Một lần chuyển trả nhiều kỳ: hiện phải ghi riêng từng hóa đơn, và mã giao dịch chỉ dùng được cho một khoản (giới hạn, Đợt 4).

**Exception flow**
- "Số tiền thanh toán phải lớn hơn 0"; "Số tiền vượt quá số còn thiếu (…đ)"; "Ngày nhận tiền không được ở tương lai".
- "Hóa đơn này đã hủy, không thể thu tiền".
- "Chuyển khoản phải có mã giao dịch, xem trong ứng dụng ngân hàng"; "Mã giao dịch … đã được ghi trước đó"; "Chọn tiền mặt hoặc chuyển khoản".

**Business rules:** BR47, BR49, BR50, BR51. Chưa có: BR48.

## UC14. Hủy khoản thu ghi nhầm

| Mục | Nội dung |
|---|---|
| Mục tiêu | Sửa sai khi ghi nhận thanh toán nhầm, giữ dấu vết |
| Trigger | Ghi sai số tiền, sai hóa đơn, sai hình thức |
| Precondition | Khoản thu chưa hủy |
| Postcondition | `CancelledAt`, `CancelReason` được ghi; hóa đơn tính lại số đã thu và trạng thái; mã giao dịch của khoản đã hủy được dùng lại |
| Dữ liệu | `Payments`, `Invoices` |
| Mã nguồn | `PaymentController.Cancel`; `PaymentService.CancelAsync` |
| Kiểm thử | TC-102..103 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Trang hóa đơn, bảng **Các lần thu**, mở **Hủy** trên dòng cần hủy, nhập lý do, bấm **Hủy khoản thu**.
2. Dòng bị gạch; số còn phải thu tính lại.

**Exception flow**
- "Nhập lý do hủy"; "Khoản thu này đã hủy trước đó".

**Business rules:** BR44, BR52.

## UC15. Xác nhận không gia hạn và trả phòng

| Mục | Nội dung |
|---|---|
| Mục tiêu | Chuẩn bị cho khách rời đi và kết thúc hợp đồng |
| Actor phụ | Hệ thống (trừ tạm ứng, tính tiền hoàn) |
| Trigger | Khách báo không gia hạn; khách dọn đi |
| Precondition | Hợp đồng hiệu lực |
| Postcondition | Không gia hạn: `RenewalStatus = 2`, từ hóa đơn kế tiếp trừ tạm ứng. Trả phòng: `Status = 1`, `ActualEndDate`, `CompensationAmount`, `RefundAmount`; dòng tất toán trong sổ; phòng Trống |
| Dữ liệu | `Contracts`, `HeldMoneyEntries`, `Handovers`, `Invoices` (đọc), `Rooms` |
| Mã nguồn | `ContractController.ConfirmNotRenewing`, `Terminate`; `ContractService.ConfirmNotRenewingAsync`, `TerminateAsync` |
| Kiểm thử | TC-110, TC-134..136, TC-149..150 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. Trang hợp đồng bấm **Khách không gia hạn**, xác nhận. "Đã ghi khách không gia hạn. Từ hóa đơn kế tiếp, tạm ứng được trừ vào tiền phòng."
2. Các kỳ sau, hóa đơn trừ tạm ứng (UC11).
3. Khi khách dọn đi: lập biên bản trả phòng (UC07).
4. Xem mục **Nếu trả phòng hôm nay**: cọc, tạm ứng còn giữ, nợ, tiền đền, số hoàn dự tính.
5. Bấm **Trả phòng**, xác nhận. "Đã trả phòng. Trả lại khách …đ." (hoặc "Khách phải trả thêm …đ vì nợ và tiền đền nhiều hơn cọc và tạm ứng."), kèm số tiền đền đã trừ.

**Alternative flow**
- A1. Hợp đồng quá hạn mà chưa gia hạn: Tổng quan nhắc "làm trả phòng" (kiểm thử L6).
- A2. Đổi ý gia hạn sau khi đã báo không gia hạn: Gia hạn (UC06) đưa `RenewalStatus` về 0.

**Exception flow**
- "Hợp đồng này đã được xác nhận không gia hạn trước đó"; "Hợp đồng đã kết thúc".

**Giới hạn hiện tại:** không chốt chỉ số và không lập hóa đơn cuối (BR25); luôn hoàn đủ cọc kể cả trả trước hạn không báo (BR24 chưa áp dụng); hóa đơn nợ đã được trừ vào tiền hoàn vẫn ở trạng thái chưa thu và vẫn hiện trong Công nợ với ghi chú "(đã trả phòng)" (BR27, lỗi L3). Thuộc Đợt 5.

**Business rules:** BR06, BR19, BR26; chưa có BR24, BR25, BR27.

## UC16. Ghi và xử lý sửa chữa

| Mục | Nội dung |
|---|---|
| Mục tiêu | Theo dõi việc sửa chữa, lắp thêm đồ và chi phí |
| Trigger | Khách báo hỏng, chủ trọ phát hiện, hoặc muốn lắp thêm đồ |
| Precondition | Phòng tồn tại |
| Postcondition | Việc ở một trong bốn tình trạng; làm xong thì món đồ về Tốt hoặc món mới vào danh sách đồ; khách chịu thì chi phí vào hóa đơn kế tiếp đúng một lần |
| Dữ liệu | `Repairs`, `RoomAssets`, `InvoiceDetails` |
| Mã nguồn | `RepairController` (Index, Details, Create, Assign, Result, Cancel); `RepairService` |
| Kiểm thử | TC-069..075, TC-138, TC-154 ([tài liệu 12](12_Testing_Documentation.md)) |

**Main flow**
1. **Sửa chữa → Ghi sửa chữa** (hoặc từ trang phòng, **Ghi sửa** trên món đồ). Chọn phòng, việc (sửa chữa hay lắp thêm), món đồ, việc cần làm, ai báo, ngày báo; có thể ghi luôn thợ, ngày hẹn, chi phí dự kiến. **Lưu**.
2. Trang việc: **Lưu lịch hẹn** với thợ (tình trạng Đang làm).
3. Làm xong: nhập ngày xong, chi phí thực tế, ai chịu tiền, đã làm gì; bấm **Đã làm xong**.

**Alternative flow**
- A1. Việc đã làm xong rồi mới ghi: ở form Ghi sửa chữa đánh dấu **Đã làm xong, ghi luôn kết quả** rồi nhập kết quả ngay.
- A2. Lắp thêm: nhập tên đồ, số lượng, tiền đền; làm xong thì món đồ tự vào danh sách đồ của phòng.
- A3. Không làm nữa: mở **Hủy việc này**, nhập lý do, **Hủy việc**.

**Exception flow**
- "Ngày báo không được ở tương lai"; "Ghi tên món đồ lắp thêm"; "Món đồ không thuộc phòng này".
- "Nhập tên thợ, ngày hẹn hoặc chi phí dự kiến"; "Việc này đã xong hoặc đã hủy".
- "Nhập ngày làm xong"; "Ngày làm xong không được ở tương lai"; "Ngày làm xong không được trước ngày báo"; "Chọn ai chịu tiền sửa chữa"; "Phòng đang trống nên không có khách để tính tiền. Chọn chủ trọ chịu".
- "Chi phí này đã tính vào hóa đơn của khách. Muốn sửa thì hủy hóa đơn đó trước".
- "Chỉ hủy được việc chưa làm xong"; "Nhập lý do hủy".

**Business rules:** BR58 (phần khách chịu). Chủ trọ chịu chưa sinh phiếu chi (phân hệ 7, GĐ2).
