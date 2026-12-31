# GD1-07 — Tài liệu yêu cầu thống nhất UDM_10

**Phiên bản:** 0.2 — Bản tích hợp chờ nhóm rà soát. **Ngày tổng hợp:** 31/12/2026.

Tổng hợp GD1-01 đến GD1-06, gồm nội dung từ README, luồng sử dụng, danh sách chức năng bắt buộc, giới hạn/chính sách lỗi và yêu cầu/phạm vi. Các quyết định người dùng đã xác nhận trong cuộc trao đổi được ghi **Đã chốt** ngay tại nội dung tương ứng. Những dòng không có nhãn này không được hiểu là quyết định mới đã được người dùng duyệt.

Đây là tài liệu yêu cầu dự kiến, không phải báo cáo tính năng đã lập trình hoặc kết quả đã kiểm thử. Chưa xác nhận toàn bộ nhóm đã rà soát hoặc giai đoạn 1 đã hoàn tất. Bản tổng hợp này không tự sửa các tài liệu nguồn hay trạng thái Jira.

## 1. Thông tin chung và căn cứ

| Thuộc tính           | Nội dung                                                   |
| -------------------- | ---------------------------------------------------------- |
| Môn học              | Lập trình Ứng dụng Mạng                                    |
| Mã nhóm              | `NET_262702309_08`                                         |
| Mã đề tài            | `UDM_10`                                                   |
| Tên đề tài           | Upload nhiều file                                          |
| Repository           | https://github.com/ltb2k/UDM_10----Upload-nhieu-file       |
| Epic giai đoạn 1     | https://lythienbao171.atlassian.net/browse/UPLOAD-1        |
| Nền tảng theo README | C#, .NET 10; WPF client; ASP.NET Core Web API server; HTTP |
| Video demo           | Chưa có đường dẫn; bổ sung khi thực hiện                   |

**Đã chốt:** người dùng xác nhận README đã tổng hợp đầy đủ yêu cầu của giảng viên và dùng làm căn cứ chuẩn khi đối chiếu. Các placeholder và giá trị mẫu trong README không tự trở thành quyết định chính thức; giá trị được người dùng chốt sau đó được sử dụng thay thế trong tài liệu này.

### 1.1. Nguồn tổng hợp

| Tài liệu được cung cấp trong đợt rà soát         | Nội dung sử dụng                                                                                               |
| ------------------------------------------------ | -------------------------------------------------------------------------------------------------------------- |
| `README.md`                                      | Tổng quan, công nghệ, nhóm, cấu hình, hướng dẫn chạy, kiểm thử, Git và bài nộp                                 |
| `02-luong-su-dung.md`                            | Luồng thao tác, vòng đời, hàng đợi và ERR-01…ERR-11                                                            |
| `03-danh-sach-chuc-nang-bat-buoc.md`             | Bảy nhóm chức năng, đầu vào/hành vi/đầu ra/nghiệm thu                                                          |
| `05-gioi-han-file-va-chinh-sach-xu-ly-loi(1).md` | Chính sách giới hạn, tên trùng, timeout, lưu tạm, lỗi và JSON; nội dung dùng cho GD1-04 dù tiêu đề gốc ghi GD5 |
| `01-yeu-cau-va-pham-vi.md`                       | Yêu cầu đề bài, yêu cầu chung, bài nộp, 15 FR và phân loại phạm vi                                             |
| `06-Bang-tieu-chi-nghiem-thu.md`                 | 29 tiêu chí hiện hành; tích hợp đầy đủ vào mục 10                                                              |

Quy ước nguồn trong file phạm vi: ĐB = Basic Requirements của UDM_10; NHÓM = nhóm đề xuất/Jira; YC-Cn = ô Cn, sheet General Requirements; NB-Cn = ô Cn, sheet Yêu Cầu Nộp Bài Trên Course trong ProjectList_LTMang. Các trích dẫn này được giữ theo tài liệu nhóm, chưa phải kết quả đối chiếu trực tiếp file đề gốc trong lần tổng hợp này.

### 1.2. Thành viên theo README

| STT | Thành viên          | GitHub          | Email GitHub                    |
| --- | ------------------- | --------------- | ------------------------------- |
| 1   | Nguyễn Thế Bình     | NTBinh1206      | binh92315@gmail.com             |
| 2   | Ngô Phạm Đình Khang | KhangNgo06      | ngophamdinhkhang44769@gmail.com |
| 3   | Dương Quốc Bảo      | duongquocbao206 | duongquocbao206@gmail.com       |
| 4   | Lý Thiên Bảo        | ltb2k           | lythienbao171@gmail.com         |
| 5   | Võ Khánh Phương     | kphuongw        | phuongvo220706@gmail.com        |
| 6   | Nguyễn Ngọc Sum     | guyeu62         | sumnguyen902@gmail.com          |

Vai trò cụ thể còn để mẫu trong README; chưa có phân công chính thức từ phần đã cung cấp. Bảng phân công và tỷ lệ đóng góp dự kiến lưu trong `DOCX/`.

## 2. Mục tiêu và yêu cầu theo đề bài

Xây dựng ứng dụng GUI desktop cho phép chọn hoặc kéo thả nhiều file để upload lên server, theo dõi trạng thái, tiến trình và tốc độ riêng từng file. Các file được xử lý độc lập, lỗi của một file không làm dừng các file khác.

| Mã đề bài | Nội dung                                        | Nguồn                                  |
| --------- | ----------------------------------------------- | -------------------------------------- |
| R-01      | GUI, kéo thả một hoặc nhiều file để upload      | ĐB                                     |
| R-02      | Trạng thái riêng: chờ, đang tải, hoàn tất, lỗi  | ĐB                                     |
| R-03      | Tốc độ và tiến trình riêng từng file            | ĐB                                     |
| R-04      | Hàng đợi hoặc xử lý đồng thời; công bố giới hạn | ĐB                                     |
| R-05      | Một file lỗi không làm dừng các file khác       | ĐB                                     |
| R-06      | Có quy tắc xử lý tên trùng trên server          | ĐB                                     |
| R-07      | Không bắt buộc Pause/Resume, tránh trùng UDM_12 | ĐB; phạm vi đợt nộp được ghi tại mục 5 |

### Yêu cầu chung của môn học

| Nội dung                                                                    | Nguồn trong file phạm vi |
| --------------------------------------------------------------------------- | ------------------------ |
| Không làm Web App; giao tiếp qua mạng thật, không thay bằng gọi hàm nội bộ  | YC-C7, C9                |
| GUI thể hiện kết nối, xử lý, thành công/thất bại; không treo                | YC-C10                   |
| Không có lỗi chưa xử lý khiến ứng dụng dừng khi demo                        | YC-C11                   |
| Mô tả kiến trúc, protocol, port, message và vòng đời kết nối                | YC-C14, C15              |
| IP/port/tham số mạng cấu hình được; hai tiến trình client/server riêng      | YC-C16, C17              |
| Server kiểm tra dữ liệu và trả lỗi rõ                                       | YC-C18                   |
| Xử lý ngắt kết nối; một client lỗi không làm dừng server/client khác        | YC-C21                   |
| Timeout, giải phóng tài nguyên, không công nhận dữ liệu thiếu là hoàn chỉnh | YC-C22…C24               |
| Không để mật khẩu/khóa bí mật trong mã nguồn                                | YC-C26                   |
| Log server có thời gian, kết nối/ngắt kết nối, lỗi và thao tác chính        | YC-C27                   |

## 3. Kiến trúc, môi trường và cấu hình

Theo README, WPF client và ASP.NET Core Web API server chạy thành hai tiến trình độc lập, có thể trên cùng máy hoặc hai máy LAN. Mỗi file tương ứng một HTTP request, không giả lập mạng bằng lời gọi nội bộ.

| Method | Endpoint theo tài liệu | Nội dung                                                                                    |
| ------ | ---------------------- | ------------------------------------------------------------------------------------------- |
| GET    | `/api/health`          | Kiểm tra trạng thái server; cơ chế này có trong README, chưa được người dùng xác nhận riêng |
| POST   | `/api/files/upload`    | Nhận một file qua `multipart/form-data`, field `file`, trả JSON                             |

README có nhắc HTTP/HTTPS; các ví dụ hiện dùng HTTP. Chưa chốt HTTPS có nằm trong phạm vi triển khai hay không. Tài liệu có cụm kiểm tra định dạng nhưng chưa xác định có danh sách loại file cho phép hay không; không tự bổ sung chặn phần mở rộng.

Môi trường theo README: Windows 10/11 cho WPF; .NET 10 SDK; Visual Studio phiên bản hỗ trợ SDK, workload `.NET desktop development` và `ASP.NET and web development`.

### Cấu hình cần có

| Tham số                      | Giá trị/yêu cầu tổng hợp                                                           |
| ---------------------------- | ---------------------------------------------------------------------------------- |
| Địa chỉ lắng nghe server     | Cấu hình được; `http://0.0.0.0:5000` là ví dụ, không phải cổng đã chốt             |
| ServerUrl phía client        | Cấu hình hoặc nhập trên UI; localhost khi cùng máy, IP LAN khi khác máy            |
| Cổng mặc định                | Chưa chốt giữa các ví dụ 5000/5168; khi chạy phải dùng cùng giá trị hai phía       |
| Thư mục lưu                  | Ví dụ `./Uploads`; cần cấu hình được                                               |
| Dung lượng tối đa            | **Đã chốt:** `104857600` byte, tương đương 100 MiB; gọi 100 MB theo cách tính 1024 |
| Chính sách tên trùng         | **Đã chốt:** `AutoRename`, không ghi đè                                            |
| MaxConcurrentUploads         | **Đã chốt:** 3 request upload chưa kết thúc                                        |
| Timeout nhận dữ liệu         | **Đã chốt:** 60 giây không nhận thêm dữ liệu                                       |
| Timeout chờ phản hồi sau gửi | **Đã chốt:** 120 giây tính sau khi gửi hết file                                    |

