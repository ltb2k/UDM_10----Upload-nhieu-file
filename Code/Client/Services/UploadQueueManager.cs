using System.IO;

namespace Client.Services;

// Gọi Enqueue và Start từ UI thread.
public sealed class UploadQueueManager : IUploadQueueManager
{
    private const int MaxConcurrent = 3;
    private const long MaxFileBytes = 104_857_600;

    private readonly IUploadService _uploadService;
    private readonly Action<string> _log;
    private readonly SemaphoreSlim _slots = new(MaxConcurrent);
    private readonly HashSet<Guid> _ids = new();
    private readonly List<UploadJob> _waiting = new(); // chờ bấm Start
    private int _unfinished;                           // file đã chạy nhưng chưa xong

    public event Action<UploadUpdate>? Updated;

    public int ActiveCount => MaxConcurrent - _slots.CurrentCount;

    public UploadQueueManager(IUploadService uploadService, Action<string>? log = null)
    {
        _uploadService = uploadService;
        _log = log ?? (message => System.Diagnostics.Debug.WriteLine(message));
    }

    public bool Enqueue(Guid id, string filePath, long size)
    {
        if (!_ids.Add(id)) return false;

        var job = new UploadJob(id, filePath, size);

        if (size <= 0 || size > MaxFileBytes)
        {
            Log("REJECT", job);
            Updated?.Invoke(new(id, UploadStatus.Failed, Error: $"File phải từ 1 đến {MaxFileBytes} byte."));
            return false;
        }

        Log("ENQUEUE", job);
        Updated?.Invoke(new(id, UploadStatus.Pending));

        if (_unfinished > 0) Run(job); // đang upload thì file mới tự chạy
        else _waiting.Add(job);

        return true;
    }

    public void Start()
    {
        foreach (var job in _waiting) Run(job);
        _waiting.Clear(); // bấm lại không gửi trùng
    }

    private void Run(UploadJob job)
    {
        Interlocked.Increment(ref _unfinished);
        _ = UploadAsync(job);
    }

    private async Task UploadAsync(UploadJob job)
    {
        await _slots.WaitAsync(); // tối đa 3 file cùng lúc

        long sentBytes = 0;
        var finished = false;
        var progress = new Progress<long>(bytes =>
        {
            if (finished) return;

            sentBytes = bytes;
            Updated?.Invoke(new(job.Id, UploadStatus.Uploading, bytes, job.PercentOf(bytes)));
            if (bytes == job.Size) Log("BODY_SENT", job); // vẫn giữ slot, chờ phản hồi
        });

        try
        {
            Log("START", job);
            Updated?.Invoke(new(job.Id, UploadStatus.Uploading));

            var result = await _uploadService.UploadAsync(job.FilePath, progress);

            finished = true;
            Log("RESPONSE", job);
            Updated?.Invoke(new(job.Id, UploadStatus.Completed, job.Size, 100, result.SavedFileName));
        }
        catch (Exception ex)
        {
            finished = true;
            Log("FAILED", job);
            Updated?.Invoke(new(job.Id, UploadStatus.Failed, sentBytes, job.PercentOf(sentBytes), Error: ex.Message));
        }
        finally
        {
            Interlocked.Decrement(ref _unfinished);
            _slots.Release(); // xong hay lỗi đều nhả đúng một lần
        }
    }

    private void Log(string action, UploadJob job) =>
        _log($"{DateTime.Now:HH:mm:ss.fff} {action} active={ActiveCount} file={Path.GetFileName(job.FilePath)}");

    private sealed record UploadJob(Guid Id, string FilePath, long Size)
    {
        public int PercentOf(long bytes) => (int)(bytes * 100 / Size);
    }
}