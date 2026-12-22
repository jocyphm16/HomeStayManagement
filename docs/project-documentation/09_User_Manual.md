# 09. Hướng dẫn sử dụng website

| Mục | Nội dung |
|---|---|
| Mục đích | Hướng dẫn chủ nhà trọ dùng từng chức năng đang có của website |
| Đối tượng đọc | Chủ nhà trọ, người không cần biết lập trình |
| Phạm vi | Các chức năng đã có ở phiên bản ngày 22/12/2026. Chức năng chưa có được ghi rõ ở cuối tài liệu |
| Phiên bản tài liệu | 1.2 (cập nhật theo CR-11: giao diện mới) |
| Ngày cập nhật | 22/12/2026 |
| Căn cứ | Tên nút, tên ô, thông báo được đối chiếu với các tệp giao diện trong `Views/`. Ảnh chụp từ website chạy thật với **dữ liệu thử** (tên, số CCCD, số điện thoại đều là giả), khổ 1280 px, riêng hai ảnh cuối khổ điện thoại 390 px |

Tài liệu liên quan: [05. Use Case](05_Use_Case_Specification.md) (các trường hợp lỗi đầy đủ), [10. Bảo trì](10_Maintenance_Guide.md) mục 10.5 (xử lý khi nhập sai).

## Mục lục