Không sử dụng một tham số timeout chung để mặc định hủy mọi upload sau 60/120 giây. Giá trị timeout kết nối và cách ánh xạ vào cấu hình/mã nguồn sẽ được xác định khi thiết kế. Chưa chốt cách khóa/áp dụng thay đổi ServerUrl trong lúc đang upload.

## 4. Chức năng bắt buộc

Mã FR dưới đây giữ theo danh mục 15 FR của file phạm vi để có một danh mục làm việc; bảng đối chiếu cuối mục giữ liên kết với 7 FR của file chức năng. Việc chọn mã trình bày không phải xác nhận người dùng đã duyệt một hệ mã mới.

| Mã    | Chức năng và input       | Hành vi / output                                                                                                         | Cách kiểm tra đạt                                                                             |
| ----- | ------------------------ | ------------------------------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------------------- |
| FR-01 | Kéo thả một/nhiều file   | Thêm dòng với thông tin file; bỏ qua thư mục có thông báo                                                                | Kéo một file, nhiều file, file cùng thư mục; danh sách đúng, không crash                      |
| FR-02 | Chọn file bằng hộp thoại | Chọn nhiều file; Cancel giữ nguyên                                                                                       | Thử Open/Cancel và đối chiếu danh sách                                                        |
| FR-03 | Hiển thị thông tin file  | Tên, dung lượng, trạng thái; file mới chờ có tiến trình 0%                                                               | Đối chiếu file thực tế và từng dòng                                                           |
| FR-04 | Trạng thái riêng         | **Đã chốt:** Chờ → Đang tải → Hoàn tất/Lỗi; file sai hiển thị Lỗi, không vào queue thực thi; chờ xác nhận vẫn Đang tải   | Quan sát lượt hợp lệ, sai đầu vào và lỗi mạng; không nhầm trạng thái giữa file                |
| FR-05 | Hàng đợi và đồng thời    | **Đã chốt:** tối đa 3 request chưa kết thúc; giữ lượt đến phản hồi/lỗi; file thêm giữa đợt nối cuối và tự chạy khi trống | >=7 file đủ lớn; log xuyên suốt không vượt 3; không kẹt hoặc gửi lặp khi bấm nhiều lần        |
| FR-06 | Tiến trình/tốc độ        | Tính theo byte và thời gian, riêng từng file; UI không treo                                                              | Đối chiếu byte/% và tốc độ; công thức/đơn vị cần thống nhất khi thiết kế                      |
| FR-07 | Lỗi độc lập              | File không đọc được, mất mạng, server từ chối: lý do riêng; file khác tiếp tục                                           | Gây lỗi một file trong >=7 file, các file hợp lệ còn lại vẫn kết thúc                         |
| FR-08 | Lưu trên server          | Kiểm tra, lưu tạm, nhận đủ mới công bố file; lỗi thì xử lý tạm                                                           | So sánh toàn bộ byte file gốc/lưu; kiểm tra lỗi lưu và file dở dang                           |
| FR-09 | Xác nhận hoàn tất        | **Đã chốt:** chỉ Hoàn tất khi server xác nhận; hết 120 giây chờ sau gửi thì Lỗi, chưa biết kết quả lưu                   | Giả lập mất phản hồi sau khi server lưu; UI không báo Hoàn tất hoặc khẳng định chưa lưu       |
| FR-10 | Tên trùng                | **Đã chốt:** hậu tố `_1`, `_2`… an toàn khi đồng thời; trả tên thực tế                                                   | Hai file cùng tên khác nội dung đều lưu đúng, không ghi đè                                    |
| FR-11 | Trạng thái kết nối       | Hiển thị kết quả kiểm tra không chặn UI; GET health là phương án tài liệu                                                | Thử server chạy/dừng và kiểm tra lại sau phục hồi                                             |
| FR-12 | Kiểm tra dữ liệu         | Kiểm tra tên, đường dẫn, file và byte thực tế; **Đã chốt:** 0 byte từ chối, tối đa 104857600 byte                        | Test 0, 1, đúng giới hạn, vượt 1 byte, thiếu field và tên sai; kiểm tra server độc lập client |
| FR-13 | Timeout                  | **Đã chốt:** 60 giây bất hoạt nhận file; 120 giây chờ phản hồi sau gửi; hủy/giải phóng khi hết hạn                       | Dừng dữ liệu 60 giây; truyền đều >60 giây; mất phản hồi 120 giây; đối chiếu log               |
| FR-14 | Log                      | Thời gian, request/tác vụ, sự kiện, lỗi; không lộ bí mật                                                                 | Đối chiếu UI–request–log; kiểm tra lỗi, timeout và thành công                                 |
| FR-15 | Cấu hình mạng            | Địa chỉ/cổng thay đổi không sửa mã; client/server hai tiến trình thật                                                    | Chạy cấu hình khác và trên hai máy LAN                                                        |

### Đối chiếu mã với file danh sách chức năng

| Mã file `03-danh-sach-chuc-nang-bat-buoc` | Mã trong bản tổng hợp             |
| ----------------------------------------- | --------------------------------- |
| FR-01 — Thêm file GUI                     | FR-01/02/03 và phần đầu vào FR-12 |
| FR-02 — Trạng thái                        | FR-04                             |
| FR-03 — Hàng đợi                          | FR-05                             |
| FR-04 — Tiến trình/tốc độ/lỗi             | FR-06/07                          |
| FR-05 — Cô lập lỗi                        | FR-07                             |
| FR-06 — Lưu và tên trùng                  | FR-08/10/12                       |
| FR-07 — Gửi đủ và xác nhận                | FR-09                             |

Không áp dụng các nội dung cũ trong file chức năng về trạng thái thứ năm hoặc nhả lượt ngay sau gửi hết byte; chúng đã được thay bằng lựa chọn người dùng tại FR-04/05/09.

## 5. Phạm vi mở rộng và ngoài phạm vi

| Chức năng                                                 | Phân loại từ tài liệu và xác nhận hiện có                                               |
| --------------------------------------------------------- | --------------------------------------------------------------------------------------- |
| FR-01…FR-15                                               | Bắt buộc theo file phạm vi; phân biệt yêu cầu ĐB, yêu cầu chung và bổ sung nhóm ở nguồn |
| Đăng nhập                                                 | Mở rộng theo GD1-05, chưa có xác nhận riêng toàn bảng                                   |
| Lịch sử upload cho người dùng                             | Mở rộng theo GD1-05; khác log kỹ thuật bắt buộc                                         |
| Hủy upload từng file                                      | Mở rộng theo GD1-05; không thay thế timeout/mất mạng bắt buộc                           |
| Thử lại file lỗi                                          | Mở rộng theo GD1-05                                                                     |
| Xóa dòng chờ                                              | Mở rộng theo GD1-05; không phải xóa dữ liệu server                                      |
| Pause/Resume                                              | **Đã chốt:** ngoài phạm vi, không triển khai trong đợt nộp này                          |
| Tải xuống, xóa, đổi tên file server qua chức năng quản lý | Ngoài phạm vi theo GD1-05; không bao gồm tự đổi tên nội bộ lúc upload                   |
| Web/mobile                                                | Ngoài phạm vi theo tài liệu; sản phẩm người dùng là WPF desktop                         |

Mở rộng chỉ làm sau khi phần bắt buộc đạt; chức năng mở rộng lỗi/chưa xong không được làm hỏng phần bắt buộc. Nếu giảng viên bổ sung yêu cầu, chuyển mục liên quan sang bắt buộc, cấp mã phù hợp, ghi nguồn và đồng bộ tiêu chí kiểm thử.

## 6. Luồng sử dụng

### 6.1. Mở ứng dụng và nhập server

Hiển thị ô địa chỉ có thể lấy mặc định từ cấu hình, vùng kéo thả, nút Chọn file, Bắt đầu upload, trạng thái chung Sẵn sàng và danh sách trống. Khi khác máy, nhập IP LAN/cổng server; không dùng localhost để trỏ sang máy khác. URL trống/sai bị cảnh báo trước gửi.

### 6.2. Thêm file

Kéo một/nhiều file hoặc chọn qua hộp thoại; Cancel giữ nguyên danh sách. Mỗi file có dòng riêng, tên và dung lượng. Thư mục bị bỏ qua có thông báo, file hợp lệ đi cùng vẫn được thêm.

**Đã chốt:** file không hợp lệ vẫn hiện Lỗi kèm lý do, không được đưa vào hàng đợi thực thi. File thêm khi đang chạy nối cuối hàng đợi và tự xử lý khi có chỗ. Thời điểm kiểm tra và kiểm tra lại khi mở stream cần được thiết kế sao cho file bị xóa/khóa sau lúc thêm vẫn có lỗi rõ ràng.

### 6.3. Bắt đầu

Kiểm tra có file chờ và địa chỉ hợp lệ; kiểm tra sơ bộ file. **Đã chốt:** file phải lớn hơn 0 byte và không vượt 104857600 byte; tối đa 3 request chưa kết thúc. Có thể dùng cơ chế điều phối như SemaphoreSlim; chi tiết mã nguồn không phải chức năng đã có.

### 6.4. Truyền và theo dõi

