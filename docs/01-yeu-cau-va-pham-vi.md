# Yêu cầu và phạm vi: UDM_10 (Upload nhiều file)

> Bản nháp Giai đoạn 1, chờ nhóm duyệt. Các chức năng dưới đây là thiết kế, chưa được lập trình.

Ký hiệu nguồn:

- **ĐB**: đề bài UDM_10, mục Basic Requirements.
- **NHÓM**: nhóm đề xuất hoặc ghi trong task Jira, giảng viên chưa yêu cầu.
- **YC-Cn**: ô Cn, sheet General Requirements trong ProjectList_LTMang.
- **NB-Cn**: ô Cn, sheet Yêu Cầu Nộp Bài Trên Course.

## 1. Rà soát đề bài và tiêu chí chấm (GD1-01)

### 1.1. Yêu cầu chức năng theo đề

| Mã | Yêu cầu | Nguồn |
| --- | --- | --- |
| R-01 | Ứng dụng GUI, kéo thả một hoặc nhiều file để upload lên Server | ĐB |
| R-02 | Mỗi file có trạng thái riêng: chờ, đang tải, hoàn tất, lỗi | ĐB |
| R-03 | Hiển thị tốc độ và tiến trình riêng cho từng file | ĐB |
| R-04 | Hỗ trợ hàng đợi hoặc upload đồng thời; công bố giới hạn số file cùng lúc | ĐB |
| R-05 | Lỗi của một file không làm dừng các file còn lại | ĐB |
| R-06 | Có quy tắc xử lý file trùng tên trên Server | ĐB |
| R-07 | Không bắt buộc Pause/Resume (tránh trùng UDM_12) | ĐB |

### 1.2. Yêu cầu chung bắt buộc

| Yêu cầu | Nguồn |
| --- | --- |
| Không làm Web App; chức năng mạng phải giao tiếp qua mạng, không gọi hàm nội bộ | YC-C7, C9 |
| GUI hiển thị trạng thái kết nối, đang xử lý, thành công, thất bại; không treo | YC-C10 |
| Không có lỗi chưa xử lý làm ứng dụng dừng khi demo | YC-C11 |
| Mô tả kiến trúc, protocol, port, cấu trúc message, vòng đời kết nối | YC-C14, C15 |
| IP, port, tham số mạng cấu hình được; Client và Server là hai tiến trình riêng | YC-C16, C17 |
| Server kiểm tra dữ liệu nhận và trả lỗi rõ ràng | YC-C18 |
| Xử lý ngắt kết nối đột ngột; một Client lỗi không kéo theo Server hay Client khác | YC-C21 |
| Có timeout; giải phóng tài nguyên; dữ liệu chưa đủ không được công nhận hoàn chỉnh | YC-C22 đến C24 |
| Không lưu mật khẩu, khóa bí mật trong mã nguồn | YC-C26 |
| Server ghi log thời gian, kết nối, ngắt kết nối, lỗi, thao tác chính | YC-C27 |

### 1.3. Kiểm thử, demo, bài nộp

| Yêu cầu | Nguồn |
| --- | --- |
| Functional test toàn bộ chức năng bắt buộc; test dữ liệu sai và mất kết nối | YC-C30, C31 |
| Stress và performance test ít nhất 2 mức tải, có chỉ số, cấu hình máy, bằng chứng | YC-C32 đến C34 |
| Demo đủ chức năng bắt buộc và ít nhất một trường hợp lỗi | YC-C37 |
| Video demo có âm thanh hoặc chú thích, link ghi trong README.md | YC-C38, C39 |
| Công bố rõ giới hạn và chức năng ngoài phạm vi | YC-C41 |
| Repo có .gitignore, README đủ mục, thư mục Code, DOCX, Extra, PPTX | YC-C46 đến C48 |
| Mỗi người commit bằng tài khoản riêng; 3 tuần liên tiếp không tiến độ là không đạt | YC-C45, C49 |
| Nộp trước hạn; mã nguồn đã xóa file build, cache | NB-C5, C6 |
| Danh sách công việc từng thành viên, file PPTX | NB-C7, C8 |
| Báo cáo DOCX tối đa 15 trang, đủ nội dung theo NB-C9 và YC-C40 | NB-C9, YC-C40 |
| Link GitHub; video báo cáo mỗi người trình bày và hiện mặt | NB-C10, C11 |
| Tên file `CourseCode-GroupCode-ProjectCode.7z` | NB-C12 |

File đề không có bảng điểm hay trọng số. Cần xem thêm trên hệ thống môn học hoặc hỏi giảng viên.

### 1.4. Điểm cần làm rõ

| Mã | Vấn đề | Đề xuất | Trạng thái |
| --- | --- | --- | --- |
| Q-01 | Giới hạn đồng thời: task và luồng sử dụng ghi 3, README nháp ghi 5 | 3 | Chờ nhóm chốt |
| Q-02 | Dung lượng tối đa mỗi file: luồng sử dụng ghi 50 MB, README nháp ghi 100 MB | 50 MB | Chờ nhóm chốt |
| Q-03 | Cổng Server: luồng sử dụng ghi 5168, README nháp ghi 5000 | Theo `launchSettings.json` | Chờ nhóm chốt |
| Q-04 | Cách lấy trạng thái kết nối theo YC-C10 | `GET /api/health` | Chờ nhóm chốt |
| Q-05 | Video demo (YC-C39) và video báo cáo (NB-C11) là một hay hai | Hỏi giảng viên | Chưa rõ |

