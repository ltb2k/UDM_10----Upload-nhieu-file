namespace Server.DTOs;

public sealed record UploadData(
    string OriginalFileName,
    string SavedFileName,
    long Size
);

public sealed record UploadResponse(
    string Code,
    string Message,
    UploadData Data
);