Đọc/gửi bất đồng bộ, mỗi file có tiến trình/tốc độ riêng, vẫn thao tác cửa sổ được. **Đã chốt:** gửi hết byte vẫn Đang tải và giữ lượt trong lúc chờ phản hồi; không tự coi 100% byte là Hoàn tất. Giữ 4 trạng thái, có thể mô tả đang chờ server bằng thông tin phụ, không thêm trạng thái nghiệp vụ mới.

### 6.5. Nhận kết quả

Server kiểm tra lại, ghi tạm, nhận đủ thì lưu chính thức an toàn; **Đã chốt:** tên trùng tự đổi hậu tố, trả tên thực tế. Client chỉ Hoàn tất khi nhận xác nhận thành công hợp lệ. Khi thành công/lỗi, giải phóng lượt và tài nguyên để file tiếp theo chạy.

**Đã chốt:** sau gửi hết file, nếu 120 giây không nhận phản hồi thì Lỗi, ghi: **“Không nhận được xác nhận; chưa biết kết quả lưu trên server.”** Không suy ra server chưa lưu, không tự gửi lại gây trùng ngoài ý muốn.

## 7. Giới hạn, timeout và lưu trữ

### 7.1. Dung lượng và file rỗng

**Đã chốt:** `100 × 1024 × 1024 = 104857600 byte` là giới hạn. Khoảng hợp lệ `[1;104857600]`; bằng giới hạn chấp nhận, hơn 1 byte từ chối. File 0 byte bị từ chối.

Client kiểm tra sớm để báo lỗi; server kiểm tra bắt buộc độc lập, đếm byte thực tế và giới hạn dữ liệu ghi. Không chỉ tin Content-Length hoặc thông tin do client cung cấp. Giới hạn request HTTP cần xét cả phần bao multipart để file đúng giới hạn không bị từ chối nhầm; cấu hình cụ thể thuộc thiết kế.

### 7.2. Tên trùng

**Đã chốt:** giữ nguyên file cũ; file mới dùng `report_1.pdf`, `report_2.pdf`… Khi nhiều request cùng tên, cơ chế chọn/công bố tên phải bảo đảm không ghi đè. Tránh chỉ kiểm tra tồn tại rồi ghi mà không bảo vệ thao tác cuối.

Tên trùng xử lý thành công là `200 UPLOAD_SUCCESS`, không phải `409 FILE_EXISTS`. Loại quy tắc cũ trong GD1-04 rằng chỉ một request được thành công và các request khác phải bị từ chối. Chi tiết bảo đảm nguyên tử/chọn tên sẽ được thiết kế ở giai đoạn 2.

### 7.3. Timeout

**Đã chốt:** server hủy nếu không nhận thêm byte trong 60 giây; thời gian upload có thể vượt 60 giây nếu dữ liệu vẫn tới đều. Đóng stream và xử lý file tạm khi hủy.

**Đã chốt:** sau gửi hết file, client chờ phản hồi tối đa 120 giây; nếu hết hạn xử lý theo mục 6.5. Việc client ngừng chờ không bảo đảm server chưa lưu hoặc có thể hoàn tác file đã lưu.

### 7.4. Lưu an toàn

1. Kiểm tra request/tên/đường dẫn và dữ liệu đầu vào.
2. Tạo file tạm có tên riêng trong khu vực cho phép.
3. Đọc theo luồng, đếm byte, kiểm tra giới hạn và bất hoạt.
4. Lỗi thì đóng stream, dọn tạm; ghi log nếu bản thân thao tác dọn thất bại.
5. Nhận đủ thì đóng tạm, công bố file chính thức không ghi đè; khi trùng dùng hậu tố đã chốt.
6. Chỉ sau lưu thành công mới xác nhận về client.

Không công nhận file dở dang. Nếu server bị dừng đột ngột, có thể còn file tạm: chính sách thu gom khi khởi động lại và cách tránh xóa nhầm dữ liệu cần thiết kế, chưa phải cơ chế đã được người dùng chốt.

## 8. Nhánh lỗi và phản hồi

### 8.1. Các tình huống người dùng

| Mã luồng | Tình huống                             | Client                                                                                       | Server                                                                                    |
| -------- | -------------------------------------- | -------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------- |
| ERR-01   | Chưa có file chờ nhưng bấm bắt đầu     | Nhắc thêm file, không request                                                                | Không xử lý upload                                                                        |
| ERR-02   | Địa chỉ trống/sai cú pháp              | Cảnh báo, giữ file chờ                                                                       | Không request                                                                             |
| ERR-03   | Thả thư mục/đối tượng không phải file  | Bỏ qua có thông báo; vẫn thêm file hợp lệ                                                    | Không nhận dữ liệu không hợp lệ này                                                       |
| ERR-04   | Server không chạy/sai IP/cổng/firewall | Lỗi kết nối có giới hạn chờ, không crash                                                     | Có thể không nhận được kết nối                                                            |
| ERR-05   | Mất kết nối giữa khi gửi               | Lỗi riêng, giải phóng lượt                                                                   | Hủy/dọn tạm khi phát hiện; không công bố file dở                                          |
| ERR-06   | Timeout                                | **Đã chốt:** phân biệt 60 giây bất hoạt nhận với 120 giây chờ phản hồi; thông báo đúng lý do | Hủy/dọn phần đang lưu theo tình huống; không khẳng định đã xóa file chính thức nếu đã lưu |
| ERR-07   | File rỗng                              | **Đã chốt:** hiện Lỗi, không vào queue gửi                                                   | Nếu nhận thì `400 EMPTY_FILE`                                                             |
| ERR-08   | Vượt giới hạn                          | **Đã chốt:** giới hạn 104857600 byte; hiện Lỗi, không gửi                                    | Kiểm tra lại; `413 FILE_TOO_LARGE`, không công bố file                                    |
| ERR-09   | Thiếu field/tên/dữ liệu sai            | Hiện lý do của phản hồi, đúng dòng                                                           | `400 INVALID_REQUEST` hoặc mã đã thống nhất tương ứng                                     |
| ERR-10   | File client bị xóa/di chuyển/khóa      | Lỗi đọc riêng; nếu chưa mở được thì không bắt đầu truyền                                     | Không nhận hoặc xử lý ngắt nếu request đã bắt đầu                                         |
| ERR-11   | Đầy đĩa/thiếu quyền/lỗi I/O            | Hiện lỗi lưu, không Hoàn tất                                                                 | Đóng/dọn tạm, log; `500` và code tương ứng                                                |

Mỗi lỗi áp dụng riêng từng file, không làm dừng hàng đợi còn lại. Chỉ nhả lượt nếu tác vụ đã chiếm lượt; không đóng HttpClient dùng chung chỉ vì kết thúc một request.

### 8.2. Mã kết quả API

**Đã chốt:** dùng cấu trúc phản hồi và danh mục mã theo GD1-04, điều chỉnh phần tên trùng theo AutoRename.

| Code              | HTTP | Ý nghĩa / xử lý                                                          |
| ----------------- | ---- | ------------------------------------------------------------------------ |
| UPLOAD_SUCCESS    | 200  | Đã lưu hoàn chỉnh; trả tên gốc, tên lưu thực tế và số byte               |
| EMPTY_FILE        | 400  | File 0 byte bị từ chối                                                   |
| FILE_TOO_LARGE    | 413  | Vượt 104857600 byte; dừng và xử lý tạm                                   |
| UPLOAD_TIMEOUT    | 408  | Server không nhận dữ liệu mới 60 giây; phản hồi nếu kết nối còn cho phép |
| INCOMPLETE_UPLOAD | 400  | Dữ liệu thiếu; không công bố file; phản hồi nếu có thể                   |
| STORAGE_ERROR     | 500  | Không đủ dung lượng lưu trữ                                              |
| WRITE_ERROR       | 500  | Thiếu quyền hoặc lỗi ghi                                                 |
| INVALID_REQUEST   | 400  | Thiếu field/request sai                                                  |

`FILE_EXISTS/409` không còn là kết quả thông thường khi tên trùng vì đã chọn tự đổi tên. Timeout/mất kết nối phía client có thể không nhận được JSON nào; client vẫn phải xử lý đúng mà không chờ mã lỗi server.

Thành công:

```json
{
  "code": "UPLOAD_SUCCESS",
  "message": "Upload thành công.",
  "data": {
    "originalFileName": "report.pdf",
    "savedFileName": "report_1.pdf",
    "size": 1048576
  }
}
```

Lỗi:

```json
{
  "code": "FILE_TOO_LARGE",
  "message": "Dung lượng file vượt giới hạn 104857600 byte."
}
```

Client đọc status và code, hiển thị message phù hợp. Không gửi stack trace, đường dẫn tuyệt đối nội bộ, secret hoặc cấu hình nhạy cảm về client.

## 9. Trách nhiệm hai phía

| Nội dung          | Client                                                        | Server                                                                                            |
| ----------------- | ------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| Kích thước/rỗng   | Kiểm tra sớm, hiện lỗi                                        | Kiểm tra bắt buộc và byte thực tế                                                                 |
| Hàng đợi          | **Đã chốt:** 3 request chưa kết thúc, nối file mới cuối queue | Xử lý độc lập các request; giới hạn 3 được áp dụng ở client, không tự suy ra giới hạn toàn server |
| Tiến trình/tốc độ | Đo/cập nhật riêng, đúng luồng UI                              | Ghi log phục vụ đối chiếu                                                                         |
| Tên trùng         | Hiển thị savedFileName                                        | **Đã chốt:** tự đổi tên, không ghi đè                                                             |
| Timeout           | **Đã chốt:** chờ phản hồi sau gửi 120 giây                    | **Đã chốt:** nhận dữ liệu bất hoạt 60 giây                                                        |
| Lưu lỗi/mất mạng  | Không báo thành công, không kéo theo hủy file khác            | Không công bố file dở; xử lý tạm và log                                                           |
| Thành công        | **Đã chốt:** chỉ Hoàn tất sau xác nhận                        | Chỉ xác nhận sau lưu hoàn chỉnh                                                                   |