## 2. Danh sách chức năng bắt buộc (GD1-03)

| Mã | Chức năng | Đầu vào | Hành vi | Kết quả | Nguồn |
| --- | --- | --- | --- | --- | --- |
| FR-01 | Thêm file bằng kéo thả | Một hoặc nhiều file thả vào vùng upload | Thêm mỗi file thành một dòng | Dòng mới ở trạng thái Chờ, 0% | R-01 |
| FR-02 | Thêm file bằng hộp chọn | File chọn trong hộp thoại | Như FR-01; bấm Cancel thì giữ nguyên danh sách | Dòng mới ở trạng thái Chờ | NHÓM |
| FR-03 | Hiển thị thông tin file | File đã thêm | Đọc tên, dung lượng | Mỗi dòng có tên, dung lượng, trạng thái | NHÓM, R-02 |
| FR-04 | Quản lý trạng thái | Sự kiện upload của từng file | Chờ → Đang tải → Hoàn tất hoặc Lỗi; lỗi kiểm tra ở Client thì Chờ → Lỗi | Trạng thái độc lập từng file | R-02 |
| FR-05 | Hàng đợi và upload đồng thời | Các file đang Chờ, lệnh bắt đầu | Tối đa 3 file tải cùng lúc (xem Q-01); xong một file thì nhận file tiếp theo | Không quá 3 file ở trạng thái Đang tải | R-04 |
| FR-06 | Tiến trình và tốc độ | Số byte đã gửi, thời gian | Cập nhật riêng từng dòng, giao diện không treo | Hiện %, KB/s hoặc MB/s | R-03 |
| FR-07 | Xử lý lỗi độc lập | File không đọc được, mất kết nối, Server từ chối | Đánh dấu Lỗi kèm lý do, nhả slot | Các file khác vẫn tiếp tục | R-05 |
| FR-08 | Server lưu file | Request upload một file | Ghi file tạm, nhận đủ mới đổi sang tên chính thức; lỗi thì xóa file tạm | Trả xác nhận thành công, không có file dở dang | R-01, NHÓM |
| FR-09 | Xác nhận hoàn tất | Phản hồi của Server | Đã gửi đủ byte nhưng chưa có phản hồi thì vẫn là Đang tải | Chỉ Hoàn tất khi Server xác nhận đã lưu | NHÓM |
| FR-10 | Xử lý tên trùng | Tên file đã tồn tại trên Server | Không ghi đè; thêm hậu tố `_1`, `_2`; an toàn khi nhiều request cùng lúc | Trả tên thực tế đã lưu | R-06 |
| FR-11 | Trạng thái kết nối | Địa chỉ Server | Kiểm tra kết nối, không chặn giao diện | Hiện kết nối được hoặc không | YC-C10 |
| FR-12 | Server kiểm tra dữ liệu | Request upload | Kiểm tra file, tên, dung lượng trước khi lưu | Dữ liệu sai bị từ chối kèm lỗi rõ ràng | YC-C18 |
| FR-13 | Timeout | Request đang chờ | Quá thời hạn thì hủy, giải phóng tài nguyên | File chuyển sang Lỗi, file khác tiếp tục | YC-C22, C23 |
| FR-14 | Ghi log ở Server | Kết nối, ngắt kết nối, lỗi, upload | Ghi kèm thời gian, không ghi dữ liệu bí mật | Log dùng được làm bằng chứng | YC-C27 |
| FR-15 | Cấu hình mạng | Địa chỉ, port | Đọc từ cấu hình hoặc ô nhập | Đổi máy không cần sửa mã | YC-C16 |

## 3. Phân định phạm vi (GD1-05)

- **Bắt buộc**: thiếu thì không nghiệm thu được.
- **Mở rộng**: chỉ làm sau khi toàn bộ phần bắt buộc đã đạt.
- **Ngoài phạm vi**: không làm trong đồ án này.

| Chức năng | Phân loại | Lý do |
| --- | --- | --- |
| FR-01 đến FR-15 | Bắt buộc | Theo đề bài, yêu cầu chung, hoặc nhóm đã chốt ở GD1-03 |
| Đăng nhập tài khoản | Mở rộng | Đề không yêu cầu; không ảnh hưởng luồng upload |
| Lưu lịch sử upload | Mở rộng | Đề không yêu cầu; log sự kiện không tính là lịch sử cho người dùng |
| Tạm dừng và tiếp tục upload | Mở rộng | Đề ghi không bắt buộc, trùng phạm vi UDM_12 |
| Hủy upload từng file | Mở rộng | Đề không yêu cầu |
| Thử lại file lỗi | Mở rộng | Đề không yêu cầu |
| Xóa file khỏi danh sách chờ | Mở rộng | Tiện ích giao diện, đề không yêu cầu |
| Tải xuống, xóa, đổi tên file trên Server | Ngoài phạm vi | Đề chỉ yêu cầu chiều upload |
| Giao diện web hoặc di động | Ngoài phạm vi | YC-C7 không chấp nhận Web App; nhóm làm desktop WPF |

Quy tắc thay đổi phạm vi:

1. Nếu giảng viên yêu cầu một mục mở rộng hoặc ngoài phạm vi, chuyển mục đó sang Bắt buộc, cấp mã FR mới và ghi nguồn.
2. Chức năng mở rộng chưa xong hoặc bị lỗi không được làm ảnh hưởng FR-01 đến FR-15.
