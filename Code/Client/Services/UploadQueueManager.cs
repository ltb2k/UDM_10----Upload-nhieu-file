using System.IO;

namespace Client.Services;

public sealed class UploadQueueManager : IUploadQueueManager
{
    public const int MaxConcurrent = 3;
    public const long MaxFileBytes = 104_857_600;

    private readonly IUploadService _service;
    private readonly Action<string> _log;

    // _gate bảo vệ toàn bộ các biến bên dưới
    private readonly object _gate = new();
    private readonly Queue<Job> _pending = new();   // FIFO: file thêm sau chạy sau
    private readonly HashSet<Guid> _ids = new();    // chống thêm trùng
    private int _active;                            // số request chưa kết thúc
    private bool _running;                          // đang có một đợt upload
    private int _sequence;

    public event Action<UploadUpdate>? Updated;

    /// log được gọi trong khi đang giữ lock: chỉ ghi nhanh, không được gọi Dispatcher.Invoke.
    public UploadQueueManager(IUploadService service, Action<string>? log = null)
    {
        _service = service;
        _log = log ?? (line => System.Diagnostics.Debug.WriteLine(line));
    }

    public int ActiveCount
    {
        get { lock (_gate) return _active; }
    }

    public bool Enqueue(Guid id, string filePath, long size)
    {
        bool joinsBatch;
        lock (_gate)
        {
            if (!_ids.Add(id)) return false;
            joinsBatch = _running;
        }

        var job = new Job(id, filePath, size);
        var error = size <= 0 ? "File rỗng (0 byte)."
                  : size > MaxFileBytes ? $"File vượt quá giới hạn {MaxFileBytes} byte."
                  : null;
        if (error is not null)
        {
            Log("REJECT", job);
            Notify(new UploadUpdate(id, UploadStatus.Failed, Error: error));
            return false;
        }

        // Báo Pending trước khi vào hàng đợi, để Pending không đến sau Uploading
        Notify(new UploadUpdate(id, UploadStatus.Pending));

        List<Job> ready;
        lock (_gate)
        {
            _pending.Enqueue(job);
            // File thêm giữa đợt vẫn thuộc đợt đó, kể cả khi đợt vừa kết thúc trong lúc đang thêm
            if (joinsBatch) _running = true;
            Log("ENQUEUE", job);
            ready = TakeReady();
        }
        Launch(ready);
        return true;
    }

    public void Start()
    {
        List<Job> ready;
        lock (_gate)
        {
            if (_pending.Count == 0) return;
            _running = true;
            ready = TakeReady(); // bấm lặp: file đã lấy ra khỏi hàng đợi nên không gửi lại
        }
        Launch(ready);
    }

    // Chỉ gọi khi đang giữ _gate
    private List<Job> TakeReady()
    {
        var ready = new List<Job>();
        while (_running && _active < MaxConcurrent && _pending.Count > 0)
        {
            var job = _pending.Dequeue();
            _active++;
            Log("START", job);
            ready.Add(job);
        }
        return ready;
    }

    private void Launch(List<Job> jobs)
    {
        // Task.Run để việc mở/đọc file không chạy trên UI thread
        foreach (var job in jobs) _ = Task.Run(() => RunAsync(job));
    }

    private async Task RunAsync(Job job)
    {
        var progress = new JobProgress(this, job);
        var outcome = "FAILED";
        try
        {
            UploadUpdate final;
            try
            {
                Notify(new UploadUpdate(job.Id, UploadStatus.Uploading));
                var result = await _service.UploadAsync(job.Path, progress).ConfigureAwait(false);
                progress.Close();
                final = new UploadUpdate(job.Id, UploadStatus.Completed, job.Size, 100, result.SavedFileName);
                outcome = "RESPONSE";
            }
            catch (Exception ex) // lỗi của file này không được lan sang file khác
            {
                var sent = progress.Close();
                final = new UploadUpdate(job.Id, UploadStatus.Failed, sent, Percent(sent, job.Size), Error: ex.Message);
            }
            Notify(final);
        }
        finally
        {
            Release(job, outcome); // nơi DUY NHẤT nhả slot, chạy đúng một lần cho mỗi file
        }
    }

    private void Release(Job job, string outcome)
    {
        List<Job> ready;
        lock (_gate)
        {
            _active--;
            Log(outcome, job);
            ready = TakeReady();
            // Hết việc thì kết thúc đợt: file thêm sau đó chờ bấm Start
            if (_active == 0 && _pending.Count == 0) _running = false;
        }
        Launch(ready);
    }

    private void Notify(UploadUpdate update)
    {
        try { Updated?.Invoke(update); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Lỗi ở nơi nhận Updated: {ex}"); }
    }

    private void Log(string name, Job job)
    {
        lock (_gate)
        {
            try
            {
                _log($"{DateTime.Now:HH:mm:ss.fff} #{++_sequence:D3} {name,-9} " +
                     $"active={_active} id={job.Id.ToString("N")[..8]} file={Path.GetFileName(job.Path)}");
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Lỗi ghi log: {ex}"); }
        }
    }

    private static int Percent(long sent, long size) => (int)(sent * 100 / size);

    private sealed record Job(Guid Id, string Path, long Size);

    // Không dùng Progress<T> vì nó báo bất đồng bộ, có thể đến sau Completed/Failed
    private sealed class JobProgress(UploadQueueManager owner, Job job) : IProgress<long>
    {
        private readonly object _sync = new();
        private long _sent;
        private bool _closed;

        public void Report(long value)
        {
            lock (_sync)
            {
                value = Math.Min(value, job.Size);
                if (_closed || value <= _sent) return; // tiến trình không lùi
                _sent = value;

                // 100% vẫn là Uploading và vẫn giữ slot cho đến khi có phản hồi
                owner.Notify(new UploadUpdate(job.Id, UploadStatus.Uploading, value, Percent(value, job.Size)));
                if (value == job.Size) owner.Log("BODY_SENT", job);
            }
        }

        public long Close()
        {
            lock (_sync)
            {
                _closed = true;
                return _sent;
            }
        }
    }
}