## 10. Bảng tiêu chí nghiệm thu giai đoạn 5

**Phụ thuộc:** GD1-02 đến GD1-05. Tất cả tiêu chí là **Dự kiến — chưa kiểm thử**. Phần này tích hợp đầy đủ đầu ra GD1-06; các liên kết FR dùng danh mục tại mục 4.

### 10.1. Môi trường, dữ liệu và cách đo

#### 10.1.1. Chuẩn bị

- Ghi commit/build client và server, phiên bản tài liệu yêu cầu, cấu hình giới hạn/timeout, ngày giờ và người chạy.
- Dùng thư mục/ổ thử riêng cho các ca lỗi quyền ghi, đầy đĩa hoặc dừng tiến trình; không gây lỗi trên dữ liệu thật.
- Chuẩn bị hai máy Windows trong cùng LAN: máy A server, máy B WPF; ghi CPU/RAM, Windows, .NET, IP/cổng và điều kiện mạng.
- Tạo file 0 byte, 1 byte, 10 MiB, 104857600 byte, 104857601 byte; ít nhất 7 file khác tên đủ lớn (ví dụ 7 file 80 MiB). Mỗi file có mô tả nội dung/tái tạo được.
- Với ca tên trùng, tạo nhiều file khác nội dung cùng tên trong các thư mục client riêng; ghi rõ thư mục server trước ca thử.
- Dùng dữ liệu đủ lớn hoặc giới hạn tốc độ trong môi trường thử có ghi cấu hình để quan sát queue/tiến trình. Không tăng dung lượng vượt giới hạn để kéo dài thời gian.
- Có ID tác vụ/request nối UI, log client, response và log server; có khả năng làm chậm phản hồi/dừng byte trong môi trường thử. Các khả năng này là chuẩn bị kiểm thử, không phải tính năng sản phẩm đã có.

#### 10.1.2. Quy tắc đối chiếu

- **Đồng thời:** với từng client, ghi BEGIN_REQUEST, BODY_SENT, RESPONSE_RECEIVED/REQUEST_FAILED. Tác vụ tính từ lúc bắt đầu request đến khi kết thúc xử lý response/lỗi; BODY_SENT chưa giảm bộ đếm. Log phải bao phủ toàn bộ đợt, không chỉ chụp một khoảnh khắc.
- **Nội dung:** so sánh toàn bộ byte file gốc và file chính thức, kèm số byte; không chỉ dựa vào tên hoặc dung lượng bằng nhau.
- **Tiến trình:** đối chiếu `100 × số byte file đã gửi / tổng byte file`; số byte đếm không gồm overhead multipart; UI cho phép làm tròn theo độ chính xác công bố trước chạy.
- **Tốc độ:** thiết kế phải công bố công thức (trung bình hoặc theo cửa sổ), mốc thời gian, đơn vị và làm tròn trước chạy; người kiểm tra tính lại đúng công thức trên log. Không tự coi một giá trị KB/s hiển thị là bằng chứng tốc độ đúng. Công thức chi tiết còn chờ thiết kế, không phải quyết định mới của người dùng.
- **Timeout:** server đo từ byte cuối thực nhận; client đo từ BODY_SENT. Đối chiếu mốc 60/120 giây bằng log timestamp, không tính từ lúc bấm bắt đầu. Độ trễ lịch tác vụ/độ chính xác log và dung sai cho phép phải được ghi trước chạy; chưa ghi thì chưa kết luận độ chính xác thời gian Đạt.
- **UI:** ghi video thao tác cuộn/di chuyển cửa sổ trong lúc truyền và lỗi; kết hợp log, không chỉ ảnh tĩnh. Chưa có ngưỡng độ trễ UI định lượng trong yêu cầu.

### 10.2. Bảng nghiệm thu

Các mã TC-01…TC-28 giữ mục đích chính của bảng dự kiến trước đây và đã cập nhật expected theo quyết định mới; TC-29 bổ sung việc thêm file giữa đợt. Đây là phiên bản hiện hành cho lần tổng hợp này; bảng cũ về Reject tên trùng/50 MB không dùng để đánh giá sản phẩm theo quyết định mới.

