# GD1-03 — Chốt danh sách chức năng bắt buộc (UDM_10)

## 1. Thông tin chốt và ranh giới phạm vi
- **Mã công việc:** GD1-03
- **Đề tài:** UDM_10 — Upload nhiều file (ứng dụng GUI cho phép kéo thả và upload nhiều file lên Server)
- **Đầu ra:** Danh sách yêu cầu chức năng bắt buộc có mã định danh (`FR-01` đến `FR-07`), đầy đủ đầu vào, hành vi, kết quả và tiêu chí nghiệm thu
- **Giới hạn đồng thời công bố:** Tối đa **3 file** upload đồng thời (theo cấu hình nhóm đang chốt trên Jira; nếu đổi số lượng thì cập nhật đồng bộ FR-03 và ghi chú)
- **Quy tắc xử lý trùng tên:** Server phải đảm bảo file trùng tên không ghi đè lên file đã tồn tại; quy tắc đặt tên sau xử lý sẽ được nhóm thống nhất trước khi triển khai
- **In-scope:** Thêm 1 hoặc nhiều file qua GUI, trạng thái riêng từng file (gồm `Chờ xác nhận`), hàng đợi với giới hạn đồng thời công bố, tốc độ/tiến trình/lỗi riêng, cô lập lỗi, lưu & xử lý trùng tên trên Server, phân biệt gửi đủ dữ liệu với xác nhận lưu từ Server
- **Out-of-scope:** Tạm dừng/tiếp tục (Pause/Resume) upload (thuộc phạm vi `UDM_12`); các tính năng mở rộng như nút thử lại thủ công nếu chưa thuộc nhóm bắt buộc

## 2. Danh sách chức năng bắt buộc (FR-01 → FR-07)

| Mã FR | Tên chức năng | Đầu vào | Hành vi hệ thống | Kết quả / Đầu ra | Tiêu chí nghiệm thu |
| :--- | :--- | :--- | :--- | :--- | :--- |
| FR-01 | Thêm file qua GUI | Thao tác kéo thả 1 hoặc nhiều file vào vùng upload hoặc chọn qua hộp thoại file | Kiểm tra danh sách file được thêm vào; các file không hợp lệ không được đưa vào hàng đợi và phải có thông báo phù hợp cho người dùng; tiêu chí xác định file không hợp lệ thực hiện theo quy định nhóm thống nhất; file hợp lệ vào hàng đợi | Danh sách hiển thị đúng tập file hợp lệ vừa thêm kèm thông báo rõ cho file bị loại | Kéo thả 1 file, nhiều file và chọn qua hộp thoại đều hoạt động; file không hợp lệ bị chặn và có thông báo theo quy định nhóm, không treo giao diện |
| FR-02 | Trạng thái riêng từng file | Danh sách file trong hàng đợi | Gán và cập nhật trạng thái riêng cho từng file: `Chờ`, `Đang tải`, `Chờ xác nhận`, `Hoàn tất`, `Lỗi` | Người dùng thấy đúng trạng thái hiện tại theo vòng đời từng file | Không lẫn trạng thái giữa các file; trạng thái khớp với tiến trình thực tế |
| FR-03 | Hàng đợi và giới hạn đồng thời | Hàng đợi có `N` file chờ upload và giới hạn đồng thời công bố (mặc định `3`) | Chỉ tính file đang truyền dữ liệu vào giới hạn 3 file đồng thời. Khi truyền xong, file chuyển sang `Chờ xác nhận` và giải phóng vị trí upload; file tiếp theo trong hàng đợi được phép bắt đầu | Số file đang truyền dữ liệu đồng thời không vượt quá mức nhóm đã công bố; hàng đợi không bị chặn chỉ vì chờ phản hồi | Kiểm thử với `>= 5–7` file: quan sát quá trình chạy không có lúc nào vượt quá 3 file đang truyền dữ liệu |
| FR-04 | Tốc độ, tiến trình và lỗi riêng | Dữ liệu tiến trình upload, thời gian đo và thông tin lỗi của từng file | Tính phần trăm hoàn thành, tốc độ và hiển thị thông báo lỗi riêng cho từng file; cập nhật trạng thái tương ứng | Mỗi file có chỉ số tiến trình, tốc độ và lý do lỗi độc lập | File lỗi hiển thị thông báo riêng; các file khác không bị dừng hay hủy theo |
| FR-05 | Cô lập lỗi trong hàng đợi | Một hoặc nhiều file gặp lỗi trong quá trình upload | Đánh dấu riêng file lỗi là `Lỗi`, giải phóng vị trí hàng đợi; hệ thống tiếp tục xử lý các file còn lại trong hàng đợi, không bị dừng toàn bộ do lỗi của một file | Hàng đợi tiếp tục xử lý các file còn lại theo đúng quy tắc | Giả lập lỗi ở file 1 nhưng file 2, 3 và các file chờ phía sau vẫn tiếp tục được xử lý |
| FR-06 | Lưu file và xử lý trùng tên | File được gửi từ Client lên Server | Kiểm tra tên file và tính hợp lệ của đường dẫn lưu, áp dụng quy tắc xử lý trùng tên đã thống nhất, ghi file vào thư mục đích | File được lưu an toàn và trả phản hồi kết quả cho Client | Upload 2 file trùng tên không ghi đè lên file đã tồn tại; tên lưu tuân thủ quy ước nhóm chốt |
| FR-07 | Phân biệt gửi đủ dữ liệu và xác nhận lưu | Sự kiện kết thúc truyền ở Client và phản hồi xác nhận kết quả từ Server | Client gửi file, Server nhận và lưu rồi trả xác nhận; chỉ chuyển `Hoàn tất` khi nhận xác nhận. Không nhận được phản hồi không đồng nghĩa Server lưu thất bại: khi mất kết nối sau truyền, chuyển `Chờ xác nhận` (việc kiểm tra lại kết quả — nếu có — phải tránh gây lưu trùng file, chi tiết ở bước thiết kế kỹ thuật) | Phân biệt rõ `Lỗi lưu file` và `Chờ xác nhận` | Giả lập mất phản hồi sau khi truyền xong: UI không báo `Hoàn tất` như đã xác nhận lưu, hiển thị `Chờ xác nhận` |

## 3. Checklist bàn giao
- Đối chiếu đủ `FR-01`..`FR-07` với mô tả GD1-03 và Basic Requirements của `UDM_10`
- Thống nhất với nhóm tiêu chí file không hợp lệ, quy tắc đặt tên khi trùng file và danh sách chức năng mở rộng
- Dán/đính kèm bản này vào ticket GD1-03 và chuyển sang trạng thái chốt/bàn giao