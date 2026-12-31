# Luồng sử dụng và các nhánh lỗi chính

Tài liệu mô tả thiết kế luồng sử dụng từ lúc mở ứng dụng đến khi nhận kết quả upload và các nhánh lỗi chính của đề tài **UDM_10 — Upload nhiều file** *(tài liệu thiết kế Giai đoạn 1, chưa phải chức năng đã chạy)*.

**Căn cứ:**
- Đề bài `UDM_10` và Yêu cầu chung của môn học.
- [Sơ đồ kiến trúc tổng thể Client–Server](../Extra/Sơ%20đồ%20kiến%20trúc%20tổng%20thể%20hệ%20thống%20Client–Server%20%28UDM_10%29.png) và [Sơ đồ tuần tự luồng upload nhiều file](../Extra/Sơ%20đồ%20tuần%20tự%20%28Sequence%20Diagram%29%20luồng%20upload%20nhiều%20file.png).

## 1. Nguyên tắc chung và phạm vi

- **Kiến trúc giao tiếp:** Client (WPF, .NET 10) và Server (ASP.NET Core Web API, .NET 10) chạy thành hai tiến trình độc lập, giao tiếp qua HTTP `POST /api/files/upload` (`multipart/form-data`, trường `file`).
- **Xử lý độc lập từng file:** Mỗi file là một request riêng, có trạng thái, tiến trình (`%`), tốc độ (`KB/s` hoặc `MB/s`) và kết quả riêng. Lỗi của một file không làm dừng các file còn lại.
- **Giới hạn đồng thời:** Tối đa **3 file** upload cùng lúc; các file còn lại xếp hàng đợi ở trạng thái `Chờ`.
- **Điều kiện hoàn tất:** File **chỉ được đánh dấu `Hoàn tất`** khi Server lưu xong file chính thức và trả phản hồi xác nhận `200 OK`. Dữ liệu truyền dở dang không được tính là file hoàn chỉnh.
- **Giới hạn phạm vi:** Không bổ sung các tính năng ngoài phạm vi hoặc chưa chốt (như `Pause`/`Resume` của `UDM_12`, đăng nhập tài khoản, tải xuống hay xóa file trên Server).

## 2. Trạng thái của từng file

| Trạng thái | Ý nghĩa |
| --- | --- |
| **Chờ** | File đã thêm vào danh sách, đang đợi bấm bắt đầu hoặc đợi slot trống (khi đã đủ 3 file đang tải). |
| **Đang tải** | File đã nhận slot và đang truyền dữ liệu lên Server hoặc đang chờ Server xác nhận lưu. |
| **Hoàn tất** | Server đã lưu xong file chính thức và trả về `200 OK`. |
| **Lỗi** | File không hợp lệ, bị Server từ chối (`400`, `413`, `500`), quá hạn chờ (timeout) hoặc mất kết nối. |

```mermaid
stateDiagram-v2
    [*] --> Cho : Kéo thả / Chọn file
    Cho --> Loi : Không hợp lệ khi kiểm tra trước ở Client
    Cho --> DangTai : Bắt đầu upload & nhận slot (tối đa 3 luồng)
    DangTai --> HoanTat : Server xác nhận lưu thành công (200 OK)
    DangTai --> Loi : Lỗi kết nối / Timeout / HTTP 400, 413, 500

    Cho : Chờ
    DangTai : Đang tải
    HoanTat : Hoàn tất
    Loi : Lỗi
```

## 3. Luồng sử dụng chính

### Bước 1: Mở ứng dụng
- **Thao tác người dùng:** Khởi chạy ứng dụng Client WPF.
- **Phản hồi hệ thống:** Hiển thị cửa sổ chính gồm ô nhập địa chỉ Server (có sẵn giá trị mặc định từ cấu hình, ví dụ `http://localhost:5168`), vùng kéo thả file, nút **Chọn file**, nút **Bắt đầu upload**, trạng thái chung (`Sẵn sàng`) và bảng danh sách file đang trống.

### Bước 2: Nhập địa chỉ Server
- **Thao tác người dùng:** Giữ nguyên địa chỉ mặc định (nếu chạy cùng máy) hoặc nhập địa chỉ IP và Port của máy chạy Server trong mạng LAN (ví dụ `http://192.168.1.10:5168`).
- **Phản hồi hệ thống:** Ghi nhận địa chỉ đích cho phiên upload; không hard-code cố định cho một máy. Nếu địa chỉ trống hoặc sai định dạng, hệ thống sẽ cảnh báo và chặn trước khi gửi (xem `ERR-02`).

