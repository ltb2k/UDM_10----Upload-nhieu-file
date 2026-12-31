# UDM_10 -- Upload Nhiều File (Multi-File Upload Application)

Đồ án môn học **Lập trình Ứng dụng Mạng** — Mã nhóm: **`NET_262702309_08`**

> Ứng dụng Desktop theo mô hình Client–Server cho phép người dùng chọn hoặc kéo thả và tải lên (upload) nhiều file đồng thời qua giao thức HTTP, hỗ trợ theo dõi trạng thái, tiến trình và tốc độ upload riêng cho từng file theo thời gian thực.

---

## 1. Thông tin chung

| Thuộc tính | Chi tiết |
| :--- | :--- |
| **Mã nhóm** | `NET_262702309_08` |
| **Mã & Tên đề tài** | `UDM_10` -- Upload nhiều file |
| **Repository** | [github.com/ltb2k/UDM_10----Upload-nhieu-file](https://github.com/ltb2k/UDM_10----Upload-nhieu-file) |
| **Công nghệ (Stack)** | `C#`, `.NET 10`, `WPF`, `ASP.NET Core Web API`, `HTTP` |
| **Video Demo** | `[Cập nhật link Video Demo — chế độ Public hoặc Unlisted, có âm thanh/chú thích]` |

---

## 2. Danh sách thành viên

| STT | Họ và Tên | GitHub Username | Email GitHub | Vai trò / Phân công |
| :---: | :--- | :--- | :--- | :--- |
| 1 | Nguyễn Thế Bình | [@NTBinh1206](https://github.com/NTBinh1206) | `binh92315@gmail.com` | `[Cập nhật: VD Nhóm trưởng / Backend]` |
| 2 | Ngô Phạm Đình Khang | [@KhangNgo06](https://github.com/KhangNgo06) | `ngophamdinhkhang44769@gmail.com` | `[Cập nhật: VD Frontend WPF]` |
| 3 | Dương Quốc Bảo | [@duongquocbao206](https://github.com/duongquocbao206) | `duongquocbao206@gmail.com` | `[Cập nhật: VD Backend API]` |
| 4 | Lý Thiên Bảo | [@ltb2k](https://github.com/ltb2k) | `lythienbao171@gmail.com` | `[Cập nhật: VD Xử lý mạng / Upload]` |
| 5 | Võ Khánh Phương | [@kphuongw](https://github.com/kphuongw) | `phuongvo220706@gmail.com` | `[Cập nhật: VD Kiểm thử / Tài liệu]` |
| 6 | Nguyễn Ngọc Sum | [@guyeu62](https://github.com/guyeu62) | `sumnguyen902@gmail.com` | `[Cập nhật: VD Frontend / Tài liệu]` |

*(Chi tiết bảng phân công công việc và tỷ lệ đóng góp xem trong thư mục `DOCX/`).*

---

## 3. Tính năng chính & Quy tắc nghiệp vụ (`UDM_10`)

### Tính năng cốt lõi
* [ ] **Client (WPF Desktop App):**
  * Giao diện trực quan cho phép **chọn file** (OpenFileDialog) hoặc **kéo thả (Drag & Drop)** một hoặc nhiều file vào khu vực upload.
  * Gửi nhiều file đồng thời lên Server qua giao thức HTTP (`multipart/form-data`).
  * Hiển thị **4 trạng thái riêng biệt** cho từng file: `Chờ (Pending)`, `Đang tải (Uploading)`, `Hoàn tất (Completed)`, `Lỗi (Failed)`.
  * Hiển thị **tiến trình (%)** và **tốc độ upload (KB/s hoặc MB/s)** riêng cho từng file theo thời gian thực.
  * **Cô lập lỗi:** Lỗi phát sinh ở một file (mất kết nối, vượt dung lượng, lỗi đọc file...) **không làm dừng** quá trình upload của các file còn lại.
* [ ] **Server (ASP.NET Core Web API):**
  * Tiếp nhận và xử lý đồng thời nhiều yêu cầu upload từ Client.
  * Kiểm tra tính hợp lệ của dữ liệu đầu vào (tên file, dung lượng, định dạng...).
  * Dữ liệu chưa truyền xong hoặc bị ngắt giữa chừng **không được công nhận là file hoàn chỉnh** (tự động dọn dẹp file tạm/lỗi).
  * Ghi log các sự kiện chính (kết nối, bắt đầu/hoàn tất upload, lỗi phát sinh) và giải phóng tài nguyên/stream/file ngay khi kết thúc hoặc gặp lỗi.

### Quy tắc nghiệp vụ công bố
* **Giới hạn số file upload đồng thời:** `[Cập nhật, VD: Tối đa 5 file upload song song cùng lúc; các file vượt quá sẽ nằm ở hàng đợi (Pending)]`.
* **Quy tắc xử lý file trùng tên trên Server:** `[Cập nhật, VD: Tự động đổi tên bằng cách thêm hậu tố đánh số (tenfile_1.ext, tenfile_2.ext) / Hoặc ghi đè / Hoặc từ chối và trả về mã lỗi]`.

### Giới hạn phạm vi (Out of Scope)
* Không bắt buộc hỗ trợ **Pause / Resume** (tạm dừng và tiếp tục upload giữa chừng) để tránh trùng phạm vi với đề tài `UDM_12`.
* Không xây dựng dưới dạng Web App; ứng dụng chạy độc lập trên Desktop (Windows).

---

## 4. Kiến trúc hệ thống & Giao tiếp mạng

### Mô hình kiến trúc
Hệ thống được xây dựng theo mô hình **Client–Server** chạy trên **2 tiến trình độc lập** (có thể triển khai trên cùng một máy hoặc 2 máy khác nhau trong mạng LAN), giao tiếp hoàn toàn qua mạng bằng giao thức **HTTP/HTTPS** (không mô phỏng bằng gọi hàm nội bộ).

```text
+---------------------------+     HTTP POST (multipart/form-data)      +---------------------------------+
|        WPF Client         | ---------------------------------------> |   ASP.NET Core Web API Server   |
|  - Drag & Drop / Chọn file|                                          |  - Validate & Tiếp nhận stream  |
|  - Quản lý hàng đợi       | <--------------------------------------- |  - Xử lý trùng tên & Lưu trữ    |
|  - Tiến trình & Tốc độ    |     HTTP Response (JSON / Status Code)   |  - Ghi Log & Dọn dẹp file lỗi   |
+---------------------------+                                          +---------------------------------+
```

### Quy ước Endpoint & Giao tiếp *(Cập nhật theo code thực tế)*

| Method | Endpoint | Mô tả |
| :---: | :--- | :--- |
| `GET` | `/api/health` | Kiểm tra trạng thái kết nối tới Server |
| `POST` | `/api/files/upload` | Tải lên file (`multipart/form-data`), trả về JSON trạng thái, tên file đã lưu, dung lượng hoặc thông báo lỗi |

### Cấu trúc thư mục

```text
UDM_10----Upload-nhieu-file/
├── Code/
│   ├── [TenProjectServer]/   # Mã nguồn ASP.NET Core Web API (Server)
│   ├── [TenProjectClient]/   # Mã nguồn ứng dụng Desktop WPF (Client)
│   └── [TenSolution].sln     # File Solution tổng hợp (nếu có)
├── DOCX/                     # Báo cáo đồ án (.docx, tối đa 15 trang) & bảng phân công
├── Extra/                    # Bằng chứng kiểm thử, hình ảnh minh họa, file test mẫu...
├── PPTX/                     # Slide thuyết trình báo cáo (.pptx)
├── .gitignore                # Loại trừ file build (bin/, obj/), cache và file cấu hình nhạy cảm
└── README.md                 # Tài liệu tổng quan và hướng dẫn sử dụng
```

---

## 5. Yêu cầu môi trường

* **Hệ điều hành:** Windows 10 / Windows 11 (bắt buộc cho ứng dụng Client WPF).
* **SDK:** [.NET 10 SDK](https://dotnet.microsoft.com/download).
* **IDE (Khuyến nghị):** Visual Studio phiên bản hỗ trợ .NET 10, cài đặt sẵn 2 workload:
  * `.NET desktop development`
  * `ASP.NET and web development`

---

## 6. Cấu hình hệ thống

Toàn bộ tham số kết nối mạng và lưu trữ đều được tách ra file cấu hình (không hard-code địa chỉ cho một máy duy nhất, không lưu password/secret/private key trong mã nguồn).

### Cấu hình Server (`Code/[TenProjectServer]/appsettings.json`)
| Tham số | Giá trị mẫu | Mô tả |
| :--- | :--- | :--- |
| `Urls` | `http://0.0.0.0:5000` | Địa chỉ IP và Port Server lắng nghe (`0.0.0.0` để cho phép kết nối qua LAN) |
| `UploadSettings:StoragePath` | `./Uploads` | Thư mục lưu trữ file sau khi upload thành công |
| `UploadSettings:MaxFileSizeMB` | `100` | Dung lượng tối đa cho phép trên mỗi file (MB) |
| `UploadSettings:DuplicatePolicy` | `AutoRename` | Quy tắc xử lý trùng tên (`AutoRename` / `Overwrite` / `Reject`) |

### Cấu hình Client (`Code/[TenProjectClient]/appsettings.json` hoặc giao diện Cài đặt)
| Tham số | Giá trị mẫu | Mô tả |
| :--- | :--- | :--- |
| `ServerUrl` | `http://localhost:5000` | Địa chỉ IP/Host và Port của Server (đổi thành IP LAN khi chạy trên 2 máy) |
| `MaxConcurrentUploads` | `5` | Số lượng file được phép upload song song tối đa |
| `TimeoutSeconds` | `120` | Thời gian chờ tối đa (timeout) cho mỗi tác vụ mạng |

---

## 7. Hướng dẫn cài đặt và chạy dự án

### Bước 1: Clone repository
```bash
git clone https://github.com/ltb2k/UDM_10----Upload-nhieu-file.git
cd UDM_10----Upload-nhieu-file
```

### Bước 2: Khởi chạy Server (chạy trước)
Mở terminal thứ nhất và chạy project Server:
```bash
cd Code/[TenProjectServer]
dotnet run
```
* Kiểm tra màn hình console xác nhận Server đã lắng nghe thành công tại địa chỉ cấu hình (ví dụ: `http://localhost:5000`).

### Bước 3: Khởi chạy Client (chạy trên tiến trình riêng)
Mở terminal thứ hai (hoặc chạy từ Visual Studio / trên máy thứ hai trong cùng mạng LAN):
```bash
cd Code/[TenProjectClient]
dotnet run
```
* **Kiểm tra kết nối:** Trên giao diện WPF Client, nhập/kiểm tra `ServerUrl` (nếu chạy khác máy trong LAN, thay `localhost` bằng IPv4 của máy chạy Server và đảm bảo Windows Firewall đã mở Port tương ứng).
* Thực hiện chọn hoặc kéo thả nhiều file và nhấn **Upload** để kiểm tra.

---

## 8. Yêu cầu kiểm thử & Quy định đồ án

### Kế hoạch kiểm thử
* **Functional Test:** Kiểm thử đầy đủ thao tác chọn/kéo thả nhiều file, theo dõi 4 trạng thái, tiến trình, tốc độ và quy tắc xử lý trùng tên.
* **Negative & Network Fault Test:** Kiểm thử dữ liệu không hợp lệ (file rỗng, vượt dung lượng, tên file đặc biệt) và kịch bản **ngắt kết nối đột ngột** (đảm bảo file lỗi không bị lưu thành file hoàn chỉnh và không làm dừng các file khác).
* **Stress / Performance Test:** Thực hiện đo đạc ở **ít nhất 2 mức tải khác nhau** (ví dụ: upload đồng thời 5 file nhỏ vs 10 file dung lượng lớn), ghi nhận các chỉ số đo (thời gian hoàn tất, tốc độ trung bình, tài nguyên CPU/RAM), cấu hình máy test và lưu bằng chứng trong thư mục `Extra/` và báo cáo `DOCX/`.

### Quy tắc làm việc trên Git
* Mỗi thành viên **bắt buộc commit bằng tài khoản GitHub cá nhân** đã đăng ký.
* Viết commit message rõ ràng, mô tả đúng nội dung thay đổi (ví dụ: `feat: thêm kéo thả file trên WPF`, `fix: xử lý đóng stream khi mất kết nối`); **tránh** các message chung chung như `update`, `fix`, `final`.
* Đảm bảo `.gitignore` hoạt động đúng, không commit thư mục `bin/`, `obj/`, file cache hoặc thông tin nhạy cảm.
* Duy trì tiến độ commit đều đặn hằng tuần (theo quy định môn học, 3 tuần liên tiếp không có tiến độ sẽ bị xem là không đạt).

### Tài liệu & Sản phẩm nộp bài
* **Báo cáo đồ án (`.docx`):** Lưu trong [`DOCX/`](./DOCX) (trình bày súc tích, **tối đa 15 trang**, đính kèm **link Video báo cáo cuối kỳ** trong đó từng thành viên trình bày phần việc và **hiển thị khuôn mặt**).
* **Slide thuyết trình (`.pptx`):** Lưu trong [`PPTX/`](./PPTX).
* **Đóng gói nộp trên Course:** Xóa toàn bộ file build/cache/sinh tự động trước khi nén theo định dạng `CourseCode-GroupCode-ProjectCode.7z`.