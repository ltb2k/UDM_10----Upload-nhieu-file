# Đề xuất thống nhất yêu cầu, quy tắc và Hợp đồng API

**Đề tài:** Ứng dụng upload nhiều file  
**Công nghệ:** C#, .NET 10 (Client: WPF, Server: ASP.NET Core Web API)  
**Trạng thái:** Bản đề xuất — chờ các thành viên (đặc biệt Phần 2, 3, 4, 5) xem và chốt trước khi code.

---

## 1. Quy tắc nghiệp vụ và giới hạn hệ thống

| Hạng mục | Quy tắc đề xuất | Ghi chú phân công |
| :--- | :--- | :--- |
| **Số file upload đồng thời** | Tối đa **3 file** cùng lúc; các file còn lại xếp hàng đợi | Phần 3 xử lý bằng `SemaphoreSlim` |
| **Kích thước file tối đa** | **50 MB** / file (`52,428,800` bytes) | Phần 3 kiểm tra trước ở Client; Phần 4 cấu hình giới hạn ở Server |
| **File rỗng (0 byte)** | **Từ chối** upload | Client báo lỗi sớm; Server vẫn kiểm tra lại và trả `400 Bad Request` |
| **Xử lý trùng tên file** | Tự động thêm hậu tố `_1`, `_2`,... (VD: `report.pdf` $\rightarrow$ `report_1.pdf`) | Phần 5 đảm bảo không ghi đè khi nhiều request gửi cùng lúc |
| **File lỗi / ngắt kết nối** | Xóa file đang ghi dở trên Server; các file khác trong hàng đợi vẫn tiếp tục | Phần 3 xử lý lỗi độc lập từng file; Phần 5 dọn file chưa hoàn chỉnh |
| **Thư mục lưu trên Server** | Thư mục `Uploads/` (cấu hình trong `appsettings.json`) | Phần 5 kiểm tra tên file hợp lệ, chỉ cho lưu trong thư mục này |

### Bộ trạng thái file dùng chung (Phần 2 & Phần 3)
Để giao diện WPF và logic hàng đợi khớp nhau, thống nhất 4 trạng thái:
1. `Pending` — Đang chờ trong hàng đợi
2. `Uploading` — Đang tải lên (hiển thị tiến trình `%` và tốc độ)
3. `Completed` — Hoàn tất (chỉ chuyển sang trạng thái này khi Server trả về thành công)
4. `Failed` — Lỗi (hiển thị thông báo lỗi cụ thể)

---

## 2. Hợp đồng API (API Contract)

Mỗi file được gửi bằng **một HTTP request độc lập**.

### Endpoint: Upload 1 file
- **Method:** `POST`
- **URL:** `/api/files/upload`
- **Content-Type:** `multipart/form-data`
- **Form Field:**
  - Key: `file` (kiểu File)

### Phản hồi thành công (`200 OK`)
```json
{
  "originalFileName": "report.pdf",
  "savedFileName": "report_1.pdf",
  "size": 1048576,
  "uploadedAt": "2026-12-27T15:00:00Z"
}
```

### Phản hồi lỗi
Tất cả các trường hợp lỗi đều trả về cùng một cấu trúc JSON để Client dễ đọc và hiển thị lên bảng:

```json
{
  "errorCode": "FILE_TOO_LARGE",
  "message": "Kích thước file vượt quá giới hạn cho phép (tối đa 50 MB)."
}
```

| HTTP Status Code | `errorCode` | Khi nào xảy ra |
| :--- | :--- | :--- |
| `400 Bad Request` | `INVALID_FILE` / `EMPTY_FILE` | Không có file trong request, tên file không hợp lệ, hoặc file rỗng (0 byte) |
| `413 Payload Too Large` | `FILE_TOO_LARGE` | Dung lượng file vượt quá 50 MB |
| `500 Internal Server Error` | `STORAGE_ERROR` | Lỗi ghi đĩa, thiếu quyền truy cập hoặc lỗi bất ngờ trên Server |

---

## 3. Quy ước cấu trúc Solution và Git

### Cấu trúc thư mục dự kiến
```text
UDM_10----Upload-nhieu-file/
├── docs/                        # Tài liệu phân tích, sơ đồ, api-contract.md, test cases
├── src/
│   ├── FileUpload.Client/       # WPF Application (Phần 2 & Phần 3)
│   ├── FileUpload.Server/       # ASP.NET Core Web API (Phần 4 & Phần 5)
│   └── FileUpload.Shared/       # Class Library chứa DTO dùng chung
└── MultiFileUploader.sln
```

### Quy ước nhánh Git
- Không push trực tiếp lên nhánh `main`.
- Mỗi thành viên tách nhánh riêng từ `main` để làm việc:
  - Phần 2 (UI WPF): `feat/phan2-wpf-ui`
  - Phần 3 (Queue & Upload): `feat/phan3-upload-queue`
  - Phần 4 (Web API): `feat/phan4-web-api`
  - Phần 5 (File Storage): `feat/phan5-file-storage`
  - Phần 6 (Test & Docs): `docs/phan6-testing`
- Khi xong từng mốc, tạo Pull Request (PR) vào `main` để kiểm tra và tích hợp.

---

## 4. Xác nhận của các thành viên

Mọi người đọc qua và phản hồi trong nhóm chat giúp mình **trước [điền giờ/ngày chốt]**. Nếu cần chỉnh sửa giới hạn dung lượng, tên trường JSON hoặc quy tắc nào thì góp ý luôn để mình chốt bản chính thức và đẩy khung code lên `main`:

- [ ] **Phần 2 (WPF UI):** Đã thống nhất bộ trạng thái và thông tin hiển thị.
- [ ] **Phần 3 (Client Queue):** Đã thống nhất endpoint, key `file` và cấu trúc JSON.
- [ ] **Phần 4 (Web API):** Đã thống nhất endpoint, giới hạn 50 MB và mã lỗi HTTP.
- [ ] **Phần 5 (File Storage):** Đã thống nhất quy tắc trùng tên `_1`, `_2` và dọn file lỗi.
- [ ] **Phần 6 (Testing):** Đã nắm quy tắc để lên bảng test case.