| Mã TC | Mã yêu cầu bắt buộc        | Chức năng                         | Điều kiện đầu vào                                                                                             | Bước kiểm tra                                                                                                                                | Kết quả mong đợi / điều kiện đạt                                                                                                                                                                                                                                                 | Bằng chứng cần lưu                                                                      | Trạng thái              |
| ----- | -------------------------- | --------------------------------- | ------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------- | ----------------------- |
| TC-01 | FR-01/02/03                | Thêm file qua GUI                 | Client danh sách trống; có file hợp lệ, nhiều file và thư mục                                                 | 1. Kéo một file rồi nhiều file. 2. Chọn nhiều file qua hộp thoại. 3. Bấm Cancel. 4. Thả thư mục cùng file hợp lệ                             | Mỗi file hiện đúng tên/dung lượng; file chờ 0%; Cancel giữ nguyên; thư mục bị bỏ qua có thông báo, file hợp lệ đi kèm vẫn được thêm; không crash                                                                                                                                 | Video các thao tác; danh mục file/số byte; ảnh danh sách trước/sau                      | Dự kiến — chưa kiểm thử |
| TC-02 | FR-08/09                   | Upload đúng nội dung              | Server chạy; file 10 MiB tên mới; biết nội dung gốc                                                           | 1. Upload từ WPF. 2. Ghi phản hồi. 3. Tìm file chính thức. 4. So sánh toàn bộ byte                                                           | Server lưu đúng toàn bộ byte/kích thước; trả `200 UPLOAD_SUCCESS` sau lưu; client Hoàn tất; tên/size phản hồi khớp; không còn file tạm của lượt thành công                                                                                                                       | Bản gốc/lưu hoặc dữ liệu tái tạo; kết quả so sánh byte; HTTP/log ID; ảnh UI             | Dự kiến — chưa kiểm thử |
| TC-03 | FR-04/05                   | 3 request với ít nhất 7 file      | >=7 file hợp lệ đủ lớn; cấu hình 3; log toàn bộ vòng đời                                                      | 1. Bắt đầu 7 file. 2. Ghi bộ đếm xuyên suốt đến hết. 3. Có một lượt cố ý chậm phản hồi nhưng dưới 120 giây. 4. Đối chiếu queue               | **Đã chốt:** không lúc nào >3 request chưa kết thúc/client; file gửi đủ nhưng chưa phản hồi vẫn chiếm lượt; file sau chạy khi có chỗ; không kẹt queue; mọi file hợp lệ kết thúc đúng                                                                                             | Video xuyên suốt; log BEGIN/BODY_SENT/RESPONSE/FAILED; bảng đếm theo thời gian          | Dự kiến — chưa kiểm thử |
| TC-04 | FR-04/09                   | Bốn trạng thái riêng              | Một lượt thành công, một file sai đầu vào, một lỗi mạng; response có thể làm chậm                             | 1. Theo dõi từ thêm file. 2. Chụp các mốc chuyển trạng thái. 3. Đối chiếu từng ID                                                            | **Đã chốt:** chỉ Chờ/Đang tải/Hoàn tất/Lỗi; chờ response vẫn Đang tải; input sai có dòng Lỗi; không lẫn file; chỉ Hoàn tất sau xác nhận                                                                                                                                          | Timeline UI–log theo ID; video/ảnh các nhánh                                            | Dự kiến — chưa kiểm thử |
| TC-05 | FR-06                      | Tiến trình riêng                  | Nhiều file đủ lớn; log byte file gửi, tổng byte, giá trị UI                                                   | 1. Upload. 2. Thu >=3 mốc trong lúc truyền mỗi file. 3. Tính lại phần trăm                                                                   | Giá trị từng file khớp tỷ lệ byte sau làm tròn công bố; trong 0–100 và không giảm trong cùng lượt; không cộng overhead; 100% không tự đổi Hoàn tất trước response                                                                                                                | Log byte/%/ID; bảng tính đối chiếu; video                                               | Dự kiến — chưa kiểm thử |
| TC-06 | FR-06                      | Tốc độ riêng                      | Công thức/đơn vị/cửa sổ đo được thiết kế ghi rõ; nhiều file đủ lớn; log byte và thời gian                     | 1. Lấy các mốc đo đồng bộ với UI. 2. Tính lại theo công thức đã công bố. 3. So sánh từng ID                                                  | Tốc độ khớp phép tính trong phạm vi làm tròn đã ghi; đơn vị rõ; không âm/NaN/vô hạn; không lấy tốc độ chung gán cho mọi file. Thiếu công thức thì Bị chặn phần đối chiếu                                                                                                         | Bản công thức; log byte/time/UI; bảng tính từng file                                    | Dự kiến — chưa kiểm thử |
| TC-07 | FR-04/12                   | File rỗng và biên nhỏ             | File 0 và 1 byte, tên mới; có công cụ gửi trực tiếp API                                                       | 1. Thêm cả hai qua UI. 2. Bắt đầu. 3. Gửi trực tiếp file 0 byte bỏ qua kiểm tra client                                                       | **Đã chốt:** file 0 có dòng Lỗi/lý do, không vào queue gửi; server trực tiếp trả `400 EMPTY_FILE`, không công bố file; file 1 byte được lưu đúng nếu hợp lệ                                                                                                                      | Video/UI; log không có request 0 byte từ WPF; HTTP trực tiếp; thư mục/so sánh byte      | Dự kiến — chưa kiểm thử |
| TC-08 | FR-04/12                   | Biên dung lượng                   | Hai file 104857600 và 104857601 byte; tên mới; cấu hình đúng; thử API trực tiếp                               | 1. Upload file bằng giới hạn. 2. Thêm file vượt qua UI. 3. Gửi file vượt trực tiếp tới server                                                | **Đã chốt:** đúng giới hạn được nhận/lưu đúng; vượt 1 byte có dòng Lỗi không gửi từ UI; server trực tiếp trả `413 FILE_TOO_LARGE`; không công bố file sai, xử lý tạm; request overhead không làm file đúng giới hạn bị từ chối                                                   | Số byte thực; cấu hình; HTTP; UI; log và thư mục; kết quả so sánh                       | Dự kiến — chưa kiểm thử |
| TC-09 | FR-08/10                   | Tên trùng với file có sẵn         | Có `report.pdf` nội dung A; client có cùng tên nội dung B, khác A                                             | 1. Ghi nội dung A trước thử. 2. Upload B. 3. Kiểm tra response/tên/thư mục và cả hai file                                                    | **Đã chốt:** file cũ nguyên vẹn; file B lưu hậu tố `_1` hoặc hậu tố trống kế tiếp; `200 UPLOAD_SUCCESS` và savedFileName đúng; không `409 FILE_EXISTS` chỉ vì tên trùng; UI Hoàn tất                                                                                             | Danh sách trước/sau; HTTP; log; đối chiếu byte A/B và ảnh UI                            | Dự kiến — chưa kiểm thử |
| TC-10 | FR-08/10                   | Tên trùng đồng thời               | Hai client có file khác nội dung cùng tên; server chưa có tên đó; các lượt còn lại hợp lệ                     | 1. Gửi chồng thời gian. 2. Thu response từng ID. 3. Đối chiếu toàn bộ file lưu                                                               | **Đã chốt:** cả hai lượt hợp lệ thành công, tên riêng theo hậu tố; mỗi response trỏ đúng nội dung; không ghi đè/mất file; không bắt buộc client nào thắng tên gốc                                                                                                                | Log timestamp hai phía; HTTP; thư mục và so sánh từng nội dung                          | Dự kiến — chưa kiểm thử |
| TC-11 | FR-07/11/13                | Server không chạy                 | Client có file hợp lệ; URL đúng cú pháp; server tắt; timeout kết nối đã được thiết kế ghi rõ                  | 1. Bấm bắt đầu. 2. Theo dõi đến khi lượt lỗi. 3. Kiểm tra UI và slot                                                                         | Lỗi kết nối/timeout có lý do, kết thúc theo thời hạn kết nối đã cấu hình; không Hoàn tất/crash/treo; giải phóng lượt. Không dùng mốc 120 giây sau gửi nếu chưa gửi xong; thiếu thời hạn kết nối thì ghi Bị chặn phần đo thời gian                                                | Cấu hình; bằng chứng server tắt; log client/queue; video                                | Dự kiến — chưa kiểm thử |
| TC-12 | FR-08/13                   | 60 giây bất hoạt nhận file        | Công cụ thử giữ kết nối mở, gửi dở rồi ngừng byte; log byte thực nhận server                                  | 1. Gửi một phần. 2. Ngừng dữ liệu không chủ động đóng kết nối. 3. Đo từ byte cuối. 4. Kiểm tra phản hồi/tạm                                  | **Đã chốt:** timeout ở mốc 60 giây bất hoạt theo độ chính xác/dung sai ghi trước chạy; hủy lượt, đóng stream, không công bố file dở; dọn tạm; `408 UPLOAD_TIMEOUT` nếu kênh còn nhận được response; client không Hoàn tất                                                        | Log byte cuối/sự kiện timeout; thông số đo; HTTP nếu có; thư mục sau thử                | Dự kiến — chưa kiểm thử |
| TC-13 | FR-13                      | Không nhầm timeout tổng           | File hợp lệ; giới hạn tốc độ thử để truyền >60 và >120 giây nhưng byte vẫn tới đều, khoảng cách luôn <60 giây | 1. Chạy upload chậm liên tục. 2. Theo dõi các khoảng nhận byte. 3. Chờ response thành công                                                   | Không hủy chỉ vì tổng thời gian truyền >60/120 giây; chưa bắt đầu đồng hồ chờ response trước BODY_SENT; nội dung đúng và Hoàn tất sau response                                                                                                                                   | Log byte/time, BODY_SENT/response; cấu hình tốc độ/timeout; so sánh byte                | Dự kiến — chưa kiểm thử |
| TC-14 | FR-07/08                   | Mất kết nối giữa lúc gửi          | File đủ lớn đang gửi dở; xác định byte chưa đủ; môi trường thử riêng                                          | 1. Ngắt kết nối. 2. Theo dõi hai phía. 3. Kiểm tra thư mục và tác vụ                                                                         | Client Lỗi riêng, không Hoàn tất; server không công bố file dở; xử lý tạm khi phát hiện; giải phóng lượt/stream; ứng dụng/server không crash                                                                                                                                     | Video thời điểm ngắt; log byte/request; kiểm tra file chính thức/tạm                    | Dự kiến — chưa kiểm thử |
| TC-15 | FR-04/09/13                | Mất phản hồi sau gửi/lưu          | Server thử có thể lưu xong nhưng trì hoãn/làm mất phản hồi; log BODY_SENT và lưu hoàn tất                     | 1. Upload. 2. Ngăn response tới client. 3. Theo dõi UI/slot đến hết chờ. 4. Kiểm tra file thực tế                                            | **Đã chốt:** trước hạn vẫn Đang tải/giữ lượt; hết 120 giây từ BODY_SENT thì Lỗi, nhả lượt, ghi “Không nhận được xác nhận; chưa biết kết quả lưu trên server.”; không tự Hoàn tất, không khẳng định chưa lưu, không tự gửi lại; file đã lưu không bị buộc xóa để giả lập thất bại | Log BODY_SENT/lưu/timeout; video UI; thư mục/byte; bằng chứng không có request gửi lại  | Dự kiến — chưa kiểm thử |
| TC-16 | FR-07/08/12                | Thiếu quyền và hết đĩa            | Môi trường thử riêng; có cách tạo hai tình huống lỗi độc lập                                                  | 1. Chạy ca thiếu quyền ghi. 2. Khôi phục rồi ca hết dung lượng. 3. Kiểm tra HTTP/UI/thư mục                                                  | Không thành công sai; lần lượt `500 WRITE_ERROR` và `500 STORAGE_ERROR` theo hợp đồng; client Lỗi đúng dòng; không file chính thức dở; dọn tạm hoặc log rõ nếu dọn thất bại                                                                                                      | Cách tạo lỗi; HTTP/log; UI; thư mục trước/sau                                           | Dự kiến — chưa kiểm thử |
| TC-17 | FR-05/07                   | Một file đọc lỗi không dừng queue | >=7 file; một file bị xóa/khóa sau khi thêm, trước lúc mở đọc; server chạy                                    | 1. Bắt đầu. 2. Gây lỗi đọc riêng. 3. Chờ cả hàng đợi kết thúc                                                                                | File lỗi hiển thị lý do; các file hợp lệ khác tiếp tục và thành công; không kẹt slot, không >3; file lỗi chưa mở/gửi không tạo request upload nội dung                                                                                                                           | Danh sách input; timeline queue; log request; video; kết quả từng file                  | Dự kiến — chưa kiểm thử |
| TC-18 | FR-05/07/12                | Một file bị server từ chối        | Đợt nhiều file; môi trường thử chỉ làm một request nhận lỗi, còn lại hợp lệ                                   | 1. Gửi đợt. 2. Tạo lỗi server cho một ID. 3. Chờ các file sau                                                                                | Lỗi gắn đúng dòng với status/code/message; không hủy file khác; queue tiếp tục; tài nguyên của lượt lỗi được giải phóng                                                                                                                                                          | Kịch bản gây lỗi/ID; HTTP/log queue; ảnh/video cuối                                     | Dự kiến — chưa kiểm thử |
| TC-19 | FR-06; YC-C10/C11          | UI không treo                     | Nhiều file đang truyền và có cả nhánh lỗi                                                                     | 1. Cuộn danh sách nhiều lần. 2. Di chuyển cửa sổ. 3. Theo dõi cập nhật cho đến kết thúc                                                      | UI nhận thao tác và vẽ lại, không Not Responding/crash; dữ liệu cập nhật đúng dòng; không có lỗi cập nhật UI sai luồng; không đặt ngưỡng độ trễ số mới khi chưa được duyệt                                                                                                       | Video liên tục có thao tác; log lỗi; cấu hình máy                                       | Dự kiến — chưa kiểm thử |
| TC-20 | FR-01/02/15; ERR-01/02     | Chưa có file và địa chỉ sai       | Danh sách trống; sau đó thêm file nhưng để URL trống/sai cú pháp                                              | 1. Bấm bắt đầu ở từng ca. 2. Sửa URL hợp lệ. 3. Thử lại                                                                                      | Nhắc đúng nguyên nhân; không request sai; file chờ không mất/không bị báo lỗi dữ liệu vì URL; sau sửa vẫn chạy được                                                                                                                                                              | Video/ảnh từng ca; log không request sai; cấu hình URL                                  | Dự kiến — chưa kiểm thử |
| TC-21 | FR-08/12                   | Request và tên không hợp lệ       | Request thiếu field `file`, multipart sai; tên chứa đường dẫn; quy tắc tên được thiết kế công bố              | 1. Gửi trực tiếp từng ca. 2. Kiểm tra HTTP và nơi lưu                                                                                        | Request sai từ chối `400 INVALID_REQUEST` theo hợp đồng; tên nguy hiểm bị từ chối hoặc làm sạch theo quy tắc đã công bố; tuyệt đối không ghi ngoài thư mục; không lộ stack trace/đường dẫn nội bộ. Chưa công bố quy tắc tên thì Bị chặn phần expected cụ thể                     | Bộ request/response; quy tắc tên; log và kiểm tra thư mục                               | Dự kiến — chưa kiểm thử |
| TC-22 | FR-08/09/15; YC-C9/C16/C17 | Hai máy trong LAN                 | Máy A server, B WPF; IP/cổng cấu hình được; mạng cho phép; có file thử                                        | 1. Nhập IP LAN A ở B. 2. Upload một file và đợt >=7 file. 3. Đối chiếu byte tại A. 4. Ghi cấu hình                                           | Giao tiếp mạng thật giữa hai tiến trình/hai máy; file đúng nội dung; UI nhận response đúng; đợt không >3/client; không sửa mã nguồn để đổi địa chỉ. Đây là ca bắt buộc, không đánh Đạt nếu chỉ thử localhost                                                                     | IP/cổng/cấu hình hai máy; video hai phía; log HTTP/queue; kết quả byte                  | Dự kiến — chưa kiểm thử |
| TC-23 | FR-11/15; YC-C10           | Kết nối và cấu hình               | Địa chỉ/cổng đã chọn cho đợt thử; cơ chế kiểm tra kết nối đã thiết kế; server bật/tắt được                    | 1. Kiểm tra khi bật. 2. Dừng server và kiểm tra. 3. Khởi động/kiểm tra lại. 4. Đổi cổng qua cấu hình, chạy lại                               | UI phản ánh kết quả kiểm tra gần nhất; phục hồi kiểm tra được; không treo; client/server đổi cấu hình không sửa mã. GET /api/health chỉ là phương án, chưa bắt buộc chi tiết nếu chưa duyệt                                                                                      | Cấu hình hai phía; log kiểm tra; HTTP nếu có; video                                     | Dự kiến — chưa kiểm thử |
| TC-24 | FR-08/14; YC-C23/C26/C27   | Log, tài nguyên và bí mật         | Có lượt thành công/lỗi/timeout; log bật; dữ liệu thử riêng                                                    | 1. Đối chiếu log theo ID. 2. Sau kết thúc kiểm tra file/stream không còn khóa ngoài ý muốn. 3. Rà response và mã nguồn/cấu hình đưa vào repo | Log có thời gian và thao tác/kết nối/lỗi liên quan; truy vết được; stream/tác vụ giải phóng; không đóng HttpClient dùng chung mỗi file; không secret trong mã/cấu hình commit, không lộ nội bộ qua response                                                                      | Log đã che dữ liệu nhạy cảm; kết quả kiểm tra khóa file; ghi nhận rà soát repo/response | Dự kiến — chưa kiểm thử |
| TC-25 | FR-05                      | Chống bắt đầu lặp                 | File chờ; một đợt đang hoạt động                                                                              | 1. Bấm bắt đầu nhiều lần trong lúc truyền/chờ response. 2. Theo dõi request theo ID                                                          | Không tạo lượt gửi trùng cho một tác vụ; không >3 request chưa kết thúc; không Hoàn tất/Lỗi lặp sai vòng đời                                                                                                                                                                     | Video; log ID request/tác vụ và thư mục cuối                                            | Dự kiến — chưa kiểm thử |
| TC-26 | FR-07/08/09/10/12          | Hợp đồng API                      | Schema/mã theo mục 7 và 8 của tài liệu này; ca thành công, rename và lỗi từ các TC khác                       | 1. Thu response thực. 2. Đối chiếu status/code/message/data. 3. Kiểm tra client đọc và hiển thị                                              | `200 UPLOAD_SUCCESS` chỉ sau lưu; data có originalFileName/savedFileName/size đúng; rename trả tên mới không báo FILE_EXISTS; lỗi có code/message/status tương ứng; không cần JSON khi mất mạng nhưng client vẫn xử lý được                                                      | Bộ response có ID; bảng đối chiếu schema; UI; log lưu/response                          | Dự kiến — chưa kiểm thử |
| TC-27 | YC-C30…C34; FR-05/06/07    | Hiệu năng hai mức tải             | Hai bộ tải khác nhau, ví dụ 7 file 10 MiB và 7 file 80 MiB; cùng cấu hình 3 và cùng môi trường                | 1. Chạy riêng từng mức. 2. Đo thời gian hoàn tất, tốc độ trung bình, CPU/RAM. 3. Ghi cấu hình và kiểm tra nội dung                           | Có dữ liệu đầy đủ ở >=2 mức; chức năng đúng/không >3; kết quả tái hiện được từ mô tả. Không tuyên bố đạt ngưỡng tốc độ/CPU/RAM chưa được yêu cầu                                                                                                                                 | Bộ dữ liệu; cấu hình máy/mạng; số đo/log; báo cáo so sánh                               | Dự kiến — chưa kiểm thử |
| TC-28 | FR-08; YC-C21/C24          | Server dừng đột ngột              | Môi trường thử riêng; file đang ghi tạm; chính sách dọn tồn dư được thiết kế trước thử                        | 1. Dừng tiến trình giữa chừng. 2. Khởi động lại. 3. Kiểm tra thư mục và hành vi client                                                       | Không file chính thức dở; client không Hoàn tất; tạm tồn dư xử lý theo chính sách thiết kế, không xóa nhầm file hoàn chỉnh/lượt khác. Chưa có chính sách thì Bị chặn phần dọn khởi động, không mặc định xóa được khi tiến trình đã dừng                                          | Video/timestamp dừng; log trước/sau; danh sách tạm/chính thức; tài liệu chính sách      | Dự kiến — chưa kiểm thử |
| TC-29 | FR-04/05                   | Thêm file giữa đợt                | 7 file đang xử lý, còn file chờ; thêm 2 file hợp lệ khác tên                                                  | 1. Bắt đầu đợt. 2. Khi đủ 3 request hoạt động, thêm 2 file. 3. Không bấm bắt đầu lần nữa. 4. Chờ hết                                         | **Đã chốt:** hai file nối cuối hàng đợi; tự chạy khi đến lượt/có chỗ; không chen trước file đã chờ, không vượt 3, không bị bỏ sót; có kết quả riêng                                                                                                                              | Video thêm; log thứ tự enqueue/start/end; danh sách cuối và file server                 | Dự kiến — chưa kiểm thử |

