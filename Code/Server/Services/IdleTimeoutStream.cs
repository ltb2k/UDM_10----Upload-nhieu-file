
namespace Server.Services;

public sealed class IdleTimeoutStream(Stream inner, TimeSpan timeout) : Stream
{
    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken ct = default)
    {
        using var idle = CancellationTokenSource.CreateLinkedTokenSource(ct);
        idle.CancelAfter(timeout);

        try
        {
            return await inner.ReadAsync(buffer, idle.Token);
        }
        catch (OperationCanceledException)
            when (idle.IsCancellationRequested && !ct.IsCancellationRequested)
        {
            throw new UploadException(
                408,
                "UPLOAD_TIMEOUT",
                "Quá 60 giây không nhận được dữ liệu");
        }
        catch (IOException ex)
            when (ex is not BadHttpRequestException { StatusCode: 413 })
        {
            throw new UploadException(
                400,
                "INCOMPLETE_UPLOAD",
                "Upload bị gián đoạn");
        }
    }

    public override Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken ct) =>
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

    public override int Read(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    public override long Seek(long offset, SeekOrigin origin) =>
        throw new NotSupportedException();

    public override void SetLength(long value) =>
        throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();
}
