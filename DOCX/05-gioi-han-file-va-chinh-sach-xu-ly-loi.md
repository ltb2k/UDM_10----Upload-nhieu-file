# GD5 — Giới hạn file và chính sách xử lý lỗi

*Tài liệu thiết kế Giai đoạn 1 cho đề tài **UDM_10 — Upload nhiều file**. Đây là đặc tả yêu cầu và chính sách xử lý; nội dung không khẳng định chức năng đã được triển khai hoặc kiểm thử thành công.*

## 1. Mục đích và phạm vi

Tài liệu quy định giới hạn dung lượng file, điều kiện chấp nhận file, chính sách xử lý tên file trùng, timeout trong quá trình upload và cách xử lý các lỗi phát sinh ở Client–Server.

Các quy định áp dụng cho từng file trong mỗi request upload:

- Client: C# WPF, .NET 10.
- Server: ASP.NET Core Web API, .NET 10.
- Endpoint dự kiến: `POST /api/files/upload`.
- Kiểu dữ liệu gửi: `multipart/form-data`, trường `file`.
- Mỗi file được xử lý độc lập; lỗi của một file không làm dừng các file khác.

## 2. Giới hạn dung lượng file

### 2.1. Dung lượng tối đa

Dung lượng tối đa cho phép của mỗi file là **50 MB**, được quy đổi theo hệ nhị phân:

```text
50 × 1024 × 1024 = 52,428,800 bytes
```

| Dung lượng file | Chính sách | Mã kết quả |
|---|---|---|
| Nhỏ hơn 50 MB và lớn hơn 0 byte | Chấp nhận nếu các điều kiện khác hợp lệ | Tiếp tục upload |
| Đúng 50 MB (52,428,800 bytes) | Chấp nhận | Tiếp tục upload |
| Lớn hơn 50 MB | Từ chối | `FILE_TOO_LARGE` |
| Bằng 0 byte | Từ chối | `EMPTY_FILE` |

### 2.2. Kiểm tra ở Client và Server

- Client kiểm tra sơ bộ kích thước trước khi gửi để thông báo sớm cho người dùng.
- Server phải kiểm tra lại kích thước, không được tin tưởng giá trị do Client cung cấp.
- Server phải đếm số byte thực tế nhận được trong quá trình đọc request.
- Nếu dữ liệu thực tế vượt quá `52,428,800 bytes`, Server phải dừng nhận, hủy thao tác lưu và xóa file tạm.
- Chỉ những file nằm trong giới hạn mới được tiếp tục xử lý.

**Lưu ý:** Không chỉ dựa vào `Content-Length` hoặc kích thước do Client khai báo. Server cần giới hạn cả kích thước request và số byte thực tế được ghi ra đĩa để tránh dữ liệu vượt giới hạn.

## 3. Chính sách file rỗng

- File có kích thước `0 byte` không hợp lệ.
- Client nên phát hiện và từ chối file rỗng trước khi gửi request.
- Server vẫn phải kiểm tra lại để tránh trường hợp Client bỏ qua kiểm tra.
- Khi phát hiện file rỗng, Server không tạo file chính thức và trả lỗi `EMPTY_FILE`.
- File rỗng không được tính là upload thành công.

Phản hồi đề xuất:

- HTTP status: `400 Bad Request`.
- Error code: `EMPTY_FILE`.
- Thông báo: `File rỗng, không thể upload.`

## 4. Chính sách tên file trùng

Nếu tên file đã tồn tại trong thư mục lưu trữ chính thức trên Server, request mới phải bị từ chối.

- Không ghi đè file cũ.
- Không tự động đổi tên file mới.
- Không làm thay đổi nội dung file đã tồn tại.
- Client nhận thông báo lỗi và đánh dấu riêng file đó là `Lỗi`.

Phản hồi đề xuất:

- HTTP status: `409 Conflict`.
- Error code: `FILE_EXISTS`.
- Thông báo: `File đã tồn tại trên Server.`

### 4.1. Nhiều Client upload cùng tên đồng thời

Server phải xử lý trường hợp nhiều request cùng upload một tên file. Không sử dụng quy trình kiểm tra tồn tại rồi mới ghi (`check-then-write`) vì có thể xảy ra race condition.