### 10.3. Ma trận bao phủ yêu cầu bắt buộc

| Mã FR bản tổng hợp | Nội dung                            | TC bao phủ                                             |
| ------------------ | ----------------------------------- | ------------------------------------------------------ |
| FR-01              | Kéo thả                             | TC-01, TC-20                                           |
| FR-02              | Hộp chọn file                       | TC-01, TC-20                                           |
| FR-03              | Thông tin file                      | TC-01, TC-02                                           |
| FR-04              | Trạng thái riêng                    | TC-04, TC-07, TC-15, TC-29                             |
| FR-05              | Hàng đợi/giới hạn                   | TC-03, TC-17, TC-18, TC-25, TC-29                      |
| FR-06              | Tiến trình/tốc độ/UI                | TC-05, TC-06, TC-19                                    |
| FR-07              | Lỗi riêng                           | TC-11, TC-14, TC-16, TC-17, TC-18, TC-26               |
| FR-08              | Lưu file                            | TC-02, TC-09, TC-10, TC-14, TC-16, TC-21, TC-22, TC-28 |
| FR-09              | Xác nhận hoàn tất                   | TC-02, TC-04, TC-15, TC-26                             |
| FR-10              | Tên trùng                           | TC-09, TC-10, TC-26                                    |
| FR-11              | Kết nối                             | TC-11, TC-23                                           |
| FR-12              | Kiểm tra dữ liệu                    | TC-07, TC-08, TC-16, TC-18, TC-21, TC-26               |
| FR-13              | Timeout                             | TC-11, TC-12, TC-13, TC-15                             |
| FR-14              | Log                                 | TC-24; log là bằng chứng nhiều TC khác                 |
| FR-15              | Cấu hình mạng                       | TC-20, TC-22, TC-23                                    |
| YC-C10/C11         | UI không treo/crash                 | TC-19 và các ca lỗi                                    |
| YC-C9/C16/C17      | Mạng thật, hai tiến trình, cấu hình | TC-22, TC-23                                           |
| YC-C21…C24         | Ngắt kết nối/tài nguyên/dữ liệu dở  | TC-14, TC-17, TC-24, TC-28                             |
| YC-C30…C34         | Kiểm thử chức năng/lỗi/hiệu năng    | TC-01…TC-29; riêng TC-27 hai mức tải                   |

### 10.4. Liên kết với bảy nhóm chức năng của GD1-03

| Mã ở file chức năng gốc       | Mã FR bản tổng hợp | TC tiêu biểu                             |
| ----------------------------- | ------------------ | ---------------------------------------- |
| FR-01 — Thêm file GUI         | FR-01/02/03/12     | TC-01, TC-07, TC-08, TC-20               |
| FR-02 — Trạng thái            | FR-04              | TC-04, TC-15                             |
| FR-03 — Hàng đợi              | FR-05              | TC-03, TC-25, TC-29                      |
| FR-04 — Tiến trình/tốc độ/lỗi | FR-06/07           | TC-05, TC-06, TC-18, TC-19               |
| FR-05 — Cô lập lỗi            | FR-07              | TC-17, TC-18                             |
| FR-06 — Lưu và tên trùng      | FR-08/10/12        | TC-02, TC-08, TC-09, TC-10, TC-16, TC-21 |
| FR-07 — Gửi đủ và xác nhận    | FR-09              | TC-04, TC-15, TC-26                      |

