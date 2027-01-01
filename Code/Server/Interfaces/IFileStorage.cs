
using Server.Models;

namespace Server.Interfaces;

public interface IFileStorage
{
    Task<StoredFileResult> SaveAsync(
        Stream content,
        string originalFileName,
        CancellationToken cancellationToken
    );
}
 