### Bước 3: Thêm file (Kéo thả hoặc Hộp chọn file)
- **Thao tác người dùng:** Thực hiện một trong hai cách (có thể lặp lại nhiều lần):
  - **Kéo thả:** Kéo một hoặc nhiều file từ File Explorer thả vào vùng upload trên giao diện.
  - **Hộp chọn file:** Bấm nút **Chọn file**, chọn một hoặc nhiều file trong hộp thoại hệ thống rồi bấm **Open** (nếu bấm **Cancel** thì danh sách giữ nguyên).
- **Phản hồi hệ thống:** Đọc tên và kích thước từng file, thêm từng file thành một dòng riêng trên bảng danh sách với trạng thái `Chờ`, tiến trình `0%`. Nếu thêm file mới khi đang có đợt tải chạy, file mới được nối vào cuối hàng đợi.

### Bước 4: Bắt đầu upload
- **Thao tác người dùng:** Bấm nút **Bắt đầu upload**.
- **Phản hồi hệ thống:**
  - Kiểm tra đã có file ở trạng thái `Chờ` và địa chỉ Server đúng cú pháp.
  - Kiểm tra sơ bộ từng file tại Client (tồn tại, `> 0 byte`, `<= 50 MB`): file không đạt chuyển ngay sang `Lỗi` kèm lý do và không ảnh hưởng các file khác.
  - Đưa các file hợp lệ vào bộ điều phối (`SemaphoreSlim(3)`): tối đa **3 file** nhận slot chuyển sang `Đang tải`, các file từ thứ 4 trở đi giữ trạng thái `Chờ`.

### Bước 5: Theo dõi quá trình upload
- **Thao tác người dùng:** Theo dõi bảng danh sách; vẫn có thể cuộn xem hoặc thao tác trên cửa sổ ứng dụng.
- **Phản hồi hệ thống:**
  - Tác vụ đọc file và gửi mạng chạy bất đồng bộ (`async/await`), giao diện không bị đơ/treo.
  - Từng dòng `Đang tải` cập nhật riêng phần trăm tiến trình (`%`) và tốc độ truyền (`KB/s` hoặc `MB/s`). Khi đã gửi hết byte nhưng chưa nhận phản hồi từ Server, file vẫn giữ trạng thái `Đang tải`.
  - Khi một file kết thúc (`Hoàn tất` hoặc `Lỗi`), hệ thống đóng stream và nhả slot để file `Chờ` tiếp theo tự động bắt đầu tải.

### Bước 6: Xem kết quả
- **Thao tác người dùng:** Xem trạng thái cuối cùng, tên file đã lưu hoặc thông báo lỗi của từng file trên bảng.
- **Phản hồi hệ thống:**
  - **Phía Server:** Kiểm tra lại dữ liệu nhận được (`file` tồn tại, `> 0 byte`, `<= 50 MB`), xử lý tên trùng nếu có, ghi vào **file tạm**, nhận đủ dữ liệu mới đổi sang **tên file chính thức**, ghi log và trả về `200 OK` kèm JSON (`originalFileName`, `savedFileName`, `size`, `message`).
  - **Phía Client:** Khi nhận `200 OK`, dòng tương ứng chuyển sang `Hoàn tất` (`100%`) và hiển thị tên file thực tế đã lưu trên Server. Nếu thất bại, dòng đó chuyển sang `Lỗi` kèm nguyên nhân cụ thể; các file khác vẫn có kết quả độc lập.

## 4. Xử lý khi trùng tên file trên Server

Trường hợp file gửi lên trùng tên với file đã có trong thư mục `Uploads/` (hoặc nhiều luồng cùng gửi file trùng tên) **không phải là lỗi**:
- Server không ghi đè file cũ mà tự động đổi tên theo hậu tố tăng dần (`report.pdf` → `report_1.pdf`, `report_2.pdf`, ...), có đồng bộ khi nhiều request đến cùng lúc.
- Server trả `200 OK` gồm cả `originalFileName` và `savedFileName`; Client hiển thị trạng thái `Hoàn tất` kèm tên file đã lưu để người dùng đối chiếu.

## 5. Các nhánh lỗi chính

Mọi nhánh lỗi của từng file đều đảm bảo **giải phóng tài nguyên** (`FileStream`, kết nối mạng), **nhả slot hàng đợi** và **không làm dừng các file còn lại**:

| Mã | Tình huống lỗi | Phản hồi ở Client (GUI) | Xử lý và phản hồi ở Server |
| --- | --- | --- | --- |
| **ERR-01** | Bấm **Bắt đầu upload** khi chưa có file nào ở trạng thái `Chờ` | Thông báo nhắc người dùng kéo thả hoặc chọn file trước khi upload; không gửi request. | Không nhận request. |
| **ERR-02** | Địa chỉ Server để trống hoặc sai định dạng URL / IP / Port | Cảnh báo địa chỉ không hợp lệ; giữ các file ở trạng thái `Chờ` để người dùng sửa lại. | Không nhận request. |
| **ERR-03** | Kéo thả nhầm thư mục hoặc đối tượng không phải file | Bỏ qua thư mục và thông báo chỉ hỗ trợ file; các file hợp lệ thả cùng đợt vẫn được thêm bình thường. | Không nhận request. |
| **ERR-04** | Server không chạy, sai IP/Port hoặc bị tường lửa chặn | Bắt lỗi kết nối, chuyển dòng đang gửi sang `Lỗi` (*"Không thể kết nối tới Server"*), cập nhật trạng thái kết nối; không làm crash ứng dụng. | Server chưa chạy hoặc không nhận được kết nối. |
| **ERR-05** | Mất kết nối hoặc Server tắt đột ngột giữa lúc đang upload | Đóng stream, chuyển file đang tải sang `Lỗi` (*"Mất kết nối trong quá trình upload"*), không đánh dấu `Hoàn tất`. | Hủy lưu khi phát hiện đứt kết nối, **xóa file tạm đang ghi dở**, không đổi sang tên chính thức và ghi log lỗi. |
| **ERR-06** | Quá thời gian chờ phản hồi (Timeout) | Hủy request của file đó, đánh dấu `Lỗi` (*"Quá thời gian chờ phản hồi từ Server"*). | Hủy tác vụ lưu tương ứng, xóa file tạm dở dang (nếu có) và ghi log. |
| **ERR-07** | File rỗng (`0 byte`) | Chặn ngay ở Client và đánh dấu `Lỗi`; nếu vẫn gửi tới Server thì nhận `400` và hiện thông báo lỗi. | Kiểm tra lại độ dài file, từ chối lưu, ghi log và trả `400 Bad Request` kèm JSON lỗi. |
| **ERR-08** | File vượt giới hạn dung lượng (`> 50 MB`) | Chặn ngay ở Client và đánh dấu `Lỗi`; nếu vẫn gửi tới Server thì nhận `413` và hiện thông báo lỗi. | Từ chối nhận/lưu, ghi log và trả `413 Payload Too Large` kèm JSON lỗi. |
| **ERR-09** | Request thiếu trường `file` hoặc dữ liệu/tên file không hợp lệ | Nhận `400`, chuyển dòng file sang `Lỗi` và hiển thị thông báo từ JSON trả về. | Từ chối xử lý, ghi log dữ liệu đầu vào không hợp lệ và trả `400 Bad Request`. |
| **ERR-10** | Không đọc được file trên máy Client (file bị xóa, di chuyển hoặc bị khóa) | Đánh dấu riêng file đó là `Lỗi` (*"Không thể đọc file trên máy"*), không gửi request. | Không nhận request. |
| **ERR-11** | Lỗi ghi file trên Server (đầy ổ đĩa, thiếu quyền ghi, lỗi I/O) | Nhận `500`, chuyển dòng file sang `Lỗi` và hiển thị thông báo lỗi. | Đóng stream, **xóa file tạm chưa hoàn chỉnh**, ghi log sự cố và trả `500 Internal Server Error`. |

## 6. Điểm đồng bộ với các tài liệu khác trong `DOCX/`

- **`01-yeu-cau-va-pham-vi.md` (`UPLOAD-2, 4, 6`):** Luồng trên chỉ bao gồm các chức năng bắt buộc đã thống nhất; nếu nhóm chốt thêm thao tác phụ (như xóa dòng khỏi danh sách chờ) ở phần mở rộng thì bổ sung sau.
- **`03-chinh-sach-file-va-loi.md` (`UPLOAD-5`):** Thời gian timeout cụ thể, quy định dọn file tạm và danh mục mã chuỗi `code` trong JSON lỗi tuân theo thông số chốt tại tài liệu chính sách.
- **`04-tieu-chi-nghiem-thu.md` (`UPLOAD-7`):** Các bước 1–6 và các mã `ERR-01`..`ERR-11` dùng làm căn cứ ánh xạ sang bảng trường hợp kiểm thử nghiệm thu.
