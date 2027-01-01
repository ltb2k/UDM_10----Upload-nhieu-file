using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;
using Server.DTOs;
using Server.Interfaces;

namespace Server.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController(IFileStorage storage) : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> Upload()
    {
        var ct = HttpContext.RequestAborted;

        if (!MediaTypeHeaderValue.TryParse(Request.ContentType, out var mediaType)
            || !mediaType.MediaType.Equals("multipart/form-data", StringComparison.OrdinalIgnoreCase))
            return Invalid();

        var boundary = HeaderUtilities.RemoveQuotes(mediaType.Boundary).Value;
        if (string.IsNullOrEmpty(boundary))
            return Invalid();

        var reader = new MultipartReader(boundary, Request.Body);
        MultipartSection? section;

        while ((section = await reader.ReadNextSectionAsync(ct)) != null)
        {
            if (!ContentDispositionHeaderValue.TryParse(section.ContentDisposition, out var disposition)
                || !HeaderUtilities.RemoveQuotes(disposition.Name).Equals("file", StringComparison.Ordinal))
                continue;

            var rawName = disposition.FileNameStar.HasValue ? disposition.FileNameStar : disposition.FileName;
            var fileName = Path.GetFileName(HeaderUtilities.RemoveQuotes(rawName).Value);
            if (string.IsNullOrWhiteSpace(fileName))
                return Invalid();

            var result = await storage.SaveAsync(section.Body, fileName, ct);

            return Ok(new UploadResponse(
                "UPLOAD_SUCCESS",
                "Tải lên thành công",
                new UploadData(result.OriginalFileName, result.SavedFileName, result.Size)));
        }

        return Invalid();
    }

    private IActionResult Invalid() =>
        BadRequest(new UploadErrorResponse("INVALID_REQUEST", "Request không hợp lệ"));
}