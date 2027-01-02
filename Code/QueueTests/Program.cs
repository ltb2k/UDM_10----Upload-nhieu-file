using System.Collections.Concurrent;
using Client.Services;

const long Size = FakeUpload.Size;

if (args.Contains("demo"))
{
    await Demo();
    return 0;
}

var failures = 0;

await Test("7 file: không quá 3, gửi đủ byte vẫn giữ slot", async () =>
{
    var s = new Setup();
    s.Add(7);
    Check(s.Fake.Calls.IsEmpty, "chưa Start mà đã gửi");
    s.Queue.Start();
    await Until(() => s.Fake.Calls.Count == 3);
    await Task.Delay(100);
    Check(s.Fake.Calls.Count == 3 && s.Queue.ActiveCount == 3, "đã nhả slot khi chưa có phản hồi");
    await Until(() => s.Last.Values.Count(u => u is { Status: UploadStatus.Uploading, Percent: 100 }) == 3);
    await s.FinishAll(7);
    Check(s.Fake.Max == 3, $"max={s.Fake.Max}");
    Check(s.Count(UploadStatus.Completed) == 7, "chưa hoàn tất đủ");
    Check(s.Last.All(p => p.Value.SavedFileName == "saved-" + s.Names[p.Key]), "kết quả gắn sai Id");
});

await Test("một file lỗi, các file khác vẫn chạy", async () =>
{
    var s = new Setup();
    s.Add(7);
    s.Queue.Start();
    await Until(() => s.Fake.Calls.Count == 3);
    s.Fake.Finish("f1", new InvalidOperationException("Server từ chối"));
    await Until(() => s.Fake.Calls.Count == 4);
    await s.FinishAll(7);
    Check(s.Count(UploadStatus.Completed) == 6 && s.Count(UploadStatus.Failed) == 1, "sai kết quả");
});

await Test("thêm file giữa đợt: tự chạy, xếp cuối", async () =>
{
    var s = new Setup();
    s.Add(5);
    s.Queue.Start();
    await Until(() => s.Fake.Calls.Count == 3);
    s.Add(2, from: 6);
    for (var i = 1; i <= 4; i++)
    {
        s.Fake.Finish("f" + i);
        await Until(() => s.Fake.Calls.Count == 3 + i);
    }
    await s.FinishAll(7);
    Check(string.Join(",", s.Fake.Calls) == "f1,f2,f3,f4,f5,f6,f7", "sai thứ tự");
});

await Test("bấm Start nhiều lần không gửi trùng", async () =>
{
    var s = new Setup();
    s.Add(7);
    s.Queue.Start();
    s.Queue.Start();
    await Until(() => s.Fake.Calls.Count == 3);
    s.Queue.Start();
    await s.FinishAll(7);
    Check(s.Fake.Calls.Count == 7 && s.Fake.Calls.Distinct().Count() == 7, "gửi trùng");
});

await Test("biên kích thước và Id trùng", async () =>
{
    var s = new Setup();
    Check(!s.Queue.Enqueue(Guid.NewGuid(), "zero", 0), "nhận file 0 byte");
    Check(!s.Queue.Enqueue(Guid.NewGuid(), "big", 104_857_601), "nhận file quá lớn");
    var id = Guid.NewGuid();
    Check(s.Queue.Enqueue(id, "one", 1), "từ chối 1 byte");
    Check(!s.Queue.Enqueue(id, "one", 1), "nhận Id trùng");
    Check(s.Queue.Enqueue(Guid.NewGuid(), "max", 104_857_600), "từ chối đúng giới hạn");
    Check(s.Count(UploadStatus.Failed) == 2, "không báo lỗi về ViewModel");
    s.Queue.Start();
    await Until(() => s.Fake.Calls.Count == 2);
    Check(!s.Fake.Calls.Contains("zero") && !s.Fake.Calls.Contains("big"), "đã gửi file không hợp lệ");
});

await Test("đợt xong rồi thêm file: chờ bấm Start", async () =>
{
    var s = new Setup();
    s.Add(1);
    s.Queue.Start();
    await s.FinishAll(1);
    await Until(() => s.Queue.ActiveCount == 0);
    s.Add(1, from: 2);
    await Task.Delay(100);
    Check(s.Fake.Calls.Count == 1, "tự chạy khi đợt đã xong");
    s.Queue.Start();
    await s.FinishAll(2);
});

await Test("300 file, lỗi xen kẽ: không kẹt", async () =>
{
    var s = new Setup();
    s.Fake.AutoFinish = true;
    s.Add(150);
    s.Queue.Start();
    s.Add(150, from: 151);
    await Until(() => s.Count(UploadStatus.Completed) + s.Count(UploadStatus.Failed) == 300);
    await Until(() => s.Queue.ActiveCount == 0);
    Check(s.Fake.Max <= 3 && s.Fake.Calls.Distinct().Count() == 300 && s.Fake.Calls.Count == 300, "sai giới hạn/số lần gửi");
});