- [9.1. Hướng dẫn chung](#91-hướng-dẫn-chung)
- [9.2. Hướng dẫn theo từng phân hệ](#92-hướng-dẫn-theo-từng-phân-hệ)
  - [Tài khoản](#tài-khoản) · [Cấu hình](#cấu-hình) · [Phòng](#phòng) · [Đồ đạc trong phòng](#đồ-đạc-trong-phòng) · [Khách thuê](#khách-thuê) · [Hợp đồng](#hợp-đồng) · [Điện nước](#điện-nước) · [Dịch vụ](#dịch-vụ) · [Hóa đơn và thu tiền](#hóa-đơn-và-thu-tiền) · [Công nợ](#công-nợ) · [Sửa chữa](#sửa-chữa)
- [9.3. Hướng dẫn theo tình huống](#93-hướng-dẫn-theo-tình-huống-thực-tế)
- [9.4. Danh sách ảnh màn hình](#94-danh-sách-ảnh-màn-hình)

## 9.1. Hướng dẫn chung

### Truy cập và đăng nhập

1. Mở địa chỉ website do người cài đặt cung cấp. Trên máy cá nhân thường là `http://localhost:5082`. Nếu website đặt ở dịch vụ miễn phí, lần mở đầu tiên sau một thời gian không dùng có thể phải chờ khoảng 1 phút.
2. Nhập **Tên đăng nhập**, **Mật khẩu**, bấm **Đăng nhập**. Tên đăng nhập không phân biệt chữ hoa, chữ thường.

![Trang đăng nhập](assets/screenshots/01-dang-nhap.png)

- Lần đầu đăng nhập, website bắt **đổi mật khẩu** rồi hiện **mã khôi phục**. Ghi mã ra giấy, cất ở nơi riêng. Mã này dùng khi quên mật khẩu và chỉ hiện một lần.
- Nhập sai mật khẩu 5 lần liên tiếp thì bị tạm khóa 15 phút. Muốn vào ngay, bấm **Quên mật khẩu** và dùng mã khôi phục.

### Đăng xuất

Bấm **Đăng xuất** ở góc phải thanh trên cùng (trên điện thoại: mở **Mục khác** ở thanh dưới). Phiên đăng nhập tự hết sau 8 giờ.

### Giao diện

- **Menu bên trái** (máy tính) chia nhóm: Tổng quan; **Cho thuê** (Phòng, Khách thuê, Hợp đồng, Sửa chữa); **Thu tiền hằng tháng** (Điện nước, Hóa đơn, Công nợ); **Thiết lập** (Dịch vụ, Cấu hình, Tài khoản). Trên điện thoại, **thanh dưới** có Tổng quan, Điện nước, Hóa đơn; các mục còn lại nằm trong **Mục khác**.
- **Thanh trên cùng** hiện ngày hôm nay, tên tài khoản (bấm để mở trang Tài khoản) và nút Đăng xuất.
- **Đường dẫn** phía trên tiêu đề (ví dụ "Hợp đồng / Phòng P101") bấm được để quay lại trang trước.
- **Nút chính** màu xanh đậm là việc nên làm tiếp. Việc có thể gây mất dữ liệu (hủy, xóa, trả phòng) luôn có **hộp hỏi lại**; bấm nút trong hộp mới thực hiện.
- Một số việc ít dùng được thu gọn dưới chữ có thể bấm mở, ví dụ **Hủy**, **Thôi dùng**.

### Tổng quan

![Tổng quan](assets/screenshots/02-tong-quan.png)

Trang đầu tiên sau khi đăng nhập:

- **Đầu trang** ghi kỳ thu tiền đang xem và hai nút **Ghi chỉ số**, **Lập hóa đơn** cho tháng đó.
- **Dãy phòng**: mỗi thẻ là một phòng, đầu thẻ là biển số phòng. Góc biển có nhãn **Quá hạn** (đỏ, thẻ có viền đỏ) hoặc **Sắp hết hạn** (vàng). Trong thẻ có tên khách, tình trạng tiền tháng, hạn hợp đồng và một nút làm việc kế tiếp (**Thu tiền**, **Lập hóa đơn**, **Lập hợp đồng**, **Xem hóa đơn**). Bên phải tiêu đề Dãy phòng ghi số phòng đang thuê, phòng trống.
- **Cần làm**: danh sách việc cần xử lý, việc gấp đứng trước.
- **Tiền tháng …**: đã thu so với đã lập hóa đơn của tháng; **Tổng công nợ** gồm cả các tháng trước. Lưu ý: "Đã thu" ở đây là số đã thu **của các hóa đơn tháng này**, không phải toàn bộ tiền nhận được trong tháng (xem lịch sử thu tiền ở trang Hóa đơn).
- **Thời hạn hợp đồng**: thanh thời gian của từng hợp đồng, vạch đứng là hôm nay. Thanh vàng là hợp đồng hết hạn trong 30 ngày tới, phần đỏ là thời gian đã quá hạn.

### Tìm kiếm, lọc, trạng thái

- Trang **Phòng**, **Khách thuê**, **Hợp đồng** có **thẻ lọc** (ví dụ Đang hiệu lực, Sắp hết và quá hạn, Đã kết thúc). Trang có ô tìm kiếm thì gõ vào là bảng lọc ngay theo tên, số điện thoại, mã phòng.
- **Nhãn trạng thái**: nền đỏ là trễ, quá hạn, sai; nền vàng là sắp đến hạn; viền đen là trạng thái bình thường (Đã thu đủ, Đang hiệu lực). Dòng đã hủy bị gạch ngang.
- **Thông báo** sau mỗi thao tác hiện ở đầu trang: màu xanh là thành công, màu đỏ là lỗi kèm cách sửa.

## 9.2. Hướng dẫn theo từng phân hệ

Mỗi chức năng ghi: mục đích, điều kiện, cách mở, các bước, ý nghĩa các ô (dấu * là bắt buộc), kết quả, lỗi thường gặp, lưu ý. Đối tượng sử dụng của mọi chức năng là chủ nhà trọ.

### Tài khoản

#### Đổi thông tin, đổi mật khẩu, tạo mã khôi phục

- **Mục đích:** giữ tài khoản an toàn.
- **Cách mở:** menu **Tài khoản**.

![Tài khoản](assets/screenshots/31-tai-khoan.png)

| Việc | Các bước | Ô nhập |
|---|---|---|
| Đổi họ tên, tên đăng nhập | Sửa, bấm **Lưu** | Họ tên*; Tên đăng nhập* (3–50 ký tự, chữ không dấu, số và `. _ @ -`) |
| Đổi mật khẩu | Bấm **Đổi mật khẩu**, nhập mật khẩu hiện tại, mật khẩu mới, nhập lại; bấm **Đổi mật khẩu** | Mật khẩu mới* ít nhất 8 ký tự, khác mật khẩu cũ |
| Tạo mã khôi phục mới | Nhập mật khẩu hiện tại, bấm **Tạo mã khôi phục mới** | Mã cũ hết hiệu lực |

- **Kết quả:** đổi mật khẩu xong, các máy khác đang đăng nhập bị đăng xuất, và website hiện mã khôi phục mới. Bấm **Tôi đã ghi lại mã** sau khi đã chép.

![Đổi mật khẩu](assets/screenshots/32-doi-mat-khau.png)

#### Quên mật khẩu

1. Ở trang đăng nhập bấm **Quên mật khẩu**.
2. Nhập **Tên đăng nhập**, **Mã khôi phục** (gõ thường hay có khoảng trắng đều được), mật khẩu mới hai lần.
3. Bấm **Đặt lại mật khẩu**. Website đăng nhập luôn và cấp mã khôi phục mới.

![Quên mật khẩu](assets/screenshots/33-quen-mat-khau.png)

- **Lỗi thường gặp:** "Tên đăng nhập hoặc mã khôi phục không đúng".
- **Mất cả mật khẩu lẫn mã khôi phục:** không tự làm được trên website, nhờ người quản trị máy chủ (tài liệu 10).

### Cấu hình

- **Mục đích:** thông tin in trên hợp đồng, phiếu tính tiền và tài khoản nhận tiền cho mã QR.
- **Cách mở:** menu **Cấu hình**. Đơn giá điện, nước, dịch vụ **không** nằm ở đây mà ở trang **Dịch vụ**.

![Cấu hình](assets/screenshots/30-cau-hinh.png)

| Ô | Ý nghĩa | Kiểm tra |
|---|---|---|
| Tên cơ sở* | Tên nhà trọ | Tối đa 100 ký tự |
| Địa chỉ cơ sở, Tên chủ trọ | In trên hợp đồng, biên bản | |
| Số điện thoại | Của chủ trọ | Bắt đầu bằng 0, 10 hoặc 11 số |
| Ngân hàng, Số tài khoản, Tên chủ tài khoản | Dùng tạo mã QR chuyển khoản | Phải điền đủ cả ba hoặc để trống cả ba; số tài khoản chỉ gồm chữ và số |

Bấm **Lưu cấu hình**. Lỗi thường gặp: "Tài khoản nhận tiền cần đủ ngân hàng, số tài khoản và tên chủ tài khoản".

### Phòng

![Danh sách phòng](assets/screenshots/03-phong.png)

#### Thêm, sửa phòng

- **Cách mở:** **Phòng → Thêm phòng**; sửa: mở phòng, bấm **Sửa phòng**.

![Thêm phòng](assets/screenshots/05-phong-them.png)

| Ô | Ý nghĩa | Kiểm tra |
|---|---|---|
| Mã phòng* | Ví dụ P101 | Không trùng phòng khác; tối đa 20 ký tự |
| Diện tích (m²)* | | Số dương, có thể có phần lẻ (20,5) |
| Giá thuê niêm yết* | Giá gợi ý khi lập hợp đồng | Lớn hơn 0 |
| Trạng thái | Chỉ chọn được Trống hoặc Đang sửa chữa | "Đang thuê" do hợp đồng tự đặt |

- **Lỗi thường gặp:** "Mã phòng '…' đã tồn tại".

#### Xem phòng

Trang phòng gồm: **Hợp đồng hiện tại**, **Hóa đơn gần đây**, **Đồ đạc, thiết bị**, **Sửa chữa, lắp thêm**, **Chỉ số điện nước** (12 lần ghi gần nhất, kể cả của khách trước), **Lịch sử thuê**.

![Trang phòng](assets/screenshots/04-phong-chi-tiet.png)

#### Ngừng sử dụng, dùng lại, xóa phòng

- Phòng **chưa từng** có hợp đồng: có **Xóa phòng** (dùng khi nhập nhầm).
- Phòng **đã từng** có hợp đồng: chỉ **Ngừng sử dụng**; hợp đồng, hóa đơn cũ vẫn giữ. Bấm **Dùng lại phòng** để mở lại.
- Phòng đang có khách: không ngừng, không xóa được ("Phòng đang có khách, phải làm trả phòng trước").

### Đồ đạc trong phòng

- **Mục đích:** danh sách đồ để đối chiếu khi nhận, trả phòng và khi sửa chữa.
- **Cách mở:** trang phòng, mục **Đồ đạc, thiết bị**, bấm **Thêm đồ**; sửa: bấm **Sửa** trên dòng.

![Thêm đồ](assets/screenshots/29-do-dac.png)

| Ô | Ý nghĩa | Kiểm tra |
|---|---|---|
| Tên món đồ* | Ví dụ Máy lạnh Panasonic | Tối đa 100 ký tự |
| Số lượng | | 1 đến 999 |
| Tình trạng | Tốt, Hỏng, Mất | |
| Tiền đền mỗi cái nếu hỏng, mất | Dùng khi lập biên bản trả phòng | Không âm |
| Có trong phòng từ ngày, Ghi chú | | |

- **Bỏ khỏi phòng:** món đã xuất hiện trong biên bản hoặc sửa chữa thì chỉ ghi ngày bỏ (lịch sử vẫn đọc được); món nhập nhầm chưa dùng ở đâu thì bị xóa hẳn.

### Khách thuê

![Danh sách khách](assets/screenshots/06-khach-thue.png)

#### Thêm, sửa khách

- **Cách mở:** **Khách thuê → Thêm khách**; sửa: mở khách, **Sửa thông tin**.

![Thêm khách](assets/screenshots/07-khach-them.png)

| Ô | Ý nghĩa | Kiểm tra |
|---|---|---|
| Họ và tên* | | Tối đa 100 ký tự |
| Số điện thoại | Bắt buộc với người đứng tên hợp đồng | Bắt đầu bằng 0, 10 hoặc 11 số |
| Số CCCD | Bắt buộc với người đứng tên hợp đồng | 12 số (CMND cũ 9 số) |

- **Trùng số CCCD** với người đã có: website cảnh báo và chưa lưu. Kiểm tra lại; nếu đúng là người khác thì bấm **Vẫn lưu**.
- **Lưu ý:** sửa thông tin khách **không** làm đổi hóa đơn đã lập, nhưng bản in hợp đồng in lại sẽ dùng thông tin mới.

#### Xem khách

Trang khách có **Hóa đơn chưa thu đủ**, **Lịch sử thuê phòng**, **Các lần ở cùng người khác**.

![Trang khách](assets/screenshots/08-khach-chi-tiet.png)

### Hợp đồng

![Danh sách hợp đồng](assets/screenshots/09-hop-dong.png)

Danh sách có ba thẻ: **Đang hiệu lực**, **Sắp hết, quá hạn** (còn từ 30 ngày trở xuống hoặc đã quá hạn), **Đã kết thúc**.

#### Lập hợp đồng

- **Điều kiện:** phòng đang trống; người đứng tên đã có hồ sơ với số điện thoại và CCCD.
- **Cách mở:** **Hợp đồng → Lập hợp đồng**, hoặc nút **Lập hợp đồng** ở trang phòng, trang khách, Tổng quan.

![Lập hợp đồng](assets/screenshots/10-hop-dong-lap.png)

| Ô | Ý nghĩa | Kiểm tra |
|---|---|---|
| Phòng* | Chỉ hiện phòng trống | |
| Người đứng tên hợp đồng* | Chọn hồ sơ khách | Phải có CCCD và điện thoại |
| Ngày bắt đầu* | | |
| Hết hạn | Bỏ trống nếu không thời hạn | Sau ngày bắt đầu |
| Giá thuê mỗi tháng* | Gợi ý theo giá niêm yết | Lớn hơn 0 |
| Tiền cọc thỏa thuận, Tạm ứng thỏa thuận | Điền sẵn 1 tháng và 2 tháng tiền phòng, sửa được | Không âm |

- **Kết quả:** hợp đồng hiệu lực, phòng chuyển sang Đang thuê, các dịch vụ đánh dấu "tự thêm" (mặc định là Dịch vụ chung) được thêm cho hợp đồng. Website nhắc bước tiếp: lập biên bản nhận phòng, ghi tiền cọc và tạm ứng.
- **Lỗi thường gặp:** "Phòng … không còn trống"; "Hồ sơ của … chưa có số CCCD hoặc số điện thoại"; "Ngày hết hạn phải sau ngày bắt đầu".
- **Lưu ý:** lập hợp đồng **chưa** ghi nhận tiền khách đã nộp. Ghi tiền ở bước sau.

#### Trang hợp đồng

![Trang hợp đồng](assets/screenshots/11-hop-dong-chi-tiet.png)

Gồm: thông tin hợp đồng (giá tháng này, giá các tháng sau nếu đã đổi, số người đang ở); **Tiền cọc và tạm ứng**; **Nếu trả phòng hôm nay**; **Khách báo không gia hạn**; **Biên bản bàn giao**; **Dịch vụ**; **Người ở**; **Sổ tiền cọc và tạm ứng**; **Gia hạn và thay đổi**. Các nút: **In hợp đồng**, **Đổi giá, mức cọc**, **Gia hạn**.

#### Ghi tiền cọc, tạm ứng khách nộp

- **Cách mở:** trang hợp đồng, mục **Tiền cọc và tạm ứng** (form chỉ hiện khi còn thiếu so với thỏa thuận).
- **Các ô:** Tiền cọc nhận, Tạm ứng nhận, Hình thức (Tiền mặt hoặc Chuyển khoản), Mã giao dịch ngân hàng (bắt buộc khi chuyển khoản), Ngày nhận (không ở tương lai), Ghi chú. Bấm **Ghi tiền đã nhận**.
- **Lỗi thường gặp:** "Tiền cọc chỉ ghi thêm được tối đa …đ"; "Chuyển khoản phải có mã giao dịch"; "Mã giao dịch … đã được ghi trước đó".
- **Ghi nhầm:** ở **Sổ tiền cọc và tạm ứng**, mở **Hủy** trên dòng đó, nhập lý do, bấm **Hủy khoản này**.

#### Thêm người ở cùng, ghi ngày đi

- **Cách mở:** trang hợp đồng, mục **Người ở**, bấm **Thêm người ở cùng**.

![Thêm người ở cùng](assets/screenshots/14-them-nguoi-o.png)

- Chọn **Người đã có hồ sơ**, hoặc nhập **Họ và tên** (điện thoại, CCCD không bắt buộc); nhập **Ngày đến*** (không trước ngày bắt đầu hợp đồng). Bấm **Thêm người ở cùng**.
- Khi người đó rời đi: bấm **Ghi ngày đi** trên dòng, nhập **Ngày đi**, **Lưu**. Người đó vẫn nằm trong lịch sử.
- **Lưu ý:** số người ở dùng để tính dịch vụ theo người, đếm cả người đứng tên, tính vào ngày ghi chỉ số.

#### Gia hạn

![Gia hạn](assets/screenshots/12-gia-han.png)

- **Ô:** Ngày kết thúc mới* (sau ngày cũ); Giá thuê mới (bỏ trống nếu giữ nguyên); Giá mới có hiệu lực từ (bỏ trống thì từ ngày liền sau hạn cũ); Ghi chú. Bấm **Gia hạn**.
- **Kết quả:** "Đã gia hạn hợp đồng. Tiền cọc và tạm ứng giữ nguyên." Giá mới chỉ tính từ **tháng đầu tiên bắt đầu vào hoặc sau** ngày hiệu lực; tháng đang dở vẫn giá cũ.

#### Đổi giá, mức cọc giữa hạn

![Đổi giá, mức cọc](assets/screenshots/13-doi-dieu-khoan.png)

- **Ô:** Giá thuê mỗi tháng, Giá mới có hiệu lực từ, Mức cọc, **Nội dung thỏa thuận*** (bắt buộc). Bấm **Lưu thay đổi**.
- Mọi lần gia hạn, đổi điều khoản đều ghi ở mục **Gia hạn và thay đổi**. Hóa đơn đã lập không đổi.

#### Biên bản nhận phòng, trả phòng

- **Cách mở:** trang hợp đồng, mục **Biên bản bàn giao**, bấm **Lập biên bản** (hoặc **Sửa**, **In**).

![Biên bản nhận phòng](assets/screenshots/15-bien-ban.png)

1. Kiểm **Ngày lập biên bản**, chỉ số điện (điền sẵn từ lần ghi gần nhất). Chỉ số nước chỉ có khi nước tính theo đồng hồ.
2. Với từng món đồ chọn tình trạng. Món hỏng hoặc mất: nhập số cái hỏng, mất. Biên bản trả phòng: đánh dấu do khách và nhập tiền đền (gợi ý theo tiền đền đã khai báo).
3. Món chưa có trong danh sách: bấm **Thêm món chưa có**.
4. Bấm **Lưu biên bản**; **In biên bản** để có PDF cho hai bên ký.

- **Lưu ý:** biên bản trả phòng hiện cả tình trạng lúc nhận để so sánh. Tổng tiền đền được trừ khi bấm **Trả phòng**. Hợp đồng đã kết thúc thì không sửa biên bản được nữa.

#### Khách không gia hạn, trả phòng

Xem tình huống [Thanh lý hợp đồng và hoàn cọc](#thanh-lý-hợp-đồng-và-hoàn-trả-tiền-cọc) ở mục 9.3.

### Điện nước

#### Ghi chỉ số

- **Mục đích:** có số điện (và số nước nếu nước tính theo đồng hồ) mỗi tháng để lập hóa đơn. Nhà trọ đang tính nước **100.000đ mỗi người**, nên trang chỉ hỏi số điện.
- **Cách mở:** menu **Điện nước**. Chuyển tháng bằng **Tháng trước**, **Tháng sau**.

![Điện nước](assets/screenshots/16-dien-nuoc.png)

1. Mỗi phòng đang thuê hiện **Điện cũ** lấy tự động từ lần ghi trước của phòng, kể cả khi vừa đổi khách.
2. Nhập **Điện mới**. Cột **Dùng** tự tính và nhắc nếu dùng nhiều gấp đôi tháng trước.
3. Bấm **Lưu chỉ số**. Có thể ghi một phần số phòng, phần còn lại ghi sau.

- Nếu đổi nước sang **tính theo đồng hồ** (mục Dịch vụ, Nước), trang hiện thêm **Nước cũ**, **Nước mới** và phải nhập cả số nước.
- **Ngày ghi chỉ số là ngày chốt**: số người ở để tính tiền nước được đếm vào ngày này, gồm người đứng tên hợp đồng và người ở cùng.

- Phòng ghi lần đầu tiên: nhập cả số cũ.
- **Lỗi thường gặp:** "Phòng …: Số điện mới (…) không được nhỏ hơn số cũ (…)".
- Phía dưới trang có **Chỉ số 6 tháng gần đây**; dòng nào đã sửa có ghi "Đã sửa".

#### Sửa chỉ số ghi sai

- **Điều kiện:** là lần ghi gần nhất của phòng, và tháng đó **chưa lập hóa đơn** (đã lập thì hủy hóa đơn trước).
- **Cách mở:** bấm **Sửa** trên dòng đã ghi (trang Điện nước hoặc trang phòng).

![Sửa chỉ số](assets/screenshots/17-sua-chi-so.png)

- Nhập số đúng, **Lý do sửa***, bấm **Lưu chỉ số đã sửa**. Số trước khi sửa được lưu lại và hiện ở mục **Các lần đã sửa**.
- Lần ghi khi nước tính theo người chỉ có số điện để sửa.
- Nếu không đủ điều kiện, trang chỉ hiện lý do, ví dụ "Đã lập hóa đơn tháng … theo chỉ số này. Hủy hóa đơn đó trước rồi sửa".

### Dịch vụ

![Dịch vụ](assets/screenshots/18-dich-vu.png)

- **Mục đích:** khai báo các khoản thu ngoài tiền phòng và đơn giá theo thời gian. Có sẵn Điện (theo đồng hồ, 3.800đ mỗi số), Nước (theo số người ở, 100.000đ mỗi người) và Dịch vụ chung (theo phòng, 150.000đ). Giá có sẵn sửa được.
- Hóa đơn dùng **đơn giá có hiệu lực vào ngày ghi chỉ số**; đổi giá không làm đổi hóa đơn đã lập.

#### Thêm dịch vụ

- **Cách mở:** **Dịch vụ → Thêm dịch vụ**.

![Thêm dịch vụ](assets/screenshots/20-dich-vu-them.png)

| Ô | Ý nghĩa | Kiểm tra |
|---|---|---|
| Tên dịch vụ* | Ví dụ Gửi xe, Internet | Không trùng; tối đa 60 ký tự |
| Cách tính | **Theo phòng** (mỗi tháng một khoản), **Theo số người ở** (nhân số người vào ngày ghi chỉ số, gồm người đứng tên), **Theo số lượng** (nhân số lượng ghi khi thêm cho hợp đồng, ví dụ số xe) | |
| Đơn vị | phòng, người, xe… | Tối đa 20 ký tự |
| Đơn giá*, Áp dụng từ ngày | Giá đầu tiên | Không âm |
| Tự thêm vào hợp đồng mới | Hợp đồng lập sau sẽ tự có dịch vụ này | Hợp đồng đang thuê không tự có |

#### Đổi giá

- **Cách mở:** mở dịch vụ, mục **Đổi giá**.

![Trang dịch vụ](assets/screenshots/19-dich-vu-chi-tiet.png)

- Nhập **Đơn giá mới***, **Áp dụng từ ngày** (mặc định ngày 1 tháng sau), **Ghi chú**; bấm **Ghi đơn giá mới**.
- Mức giá chưa tới ngày áp dụng có nhãn **Sắp áp dụng** và có nút **Xóa**; mức đã áp dụng không xóa được.
- **Lỗi thường gặp:** "Đã có đơn giá áp dụng từ …".

#### Tiền nước: theo người hoặc theo đồng hồ

- **Cách mở:** **Dịch vụ → Nước**, mục **Đổi giá**.

![Trang Nước](assets/screenshots/36-dich-vu-nuoc.png)

- Chọn **Cách tính**: **Theo số người ở** (đơn giá mỗi người mỗi tháng) hoặc **Theo số trên đồng hồ** (đơn giá mỗi số), nhập **Đơn giá mới**, **Áp dụng từ ngày**, bấm **Ghi đơn giá mới**.
- Cách tính mới dùng cho các lần ghi chỉ số từ ngày áp dụng trở đi. Hóa đơn đã lập không đổi.
- Theo số người ở: hóa đơn ghi dòng **Nước** là "2 người × 100.000"; trang Điện nước và biên bản không hỏi số nước.
- Bảng **Đơn giá theo ngày áp dụng** ghi rõ mỗi mức là "mỗi người" hay "mỗi số".

#### Thêm, thôi dùng dịch vụ cho hợp đồng

- Ở trang hợp đồng, mục **Dịch vụ**: chọn dịch vụ, số lượng (nếu tính theo số lượng), **Dùng từ ngày**, bấm **Thêm dịch vụ**. Hoặc ở trang dịch vụ, mục **Thêm cho hợp đồng**.
- Thôi dùng: mở **Thôi dùng**, chọn **Dùng đến hết ngày**, bấm nút thôi dùng.
- Muốn đổi số lượng (ví dụ từ 1 xe lên 2 xe): thôi dùng rồi thêm lại.

#### Ngừng, dùng lại, xóa dịch vụ

- **Ngừng dịch vụ**: mọi hợp đồng thôi dùng từ hôm nay. **Dùng lại**: mở lại, phải thêm lại cho từng hợp đồng.
- **Xóa dịch vụ**: chỉ khi chưa hợp đồng nào dùng. Điện, nước không ngừng, không xóa được.

### Hóa đơn và thu tiền

#### Sổ hóa đơn theo tháng

![Sổ tháng](assets/screenshots/22-hoa-don.png)

Menu **Hóa đơn** mở **Sổ tháng**: thẻ các tháng (tháng còn nợ được tô màu), bảng từng phòng với tiền phòng, điện, nước, dịch vụ, khác, cộng, nợ cũ, đã thu, trạng thái. Bấm **Xem** hoặc **Thu tiền** để mở hóa đơn. **Các lần thu tiền** mở lịch sử thu.

#### Lập hóa đơn tháng

- **Điều kiện:** phòng đã có chỉ số của tháng, chưa có hóa đơn tháng đó.
- **Cách mở:** trang Hóa đơn, nút **Lập hóa đơn** hoặc **Lập … hóa đơn**.

![Lập hóa đơn](assets/screenshots/21-lap-hoa-don.png)

1. Kiểm tra từng phòng: tiền phòng, điện, nước (số người × 100.000 khi tính theo người), dịch vụ (kèm số người hoặc số lượng), sửa chữa khách chịu (nếu có). Dòng "Còn nợ các kỳ trước" chỉ để biết, **không** cộng vào hóa đơn này.
2. Nếu cần, nhập **Phí khác** và **Giảm trừ** kèm ghi chú.
3. Bấm **Lập … hóa đơn**.

- **Kết quả:** mỗi phòng một hóa đơn, hạn thanh toán 10 ngày. Khách đã báo không gia hạn thì tạm ứng được trừ vào tiền phòng.
- Phòng thiếu chỉ số: website báo "Chưa có chỉ số nên chưa lập được: …" kèm liên kết **Ghi điện nước**.
- **Lưu ý quan trọng:** chỉ nhập **số dương** ở Phí khác và Giảm trừ, và giảm trừ không lớn hơn số phải thu. Website hiện chưa chặn số âm hay giảm trừ quá lớn (vấn đề TD-04).
- Tháng đầu, khách vào giữa tháng: website vẫn tính **đủ tháng**. Nếu thỏa thuận tính theo ngày, nhập phần chênh lệch ở **Giảm trừ**.

#### Xem hóa đơn, gửi cho khách

![Hóa đơn](assets/screenshots/23-hoa-don-chi-tiet.png)

- Bảng **Khoản mục** có **Cách tính** (ví dụ `40 số × 3.800`, nước `2 người × 100.000`, gửi xe `2 × 100.000`).
- **Xuất PDF**: phiếu tính tiền để in hoặc gửi. Phiếu ghi rõ là phiếu nội bộ, không phải hóa đơn điện tử.
- **Mã QR**: có sẵn số tiền còn thiếu và mã hóa đơn; bấm **Tải ảnh QR** để gửi khách qua Zalo, tin nhắn. Cần khai báo tài khoản nhận tiền ở Cấu hình.

#### Ghi nhận đã thu

1. Ở trang hóa đơn, mục **Thu tiền**, chọn **Khách trả bằng**: Tiền mặt hoặc Chuyển khoản.
2. Với chuyển khoản: tự mở ứng dụng ngân hàng kiểm tra tiền đã về, chép **Mã giao dịch ngân hàng**.
3. Kiểm **Số tiền nhận** (điền sẵn số còn thiếu, sửa được nếu khách trả một phần), **Ngày nhận**, **Ghi chú**.
4. Bấm **Ghi nhận đã thu**.

- **Lỗi thường gặp:** "Số tiền vượt quá số còn thiếu (…đ)"; "Chuyển khoản phải có mã giao dịch, xem trong ứng dụng ngân hàng"; "Mã giao dịch … đã được ghi trước đó"; "Ngày nhận tiền không được ở tương lai".
- **Ghi nhầm:** ở **Các lần thu**, mở **Hủy**, nhập lý do, bấm **Hủy khoản thu**. Số còn phải thu được tính lại.
- **Giới hạn:** một lần chuyển khoản trả cho nhiều tháng hiện phải ghi từng hóa đơn; mã giao dịch chỉ dùng được một lần, nên với các hóa đơn sau ghi mã kèm hậu tố (ví dụ `FT123-2`) và ghi chú rõ.

#### Hủy hóa đơn

- **Điều kiện:** hóa đơn chưa thu đồng nào. Đã thu thì hủy các khoản thu trước.
- Mở **Hủy**, bấm **Hủy hóa đơn**, xác nhận. Sau đó lập lại hóa đơn tháng đó được.

#### Lịch sử thu tiền

![Tiền thu được](assets/screenshots/24-thu-tien.png)

Trang **Tiền thu được tháng …** (từ nút **Các lần thu tiền**): các khoản thu theo ngày nhận, tách tiền mặt, chuyển khoản.

### Công nợ

![Công nợ](assets/screenshots/25-cong-no.png)

- Mỗi phòng còn nợ một dòng: các tháng còn nợ, trễ nhất bao nhiêu ngày, tổng nợ. Bấm **Thu tiền** để mở hóa đơn.
- Khách đã trả phòng mà còn hóa đơn chưa thu hiện kèm "(đã trả phòng)". Xem lưu ý ở tình huống thanh lý.

### Sửa chữa

![Sổ sửa chữa](assets/screenshots/26-sua-chua.png)

#### Ghi sửa chữa

- **Cách mở:** **Sửa chữa → Ghi sửa chữa**, hoặc **Ghi sửa** trên một món đồ ở trang phòng.

![Ghi sửa chữa](assets/screenshots/28-ghi-sua-chua.png)

| Ô | Ý nghĩa |
|---|---|
| Phòng* | |
| Việc | Sửa chữa hoặc Lắp thêm |
| Món đồ | Món được sửa (sửa chữa) |
| Việc cần làm* | Ví dụ Máy lạnh chảy nước |
| Mô tả thêm, Ai báo, Ngày báo | Ngày báo không ở tương lai |
| Tên đồ lắp thêm, Số lượng, Tiền đền mỗi cái | Khi lắp thêm |
| Thợ, Điện thoại thợ, Ngày hẹn, Chi phí dự kiến | Tùy chọn |
| Đã làm xong, ghi luôn kết quả | Dùng khi ghi lại việc đã làm |

Bấm **Lưu**.

#### Hẹn thợ, ghi kết quả, hủy việc

![Việc sửa chữa](assets/screenshots/27-sua-chua-chi-tiet.png)

- **Lưu lịch hẹn**: nhập thợ, ngày hẹn, chi phí dự kiến.
- **Đã làm xong**: nhập Ngày làm xong, Chi phí thực tế, **Ai chịu tiền** (chủ trọ hoặc khách), Đã làm gì.
  - Khách chịu: chi phí tự cộng vào hóa đơn kế tiếp của phòng, một lần. Phòng đang trống thì không chọn được khách chịu.
  - Sửa xong: món đồ trở lại Tốt. Lắp thêm xong: món mới vào danh sách đồ.
  - Chi phí đã vào hóa đơn thì không sửa kết quả được nữa, trừ khi hủy hóa đơn đó.
- **Hủy việc**: mở **Hủy việc này**, nhập lý do. Chỉ hủy được việc chưa xong.

## 9.3. Hướng dẫn theo tình huống thực tế

### Thêm phòng mới

1. **Phòng → Thêm phòng**: nhập mã, diện tích, giá niêm yết.
2. Mở phòng vừa tạo, **Thêm đồ** cho từng món đồ đạc, kèm tiền đền.

### Tiếp nhận khách thuê

1. **Khách thuê → Thêm khách**: họ tên, điện thoại, CCCD.
2. **Lập hợp đồng** (mục Hợp đồng ở trên). **In hợp đồng**, hai bên ký.
3. Khi khách nộp tiền: **Ghi tiền đã nhận** cho cọc và tạm ứng.
4. **Thêm người ở cùng** nếu có.
5. **Lập biên bản** nhận phòng, in cho hai bên ký.
6. Nếu khách dùng thêm dịch vụ (gửi xe, internet): **Thêm dịch vụ** ở trang hợp đồng.

### Lập hợp đồng

Xem mục [Lập hợp đồng](#lập-hợp-đồng).

### Ghi điện nước

Cuối tháng: **Điện nước**, nhập số điện mới từng phòng, **Lưu chỉ số**. Ghi sai thì **Sửa** trước khi lập hóa đơn. Trước đó, cập nhật người ở cùng (thêm người mới, ghi ngày đi) để tiền nước đếm đúng số người.

### Lập hóa đơn tháng

1. Ghi đủ điện nước của tháng.
2. **Hóa đơn → Lập hóa đơn**, kiểm tra, nhập phí khác hoặc giảm trừ nếu có, bấm lập.
3. Mở từng hóa đơn: **Xuất PDF** hoặc **Tải ảnh QR**, gửi khách.

### Thu tiền

1. Tiền mặt: mở hóa đơn, chọn Tiền mặt, **Ghi nhận đã thu**.
2. Chuyển khoản: kiểm tra ứng dụng ngân hàng, mở hóa đơn, chọn Chuyển khoản, dán mã giao dịch, **Ghi nhận đã thu**.

### Theo dõi công nợ

Xem **Tổng quan** (mục Cần làm, Tổng công nợ) hoặc **Công nợ**. Hóa đơn quá 10 ngày chưa thu đủ có nhãn **Trễ hạn … ngày**.

### Gia hạn hợp đồng

Khi Tổng quan nhắc "Hỏi khách về gia hạn" (còn từ 30 ngày trở xuống): mở hợp đồng, **Gia hạn**, nhập ngày mới, giá mới nếu có.

### Chuyển phòng

**Chưa hỗ trợ** (chức năng 4.3.5 thuộc giai đoạn 2). Cách làm tạm: làm trả phòng ở phòng cũ, lập hợp đồng mới ở phòng mới, ghi lại tiền cọc chuyển sang bằng **Ghi tiền đã nhận** kèm ghi chú.

### Thanh lý hợp đồng và hoàn trả tiền cọc

1. Khi khách báo sẽ không ở tiếp: trang hợp đồng, **Khách không gia hạn**. Từ hóa đơn kế tiếp, tạm ứng được trừ dần vào tiền phòng.
2. Ngày khách dọn đi, **làm theo đúng thứ tự** (website chưa tự làm các bước này):
   1. Ghi **điện nước** của tháng cuối.
   2. **Lập hóa đơn** tháng cuối.
   3. Lập **biên bản trả phòng**: so từng món, ghi hỏng mất do khách, tiền đền.
3. Xem mục **Nếu trả phòng hôm nay**: cọc đang giữ, tạm ứng còn lại, trừ nợ, trừ tiền đền, số **Trả lại khách**.
4. Bấm **Trả phòng**, xác nhận. Website báo số tiền trả lại khách (hoặc khách phải trả thêm), phòng về Trống.

**Giới hạn hiện tại:**

- Website luôn hoàn đủ cọc, chưa áp dụng quy định mất cọc khi trả trước hạn mà không báo trước 30 ngày. Nếu khách mất cọc, chủ trọ tự trừ khi trả tiền và ghi chú lại.
- Sau khi trả phòng, các hóa đơn nợ đã được trừ vào tiền hoàn **vẫn hiện là chưa thu** trong Công nợ (ghi "(đã trả phòng)"). Để sổ khớp, có thể ghi nhận đã thu cho các hóa đơn đó **trước** khi bấm Trả phòng, với ghi chú "trừ vào cọc"; khi đó mục "Trừ nợ" sẽ về 0 và số trả lại khách giảm tương ứng.

### Xem báo cáo doanh thu

**Chưa có báo cáo doanh thu** (phân hệ 9.3 thuộc giai đoạn 2). Hiện xem được:

- **Tổng quan → Tiền tháng …**: đã thu so với đã lập hóa đơn của tháng đó.
- **Hóa đơn → Sổ tháng**: tổng phải thu, đã thu của từng tháng.
- **Các lần thu tiền**: tổng tiền thực nhận trong tháng, tách tiền mặt và chuyển khoản.

### Dùng trên điện thoại

Bảng chuyển thành dạng thẻ, menu chuyển xuống thanh dưới.

| Tổng quan | Hóa đơn |
|---|---|
| ![Tổng quan trên điện thoại](assets/screenshots/34-tong-quan-dien-thoai.png) | ![Hóa đơn trên điện thoại](assets/screenshots/35-hoa-don-dien-thoai.png) |

## 9.4. Danh sách ảnh màn hình

36 ảnh trong [`assets/screenshots/`](assets/screenshots/), chụp ngày 22/12/2026 (chụp lại sau CR-09, nước tính theo người) bằng trình duyệt Chromium tự động trên website chạy với dữ liệu thử. Ô chọn ngày, tháng trong ảnh hiện theo ngôn ngữ của trình duyệt chụp (tiếng Anh); trên máy người dùng sẽ hiện theo ngôn ngữ của máy.

Màn hình chưa chụp: trang **Ghi lại mã khôi phục** (chỉ hiện một lần sau khi đổi mật khẩu), hộp hỏi lại khi **Trả phòng**, trang **Sửa phòng**, **Sửa thông tin khách**, **Sửa người ở cùng**, trang lỗi.
