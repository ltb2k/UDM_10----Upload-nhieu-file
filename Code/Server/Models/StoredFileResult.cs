
namespace Server.Models;

public sealed record StoredFileResult(
    string OriginalFileName,
    string SavedFileName,
    long Size
);
