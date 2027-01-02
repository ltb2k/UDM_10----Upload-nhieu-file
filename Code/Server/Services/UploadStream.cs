namespace Server.Services;

public sealed class UploadException(int status, string code, string message) : Exception(message)
{
    public int Status { get; } = status;
    public string Code { get; } = code;
}

public sealed class UploadStream(Stream inner, long maxBytes, Func<CancellationToken, Task> onEnd) : Stream
{
    private long _total;
    private bool _ended;

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default)
    {
        if (_ended || buffer.Length == 0) return 0;

        var n = await inner.ReadAsync(buffer, ct);
        _total += n;

        if (_total > maxBytes)
            throw new UploadException(413, "FILE_TOO_LARGE", "File vượt quá 100 MiB");

        if (n == 0)
        {
            if (_total == 0)
                throw new UploadException(400, "EMPTY_FILE", "File rỗng");

            await onEnd(ct);
            _ended = true;
        }

        return n;
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken ct) =>
        ReadAsync(buffer.AsMemory(offset, count), ct).AsTask();

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}