Hai mã FR giống nhau ở hai tài liệu không có nghĩa là cùng chức năng. Khi lập ticket/test case phải ghi đang dùng danh mục FR của bản tổng hợp.

### 10.5. Bằng chứng và mẫu ghi thực tế giai đoạn 5

Đường dẫn đề xuất: `Extra/NghiemThu/<dot-chay>/<TC-ID>/`. Đây là vị trí dự kiến, chưa xác nhận đã tạo trong repo. Lưu bằng chứng lần lỗi và lần kiểm tra lại riêng, không ghi đè.

| Trường                         | Nội dung cần điền                                          |
| ------------------------------ | ---------------------------------------------------------- |
| TC / lần chạy                  | TC-xx / lần n                                              |
| Mã FR                          | Theo bảng trên                                             |
| Người chạy / ngày giờ          | Điền khi thực thi                                          |
| Phiên bản                      | Commit/build hai phía, phiên bản yêu cầu và cấu hình       |
| Môi trường                     | Máy A/B, OS/.NET, IP/cổng, mạng, thư mục thử               |
| Dữ liệu                        | Tên, số byte, cách tạo; trạng thái thư mục trước chạy      |
| Tiền điều kiện và bước thực tế | Ghi cả cách tạo lỗi, giới hạn tốc độ, chậm response nếu có |
| Kết quả thực tế                | Chưa có; điền từ quan sát, không sao chép expected         |
| Bằng chứng                     | Link/path UI, log, HTTP, đối chiếu byte, đo thời gian      |
| Kết luận                       | Đạt / Không đạt / Bị chặn / Chưa kiểm thử                  |
| Lỗi và kiểm tra lại            | Ticket, bản sửa, lần chạy lại, người xác nhận              |

### 10.6. Điều kiện sử dụng và nghiệm thu

- Cả 15 FR có liên kết test; các tình huống người dùng yêu cầu được bao phủ. Bảng không thay checklist báo cáo/video/slide/đóng gói/hạn nộp.
- Giới hạn và expected đã khớp **quyết định GD1-04 người dùng xác nhận** trong bản tổng hợp: 104857600 byte, từ chối 0 byte, AutoRename, timeout bất hoạt 60 giây và chờ phản hồi 120 giây. Không khẳng định file GD1-04 gốc đã được chỉnh đồng bộ.
- Trước chạy, chốt các chi tiết thiết kế để làm oracle đo: công thức tốc độ/đơn vị/làm tròn, độ chính xác/dung sai timestamp, timeout kết nối, quy tắc tên không hợp lệ, cơ chế kiểm tra kết nối và dọn tạm sau khởi động. Chúng không làm thay đổi các giá trị nghiệp vụ đã chốt; thiếu điều kiện thì ghi Bị chặn phần liên quan.
- Một TC Đạt khi mọi kết quả mong đợi áp dụng đều đạt và có bằng chứng. Nếu sai bất kỳ điều kiện bắt buộc nào thì Không đạt; thiếu môi trường/định nghĩa/input thì Bị chặn; chưa chạy thì Chưa kiểm thử.
- Không coi tên trùng là lỗi, không dùng 50 MB/Reject từ bảng cũ, không nhả lượt ở BODY_SENT, không thêm trạng thái Chờ xác nhận.
- File 0 byte không vào queue gửi nhưng vẫn có dòng Lỗi trên UI; kiểm tra server bằng request trực tiếp là test riêng.
- Ca hai máy LAN là bắt buộc theo yêu cầu công việc; chỉ thử localhost không đủ kết luận Đạt.
- Giai đoạn 1 hoàn thành khi tài liệu/TC được rà soát và nhất quán; không cần giả lập rằng sản phẩm đã vượt test giai đoạn 5. Việc tạo bảng không tự chuyển task/Epic sang Done.

## 11. Kho mã nguồn, hướng dẫn chạy và quy tắc làm việc

| Vị trí     | Nội dung                                                                 |
| ---------- | ------------------------------------------------------------------------ |
| Code/      | Project server, client và solution                                       |
| DOCX/      | Báo cáo, bảng phân công/đóng góp; tài liệu yêu cầu nhóm đang lưu tại đây |
| Extra/     | Hình, sơ đồ, file thử và bằng chứng kiểm thử                             |
| PPTX/      | Slide                                                                    |
| README.md  | Tổng quan, phạm vi, cấu hình, hướng dẫn và link video                    |
| .gitignore | Loại bin/, obj/, cache, cấu hình nhạy cảm                                |

Tên project/solution còn là placeholder trong README; chưa xác nhận hướng dẫn hiện đã chạy được. Hướng dẫn dự kiến:

```bash
git clone https://github.com/ltb2k/UDM_10----Upload-nhieu-file.git
cd UDM_10----Upload-nhieu-file
```

Mở terminal chạy server trước trong `Code/<TenProjectServer>` bằng `dotnet run`, ghi địa chỉ lắng nghe. Mở terminal khác chạy WPF trong `Code/<TenProjectClient>` bằng `dotnet run` hoặc chạy từ Visual Studio. Các tên trong dấu `<...>` là chỗ cần thay sau khi dựng khung.

Client nhập đúng ServerUrl; khi LAN dùng IP máy server, cổng tương ứng và cấu hình firewall cho phép theo môi trường triển khai. Chọn/kéo file rồi upload. Cần cập nhật lệnh/path thật ở giai đoạn dựng khung, không công bố placeholder là hướng dẫn đã kiểm chứng.

Quy tắc Git theo tài liệu môn học: mỗi người commit bằng tài khoản cá nhân đã đăng ký; message rõ nội dung như `feat: ...`, `fix: ...`, không chỉ `update/final`; không commit build/cache/secret; duy trì tiến độ hằng tuần. Tài liệu ghi ba tuần liên tiếp không tiến độ là không đạt (YC-C45/C49).

## 12. Báo cáo, demo và bài nộp

| Nội dung          | Yêu cầu theo tài liệu                                                              | Nguồn                          |
| ----------------- | ---------------------------------------------------------------------------------- | ------------------------------ |
| Demo              | Đủ chức năng bắt buộc và ít nhất một lỗi                                           | YC-C37                         |
| Video demo        | Có âm thanh hoặc chú thích, link ở README; README dự kiến Public/Unlisted          | YC-C38/C39; README             |
| Phạm vi           | Công bố giới hạn và ngoài phạm vi                                                  | YC-C41                         |
| Báo cáo DOCX      | Tối đa 15 trang; đủ nội dung yêu cầu, có link video báo cáo                        | NB-C9; YC-C40; README          |
| Nội dung kỹ thuật | Kiến trúc, protocol/port/message, vòng đời kết nối, kết quả kiểm thử và bằng chứng | YC-C14/C15; tài liệu tổng quan |
| Slide             | File PPTX trong PPTX/                                                              | NB-C8                          |
| Phân công         | Công việc từng thành viên, đóng góp                                                | NB-C7; README                  |
| Video báo cáo     | Mỗi thành viên trình bày phần việc và hiện mặt                                     | NB-C11                         |
| Repo              | Link GitHub, README, .gitignore, Code/DOCX/Extra/PPTX                              | NB-C10; YC-C46…C48             |
| Đóng gói          | Xóa build/cache/sinh tự động, nén `CourseCode-GroupCode-ProjectCode.7z`            | NB-C5/C6/C12; README           |
| Hạn nộp           | Nộp trước hạn; chưa có ngày cụ thể trong tài liệu gửi                              | NB-C5                          |

Chưa có bảng điểm/trọng số trong tài liệu phạm vi; không tự đặt rubric. Cần xác nhận video demo và video báo cáo có dùng chung được không; không tự bỏ một yêu cầu. Theo README, chi tiết đóng góp nằm trong DOCX/.

## 13. Rà soát mâu thuẫn và các quyết định đã áp dụng

Bản này là bản tích hợp GD1-01…GD1-06 để rà soát kết thúc giai đoạn 1. Các nhãn **Đã chốt** được giữ tại nội dung liên quan, không tách thành một danh sách quyết định nghiệp vụ khác. Bảng dưới ghi cách giải quyết khác biệt giữa tài liệu cũ, không phải xác nhận người dùng đã duyệt mọi chi tiết còn mở.