Yêu cầu:

- Dùng thao tác tạo file độc quyền, chẳng hạn `FileMode.CreateNew`, hoặc cơ chế tương đương bảo đảm không ghi đè.
- Khi nhiều request cùng tạo một tên file, chỉ một request được phép tạo file chính thức thành công.
- Các request còn lại nhận `FILE_EXISTS`.
- Không request nào được phép ghi đè dữ liệu của request đã thành công.

## 5. Chính sách timeout

Thời gian timeout là **60 giây không nhận được dữ liệu mới** trong quá trình nhận nội dung file.

- Nếu Server không nhận thêm byte dữ liệu nào trong 60 giây, Server hủy upload tương ứng.
- Server đóng stream và xóa file tạm của request bị timeout.
- Client nhận kết quả lỗi và không đánh dấu file là `Hoàn tất`.
- Timeout được tính theo thời gian không có dữ liệu mới, không phải tổng thời gian truyền file.
- Nếu dữ liệu vẫn được nhận liên tục, upload có thể kéo dài hơn 60 giây.

Phản hồi đề xuất:

- Error code: `UPLOAD_TIMEOUT`.
- Thông báo: `Upload bị hủy do không nhận được dữ liệu mới trong 60 giây.`

## 6. Quy trình lưu file an toàn

Server phải sử dụng file tạm để tránh để lại file không hoàn chỉnh trong thư mục lưu trữ chính thức.

1. Nhận request và kiểm tra dữ liệu đầu vào.
2. Kiểm tra file rỗng, giới hạn dung lượng và tên file.
3. Tạo file tạm bằng tên duy nhất trong khu vực lưu trữ tạm.
4. Đọc dữ liệu theo luồng, đồng thời đếm số byte thực tế và áp dụng timeout.
5. Nếu có lỗi, đóng stream và xóa file tạm.
6. Khi nhận đủ dữ liệu, đóng file tạm và chuyển sang tên chính thức bằng thao tác không ghi đè.
7. Chỉ sau khi lưu file chính thức thành công mới trả `UPLOAD_SUCCESS`.

Nếu bước chuyển file tạm sang tên chính thức phát hiện tên đã tồn tại, Server phải từ chối request với `FILE_EXISTS` và xóa file tạm.

## 7. Danh mục lỗi và cách xử lý

| Mã lỗi | Tình huống | HTTP status đề xuất | Xử lý tại Server |
|---|---|---:|---|
| `EMPTY_FILE` | File có kích thước 0 byte | `400` | Từ chối, không lưu file |
| `FILE_TOO_LARGE` | File vượt 50 MB | `413` | Hủy nhận dữ liệu, xóa file tạm |
| `FILE_EXISTS` | Tên file đã tồn tại | `409` | Từ chối, không ghi đè |
| `UPLOAD_TIMEOUT` | Không nhận dữ liệu mới trong 60 giây | `408` | Hủy upload, đóng stream, xóa file tạm |
| `INCOMPLETE_UPLOAD` | Dữ liệu nhận được không đầy đủ | `400` | Không công bố file, xóa file tạm |
| `STORAGE_ERROR` | Không đủ dung lượng lưu trữ | `500` | Dừng ghi, dọn file tạm nếu có |
| `WRITE_ERROR` | Không có quyền ghi hoặc lỗi ghi file | `500` | Dừng ghi, dọn file tạm nếu có |
| `INVALID_REQUEST` | Thiếu trường `file` hoặc request không hợp lệ | `400` | Từ chối request |
| `UPLOAD_SUCCESS` | File đã được lưu hoàn chỉnh | `200` | Trả thông tin file đã lưu |

HTTP status trong bảng là quy ước đề xuất cho API. Client cần đọc cả HTTP status và trường `code` trong JSON để xác định chính xác nguyên nhân.

## 8. Định dạng phản hồi API đề xuất

### 8.1. Upload thành công

```json
{
  "code": "UPLOAD_SUCCESS",
  "message": "Upload thành công.",
  "data": {
    "originalFileName": "report.pdf",
    "savedFileName": "report.pdf",
    "size": 1048576
  }
}
```

### 8.2. Upload thất bại