Console.WriteLine(failures == 0 ? "TẤT CẢ ĐẠT" : $"{failures} ca KHÔNG ĐẠT");
return failures == 0 ? 0 : 1;

async Task Test(string name, Func<Task> body)
{
    try { await body(); Console.WriteLine("ĐẠT   " + name); }
    catch (Exception ex) { failures++; Console.WriteLine($"LỖI   {name}: {ex.Message}"); }
}

static void Check(bool ok, string message)
{
    if (!ok) throw new Exception(message);
}

static async Task Until(Func<bool> condition)
{
    var end = DateTime.UtcNow.AddSeconds(5);
    while (!condition())
    {
        if (DateTime.UtcNow > end) throw new TimeoutException("chờ quá 5 giây (hàng đợi bị kẹt?)");
        await Task.Delay(5);
    }
}

// 7 file giả, file3 bị lỗi: dùng để quay video và lấy log
static async Task Demo()
{
    var fake = new FakeUpload { AutoFinish = true, DelayMs = 1500, FailName = "file3" };
    var queue = new UploadQueueManager(fake, Console.WriteLine);
    var done = 0;
    queue.Updated += u =>
    {
        if (u.Status is UploadStatus.Completed or UploadStatus.Failed) Interlocked.Increment(ref done);
    };
    for (var i = 1; i <= 7; i++) queue.Enqueue(Guid.NewGuid(), $"file{i}", Size);
    queue.Start();
    queue.Start();
    while (Volatile.Read(ref done) < 7 || queue.ActiveCount > 0) await Task.Delay(50);
}

class Setup
{
    public FakeUpload Fake { get; } = new();
    public UploadQueueManager Queue { get; }
    public ConcurrentQueue<string> Log { get; } = new();
    public ConcurrentDictionary<Guid, UploadUpdate> Last { get; } = new();
    public ConcurrentDictionary<Guid, string> Names { get; } = new();

    public Setup()
    {
        Queue = new UploadQueueManager(Fake, Log.Enqueue);
        // Console không có UI thread nên tiến trình có thể đến trễ: không ghi đè trạng thái cuối
        Queue.Updated += u => Last.AddOrUpdate(u.Id, u, (_, old) =>
            old.Status is UploadStatus.Completed or UploadStatus.Failed ? old : u);
    }

    public void Add(int count, int from = 1)
    {
        for (var i = from; i < from + count; i++)
        {
            var id = Guid.NewGuid();
            Names[id] = "f" + i;
            Queue.Enqueue(id, "f" + i, FakeUpload.Size);
        }
    }

    public int Count(UploadStatus status) => Last.Values.Count(u => u.Status == status);

    public async Task FinishAll(int total)
    {
        var end = DateTime.UtcNow.AddSeconds(5);
        while (Count(UploadStatus.Completed) + Count(UploadStatus.Failed) < total)
        {
            foreach (var name in Fake.Calls) Fake.Finish(name);
            if (DateTime.UtcNow > end) throw new TimeoutException("hàng đợi không chạy hết");
            await Task.Delay(5);
        }
    }
}

// Upload giả: gửi đủ byte ngay, rồi chờ "phản hồi" do test điều khiển
class FakeUpload : IUploadService
{
    public const long Size = 1000;
    public bool AutoFinish;
    public int DelayMs;
    public string? FailName;
    public int Max;
    private int _current;
    private readonly ConcurrentDictionary<string, TaskCompletionSource> _responses = new();

    public ConcurrentQueue<string> Calls { get; } = new();

    public async Task<UploadResult> UploadAsync(string filePath, IProgress<long> bytesSent)
    {
        var now = Interlocked.Increment(ref _current);
        lock (_responses) Max = Math.Max(Max, now);
        var response = Response(filePath);
        Calls.Enqueue(filePath);
        try
        {
            bytesSent.Report(Size);
            if (AutoFinish)
            {
                await Task.Delay(DelayMs > 0 ? DelayMs : Random.Shared.Next(3));
                if (filePath == FailName || (FailName is null && filePath.EndsWith('7')))
                    throw new InvalidOperationException("Lỗi giả lập");
            }
            else await response.Task;
            return new UploadResult("saved-" + filePath);
        }
        finally { Interlocked.Decrement(ref _current); }
    }

    public void Finish(string name, Exception? error = null)
    {
        if (error is null) Response(name).TrySetResult();
        else Response(name).TrySetException(error);
    }

    private TaskCompletionSource Response(string name) =>
        _responses.GetOrAdd(name, _ => new(TaskCreationOptions.RunContinuationsAsynchronously));
}