| Khác biệt trong tài liệu nguồn                              | Cách xử lý trong bản tích hợp                                                                 | Yêu cầu / kiểm thử đối chiếu       |
| ----------------------------------------------------------- | --------------------------------------------------------------------------------------------- | ---------------------------------- |
| README mẫu 5 lượt; luồng/chức năng 3 lượt                   | Dùng 3 request chưa kết thúc/client; gồm thời gian chờ response                               | FR-05; TC-03/25/29                 |
| Bốn hay năm trạng thái                                      | Chỉ Chờ, Đang tải, Hoàn tất, Lỗi; chờ response vẫn Đang tải                                   | FR-04/09; TC-04/15                 |
| Gửi hết byte nhả lượt hay giữ lượt                          | Giữ đến response kết thúc hoặc lỗi                                                            | FR-05; TC-03/15                    |
| File không hợp lệ bị loại hay hiện trên UI                  | Giữ dòng Lỗi kèm lý do; không vào queue gửi                                                   | FR-04/12; TC-07/08                 |
| Dung lượng 50 MB hay mẫu 100 MB                             | Dùng 104857600 byte, nhận đúng biên, từ chối 0 và vượt biên                                   | FR-12; TC-07/08                    |
| Tên trùng: Reject hay AutoRename                            | AutoRename hậu tố, không ghi đè; bỏ expected 409/FILE_EXISTS cho trùng tên thông thường       | FR-10; TC-09/10/26                 |
| Một timeout chung hay nhiều giai đoạn                       | 60 giây không nhận byte mới ở server; 120 giây chờ response sau gửi ở client                  | FR-13; TC-12/13/15                 |
| Mất phản hồi sau gửi bị coi chắc chắn chưa lưu              | Báo Lỗi nhận xác nhận, kết quả lưu chưa rõ; không tự gửi lại                                  | FR-09; TC-15                       |
| File thêm giữa đợt chưa rõ cách chạy                        | Nối cuối và tự xử lý khi có chỗ                                                               | FR-05; TC-29                       |
| Pause/Resume là mở rộng hay ngoài phạm vi                   | Ngoài phạm vi đợt nộp                                                                         | Mục 5; không tạo tiêu chí bắt buộc |
| Hai bộ mã FR khác nhau                                      | Dùng 15 FR của bản tổng hợp và bảng nối bảy FR gốc; liên kết TC đầy đủ                        | Mục 4 và 10.3/10.4                 |
| T01…T23 chỉ là bảng tóm tắt; TC cũ còn chính sách trái nhau | Thay bảng tóm tắt bằng đầy đủ TC-01…TC-29 hiện hành trong mục 10; không chạy test theo bản cũ | Mục 10                             |

Trong phạm vi **bản tích hợp này**, các giá trị nghiệp vụ trên đã nhất quán giữa yêu cầu, luồng, chính sách, API và expected test. Các file gốc chưa tự được sửa; trước đóng giai đoạn phải đồng bộ chúng hoặc đánh dấu rõ được thay thế bởi phiên bản bản tích hợp đã được nhóm duyệt.

## 14. Vướng mắc còn lại và nơi xử lý

| Mã   | Nội dung còn mở                                                            | Ảnh hưởng / thời điểm cần giải quyết                                                                                  | Đầu việc liên quan |
| ---- | -------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------- | ------------------ |
| V-01 | HTTP hay phải hỗ trợ HTTPS; có giới hạn loại file không                    | Phạm vi giao tiếp/kiểm tra input; cần xác nhận trước thiết kế phần phụ thuộc, không tự thêm yêu cầu                   | GD1-01/03/04       |
| V-02 | Cho đổi ServerUrl khi đang chạy thế nào                                    | Đích đến của các file cùng đợt; chốt hành vi trước thiết kế UI/queue                                                  | GD1-02/03          |
| V-03 | Cổng mặc định và cơ chế kiểm tra kết nối                                   | Chọn cấu hình chung; xác nhận GET /api/health hay cơ chế tương đương trước đặc tả giao tiếp                           | GD1-02/03          |
| V-04 | Timeout khi chưa kết nối/chưa gửi xong                                     | Chưa có giá trị chốt ngoài hai mốc 60/120; cần quy định kết thúc khi lỗi kết nối để không kẹt slot                    | GD1-04             |
| V-05 | Tên không hợp lệ: từ chối hay làm sạch                                     | Bảo đảm phạm vi thư mục là bắt buộc; hành vi cụ thể cần chốt để TC-21 có expected duy nhất                            | GD1-04             |
| V-06 | Chính sách file tạm tồn dư khi khởi động lại                               | Không hứa xóa khi tiến trình đã dừng; cần yêu cầu phục hồi đủ rõ trước thiết kế storage; thuật toán thuộc giai đoạn 2 | GD1-04             |
| V-07 | Công thức/cửa sổ/đơn vị tốc độ và làm tròn; dung sai timestamp             | Chi tiết đo cần được công bố ở thiết kế và trước chạy TC-05/06/12/15, không thay giá trị nghiệp vụ đã chốt            | GD1-03/06          |
| V-08 | Các mục mở rộng khác chưa được người dùng xác nhận riêng toàn bảng         | Giữ nhãn theo GD1-05, không tự thêm vào bắt buộc; nhóm rà soát phạm vi trước duyệt bản cuối                           | GD1-05             |
| V-09 | Một hay hai video; ngày nộp; phân công cụ thể; rubric/trọng số nếu có      | Tổ chức và bài nộp; không tự suy ra từ placeholder. Chưa phải thiết kế thuật toán, nhưng cần có người theo dõi        | GD1-01/05/07       |
| V-10 | Chưa có bằng chứng nhóm duyệt và chưa xác minh hoàn thành tất cả phụ thuộc | Chặn xác nhận giai đoạn 1 hoàn tất; không dùng trạng thái Jira quan sát ở lượt trước làm trạng thái hiện tại          | GD1-01…GD1-07      |

V-07 về cách đo và các thuật toán cụ thể có thể được hoàn thiện trong giai đoạn thiết kế sau khi nhóm chốt đủ hành vi nghiệp vụ. Các điểm ảnh hưởng phạm vi/kiến trúc V-01…V-06 phải có quyết định hoặc phạm vi xử lý được nhóm chấp nhận trước khi mở phần thiết kế phụ thuộc; bản tổng hợp không tự duyệt thay nhóm.

## 15. Kiểm tra kết thúc giai đoạn 1

**Kết luận: CHƯA ĐÁNH DẤU HOÀN TẤT GIAI ĐOẠN 1.** Đã có đầu ra tích hợp để nhóm rà soát; chưa đủ bằng chứng đạt tất cả điều kiện đóng giai đoạn.

| Điều kiện                                                       | Kết quả tại thời điểm lập bản tích hợp                                                                         |
| --------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| Có tài liệu yêu cầu và danh sách bắt buộc/mở rộng/ngoài phạm vi | Đã tổng hợp trong mục 1…9 và 11…12                                                                             |
| Mỗi chức năng bắt buộc có cách kiểm tra                         | 15 FR có liên kết TC trong mục 10; một số chi tiết đo/tiền điều kiện còn phụ thuộc thiết kế được ghi rõ        |
| Giới hạn và chính sách lỗi thống nhất                           | Các quyết định người dùng đã xác nhận được áp dụng nhất quán trong bản này; chưa xác nhận các nguồn đã đồng bộ |
| Không còn điểm chưa thống nhất ảnh hưởng kiến trúc              | Chưa xác nhận; còn các vướng mắc mục 14                                                                        |
| Tài liệu được nhóm rà soát                                      | Chưa có bằng chứng duyệt phiên bản này                                                                         |
| GD1-01…GD1-06 đã hoàn thành                                     | Chưa xác minh trạng thái/biên bản hoàn thành hiện tại; việc có file không đồng nghĩa task Done                 |
| Bảng nghiệm thu sản phẩm đã chạy đạt                            | Chưa chạy và không phải điều kiện giả lập để đóng tài liệu giai đoạn 1; tất cả TC vẫn dự kiến                  |
| Được phép bắt đầu thiết kế và dựng khung giai đoạn 2            | Chỉ sau khi đủ điều kiện đóng giai đoạn 1 theo phụ thuộc đã yêu cầu                                            |

### 15.1. Trình tự chốt bản cuối

1. Nhóm rà soát 15 FR và các quyết định ghi Đã chốt; giải quyết hoặc xác định rõ phạm vi các mục còn ảnh hưởng thiết kế.
2. Cập nhật tài liệu nguồn/README/GD1-04/GD1-06 theo bản thống nhất, hoặc gắn ghi chú phiên bản bị thay thế để không có hai bộ quy tắc đang cùng hiệu lực.
3. Rà soát TC và đầu vào đo, bảo đảm mọi expected có căn cứ; không đổi TC dự kiến thành Đạt khi chưa kiểm thử.
4. Ghi người rà soát, phiên bản, ngày, ý kiến, link commit/PR/biên bản; xác nhận đầu ra và hoàn thành GD1-01…GD1-06.
5. Người có trách nhiệm duyệt phiên bản cuối và quyết định hoàn tất giai đoạn 1; sau đó mới bắt đầu thiết kế/dựng khung giai đoạn 2.

### 15.2. Mẫu ghi rà soát

| Đầu việc | Nội dung cần xác nhận                                                            | Người / ngày / bằng chứng         |
| -------- | -------------------------------------------------------------------------------- | --------------------------------- |
| GD1-01   | Yêu cầu giảng viên được nhận diện đầy đủ theo README người dùng xác nhận         | Chưa có xác nhận nhóm cho bản này |
| GD1-02   | Luồng, bốn trạng thái, slot, file thêm giữa đợt và lỗi                           | Chưa có xác nhận nhóm cho bản này |
| GD1-03   | Danh mục FR và liên kết mã gốc                                                   | Chưa có xác nhận nhóm cho bản này |
| GD1-04   | 104857600 byte, file rỗng, AutoRename, 60/120 giây, lỗi/API và vướng mắc còn lại | Chưa có xác nhận nhóm cho bản này |
| GD1-05   | Bắt buộc, mở rộng; Pause/Resume ngoài phạm vi                                    | Chưa có xác nhận nhóm cho bản này |
| GD1-06   | 29 TC, ma trận bao phủ, dữ liệu/bằng chứng dự kiến                               | Chưa có xác nhận nhóm cho bản này |
| GD1-07   | Nguồn đã đồng bộ, không còn vướng mắc kiến trúc, đủ phụ thuộc                    | Chưa duyệt đóng giai đoạn         |
