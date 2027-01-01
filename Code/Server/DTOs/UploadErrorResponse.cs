namespace Server.DTOs;

public sealed record UploadErrorResponse(
    string Code,
    string Message
);