```json
{
  "code": "FILE_TOO_LARGE",
  "message": "Dung lượng file vượt quá giới hạn 50 MB."
}
```

Các trường `code` và `message` phải được thống nhất giữa Server và Client. Không trả thông tin nhạy cảm nội bộ như đường dẫn tuyệt đối, stack trace hoặc thông tin cấu hình máy chủ cho Client.

## 9. Trách nhiệm của Client và Server

| Nội dung | Client | Server |
|---|---|---|
| Kiểm tra kích thước | Kiểm tra sơ bộ trước khi gửi | Kiểm tra bắt buộc, đếm byte thực tế |
| File rỗng | Chặn sớm | Kiểm tra lại và từ chối |
| Tên file trùng | Hiển thị lỗi nhận được | Quyết định cuối cùng, không ghi đè |
| Timeout | Hủy request khi cần và hiển thị lỗi | Áp dụng timeout nhận dữ liệu 60 giây |
| Mất kết nối | Không báo thành công | Hủy thao tác và dọn file tạm khi phát hiện |
| Lỗi lưu trữ | Hiển thị thông báo phù hợp | Trả `STORAGE_ERROR` hoặc `WRITE_ERROR` |
| Thành công | Chỉ chuyển sang `Hoàn tất` khi nhận xác nhận thành công | Chỉ trả `UPLOAD_SUCCESS` sau khi lưu hoàn chỉnh |

## 10. Tiêu chí nghiệm thu

| STT | Trường hợp kiểm thử | Kết quả mong đợi |
|---:|---|---|
| 1 | Upload file 10 MB | Upload thành công |
| 2 | Upload file đúng 50 MB | Upload thành công |
| 3 | Upload file lớn hơn 50 MB | Bị từ chối với `FILE_TOO_LARGE` |
| 4 | Upload file 0 byte | Bị từ chối với `EMPTY_FILE` |
| 5 | Upload file có tên chưa tồn tại | Upload thành công |
| 6 | Upload file có tên đã tồn tại | Bị từ chối với `FILE_EXISTS`; file cũ không đổi |
| 7 | Hai Client đồng thời upload cùng tên | Chỉ một request thành công; request còn lại nhận `FILE_EXISTS` |
| 8 | Không có dữ liệu mới trong 60 giây | Upload bị hủy với `UPLOAD_TIMEOUT` |
| 9 | Client ngắt kết nối giữa chừng | Không có file chính thức không hoàn chỉnh; file tạm được dọn |
| 10 | Ổ đĩa Server hết dung lượng | Không trả thành công; trả `STORAGE_ERROR` |
| 11 | Server không có quyền ghi | Không trả thành công; trả `WRITE_ERROR` |
| 12 | Upload hợp lệ hoàn tất | Trả `UPLOAD_SUCCESS` sau khi lưu xong |

Một tiêu chí chỉ được đánh dấu hoàn thành sau khi đã triển khai và kiểm thử thực tế. Việc tài liệu hóa chính sách không đồng nghĩa chức năng đã hoạt động.

## 11. Điểm cần đồng bộ với tài liệu khác

- **Tài liệu luồng sử dụng:** Phần xử lý tên file trùng phải thống nhất với chính sách tại tài liệu này. Theo quy định GD5, file trùng tên bị từ chối, không tự động đổi thành `report_1.pdf`.
- **Tài liệu yêu cầu và phạm vi:** Giới hạn 50 MB, từ chối file rỗng, từ chối tên trùng và timeout 60 giây phải được ghi nhất quán.
- **Tài liệu tiêu chí nghiệm thu:** Các trường hợp tại Mục 10 cần được ánh xạ sang test case tương ứng.
- **Mã lỗi API:** Client và Server phải dùng thống nhất các chuỗi `code` được quy định tại Mục 7.

---

**Kết luận:** Mỗi file được phép upload phải có dung lượng lớn hơn 0 byte và không vượt quá 50 MB. Server là nơi kiểm tra cuối cùng; file trùng tên bị từ chối, timeout xảy ra khi không nhận dữ liệu mới trong 60 giây. Server chỉ xác nhận thành công sau khi file được lưu hoàn chỉnh và không ghi đè dữ liệu đã tồn tại.