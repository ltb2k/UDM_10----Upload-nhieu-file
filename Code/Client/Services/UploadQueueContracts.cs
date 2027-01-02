namespace Client.Services;

public enum UploadStatus { Pending, Uploading, Completed, Failed } // Chờ, Đang tải, Hoàn tất, Lỗi

public sealed record UploadResult(string SavedFileName);

public interface IUploadService
{
    /// Chỉ trả kết quả khi server đã xác nhận lưu file.
    /// Mọi lỗi (đọc file, mạng, HTTP, timeout) phải ném exception có Message để hiện cho người dùng.
    /// bytesSent: TỔNG số byte của file đã gửi (không tính header multipart).
    Task<UploadResult> UploadAsync(string filePath, IProgress<long> bytesSent);
}
public sealed record UploadUpdate(
    Guid Id,
    UploadStatus Status,
    long BytesSent = 0,
    int Percent = 0,
    string? SavedFileName = null,
    string? Error = null
);

public interface IUploadQueueManager
{
    /// Được gọi từ thread nền: ViewModel phải dùng Dispatcher.BeginInvoke khi cập nhật UI.
    event Action<UploadUpdate>? Updated;

    int ActiveCount { get; }

    /// Trả false nếu Id đã có hoặc kích thước không hợp lệ (khi đó có Updated với Failed).
    bool Enqueue(Guid id, string filePath, long size);

    void Start();
}