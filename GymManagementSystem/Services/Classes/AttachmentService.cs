using GymManagementSystem.Services.Interfaces;

namespace GymManagementSystem.Services.Classes;

public class AttachmentService(IWebHostEnvironment env, ILogger<AttachmentService> logger) : IAttachmentService
{
    public const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

    public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName,
        CancellationToken ct = default)
    {
        if (fileStream is null || !fileStream.CanRead || !fileStream.CanSeek ||
            fileStream.Length == 0 || fileStream.Length > MaxFileSize ||
            string.IsNullOrWhiteSpace(fileName) || !IsSimpleName(folderName))
        {
            logger.LogWarning("Rejected empty, oversized or invalid attachment.");
            return null;
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            logger.LogWarning("Rejected unsupported attachment extension.");
            return null;
        }

        string? path = null;
        try
        {
            // Treat the extension as untrusted: check the PNG or JPEG signature too.
            var header = new byte[8];
            fileStream.Position = 0;
            var count = await fileStream.ReadAtLeastAsync(header, header.Length, false, ct);
            var valid = extension == ".png"
                ? count == 8 && header.AsSpan().SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
                : count >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff;
            if (!valid)
            {
                logger.LogWarning("Rejected attachment whose bytes do not match its image type.");
                return null;
            }
            fileStream.Position = 0;

            var folder = GetFolderPath(folderName);
            Directory.CreateDirectory(folder);
            var storedFileName = $"{Guid.NewGuid()}{extension}";
            path = Path.Combine(folder, storedFileName);
            await using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                await fileStream.CopyToAsync(output, ct);
            return storedFileName;
        }
        catch (OperationCanceledException)
        {
            TryRemove(path);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to upload attachment.");
            TryRemove(path);
            return null;
        }
    }

    public bool Delete(string fileName, string folderName)
    {
        if (!IsSimpleName(fileName) || !IsSimpleName(folderName)) return false;
        try
        {
            var path = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete attachment.");
            return false;
        }
    }

    public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
    {
        if (!IsSimpleName(fileName) || !IsSimpleName(folderName)) return null;
        try
        {
            var path = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(path)) return null;
            var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            return (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), contentType);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to read attachment.");
            return null;
        }
    }

    // Uploads intentionally live outside wwwroot and are served through a controller.
    private string GetFolderPath(string folderName) => Path.Combine(env.ContentRootPath, folderName);

    private static bool IsSimpleName(string name) =>
        !string.IsNullOrWhiteSpace(name) && name != "." && name != ".." &&
        !name.Contains('/') && !name.Contains('\\') && !name.Contains(':') &&
        name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

    private void TryRemove(string? path)
    {
        if (path is null) return;
        try { File.Delete(path); }
        catch (Exception ex) { logger.LogError(ex, "Failed to clean up incomplete attachment."); }
    }
}
