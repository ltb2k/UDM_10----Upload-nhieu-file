
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class FakeFileStorage : IFileStorage
{
    public async Task<StoredFileResult> SaveAsync(
        Stream content,
        string originalFileName,
        CancellationToken cancellationToken)
    {
        byte[] buffer = new byte[81920];

        long totalBytes = 0;

        int bytesRead;

        while ((bytesRead = await content.ReadAsync(
            buffer.AsMemory(0, buffer.Length),
            cancellationToken)) > 0)
        {
            totalBytes += bytesRead;
        }

        return new StoredFileResult(
            originalFileName,
            originalFileName,
            totalBytes
        );
    }
}
