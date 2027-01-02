using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;
using Server.DTOs;
using Server.Interfaces;
using Server.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core.Features;
namespace Server.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController(IFileStorage storage) : ControllerBase
{
    private const long MaxFileBytes = 104_857_600;
    private const long MaxRequestBytes = MaxFileBytes + 1_048_576; // chừa chỗ cho header multipart

    [HttpPost("upload")]
    [RequestSizeLimit(MaxRequestBytes)]
    public async Task<IActionResult> Upload()
    {
        var ct = HttpContext.RequestAborted;
        var rate = HttpContext.Features.Get<IHttpMinRequestBodyDataRateFeature>();
if (rate != null) rate.MinDataRate = null;
        if (!MediaTypeHeaderValue.TryParse(Request.ContentType, out var mediaType)
            || !mediaType.MediaType.Equals("multipart/form-data", StringComparison.OrdinalIgnoreCase))
            return Invalid();

        var boundary = HeaderUtilities.RemoveQuotes(mediaType.Boundary).Value;
        if (string.IsNullOrEmpty(boundary))
            return Invalid();

        try
        {
            var body = new IdleTimeoutStream(Request.Body, TimeSpan.FromSeconds(60));
var reader = new MultipartReader(boundary, body);
            MultipartSection? section;

            while ((section = await reader.ReadNextSectionAsync(ct)) != null)
            {
                var disposition = FilePart(section);
                if (disposition == null)
                    continue;

                var rawName = disposition.FileNameStar.HasValue ? disposition.FileNameStar : disposition.FileName;
                var fileName = Path.GetFileName(HeaderUtilities.RemoveQuotes(rawName).Value);
                if (string.IsNullOrWhiteSpace(fileName))
                    return Invalid();

                // Đọc hết file thì kiểm tra không còn phần "file" nào khác
                var content = new UploadStream(section.Body, MaxFileBytes, async token =>
                {
                    MultipartSection? next;
                    while ((next = await reader.ReadNextSectionAsync(token)) != null)
                        if (FilePart(next) != null)
                            throw new UploadException(400, "INVALID_REQUEST", "Chỉ được gửi một file");
                });

                var result = await storage.SaveAsync(content, fileName, ct);

                return Ok(new UploadResponse(
                    "UPLOAD_SUCCESS",
                    "Tải lên thành công",
                    new UploadData(result.OriginalFileName, result.SavedFileName, result.Size)));
            }

            return Invalid();
        }
        catch (UploadException ex)
        {
            return Error(ex.Status, ex.Code, ex.Message);
        }
        catch (BadHttpRequestException ex) when (ex.StatusCode == 413)
        {
            return Error(413, "FILE_TOO_LARGE", "File vượt quá 100 MiB");
        }
    }

    private static ContentDispositionHeaderValue? FilePart(MultipartSection section) =>
        ContentDispositionHeaderValue.TryParse(section.ContentDisposition, out var d)
        && HeaderUtilities.RemoveQuotes(d.Name).Equals("file", StringComparison.Ordinal)
            ? d : null;

    private IActionResult Invalid() => Error(400, "INVALID_REQUEST", "Request không hợp lệ");

    private IActionResult Error(int status, string code, string message) =>
        StatusCode(status, new UploadErrorResponse(code, message));
}