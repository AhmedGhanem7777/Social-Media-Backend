using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SocialMediaApp.Application.Abstraction.Contracts.FileService;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using Xabe.FFmpeg;

namespace SocialMediaApp.Infrastructure.Services.FileService
{
    public sealed class FileService(IWebHostEnvironment _env, IHttpContextAccessor _httpContextAccessor) : IFileService
    {
        private const long MaxImageSize = 10 * 1024 * 1024;
        private const long MaxVideoSize = 20 * 1024 * 1024;

        // Limit concurrent FFmpeg processes to prevent server crashes on shared hosting.
        private static readonly SemaphoreSlim _ffmpegSemaphore = new(1, 1);

        // Supported image and video extensions for validation
        private static readonly HashSet<string> ImageExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        private static readonly HashSet<string> VideoExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            { ".mp4", ".mov", ".avi", ".wmv", ".mkv" };

        // MIME types associated with supported extensions
        private static readonly Dictionary<string, string[]> ContentTypes =
            new(StringComparer.OrdinalIgnoreCase)
            {
                [".jpg"] = ["image/jpeg", "image/pjpeg", "application/octet-stream"],
                [".jpeg"] = ["image/jpeg", "image/pjpeg", "application/octet-stream"],
                [".png"] = ["image/png", "image/x-png", "application/octet-stream"],
                [".gif"] = ["image/gif", "application/octet-stream"],
                [".webp"] = ["image/webp", "application/octet-stream"],
                [".mp4"] = ["video/mp4", "application/mp4", "video/x-m4v", "application/octet-stream"],
                [".mov"] = ["video/quicktime", "video/mp4", "application/octet-stream"],
                [".avi"] = ["video/x-msvideo", "video/avi", "application/octet-stream"],
                [".wmv"] = ["video/x-ms-wmv", "video/wmv", "application/octet-stream"],
                [".mkv"] = ["video/x-matroska", "video/mkv", "video/webm", "application/octet-stream"]
            };

        // Binary signatures (magic numbers) for deep file type verification
        private static readonly Dictionary<string, byte[][]> FileSignatures = new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = new byte[][] { new byte[] { 0xFF, 0xD8, 0xFF } },
            [".jpeg"] = new byte[][] { new byte[] { 0xFF, 0xD8, 0xFF } },
            [".png"] = new byte[][] { new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
            [".gif"] = new byte[][] { new byte[] { 0x47, 0x49, 0x46, 0x38 } },
            [".webp"] = new byte[][] { new byte[] { 0x52, 0x49, 0x46, 0x46 } },
            [".mp4"] = new byte[][] { 
                new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70 },
                new byte[] { 0x00, 0x00, 0x00, 0x20, 0x66, 0x74, 0x79, 0x70 },
                new byte[] { 0x00, 0x00, 0x00, 0x14, 0x66, 0x74, 0x79, 0x70 },
                new byte[] { 0x00, 0x00, 0x00, 0x1C, 0x66, 0x74, 0x79, 0x70 }
            },
            [".mov"] = new byte[][] { 
                new byte[] { 0x00, 0x00, 0x00, 0x14, 0x66, 0x74, 0x79, 0x70 },
                new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70 },
                new byte[] { 0x00, 0x00, 0x00, 0x20, 0x66, 0x74, 0x79, 0x70 },
                new byte[] { 0x00, 0x00, 0x00, 0x1C, 0x66, 0x74, 0x79, 0x70 }
            },
            [".avi"] = new byte[][] { new byte[] { 0x52, 0x49, 0x46, 0x46 } },
            [".wmv"] = new byte[][] { new byte[] { 0x30, 0x26, 0xB2, 0x75 } },
            [".mkv"] = new byte[][] { new byte[] { 0x1A, 0x45, 0xDF, 0xA3 } }
        };

        // Orchestrates the upload of a file, automatically determining its type (Image/Video).
        public Task<Result<string>> UploadFileAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            if (file is null || file.Length == 0)
                return Task.FromResult(Result.Failure<string>(new Error("", "Invalid file.", ErrorType.BadRequest)));

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();

            // Route to specific upload logic based on file extension
            if (ImageExtensions.Contains(ext))
                return UploadAsync(file, "images", MaxImageSize, ImageExtensions, cancellationToken);

            if (VideoExtensions.Contains(ext))
                return UploadAsync(file, "videos", MaxVideoSize, VideoExtensions, cancellationToken);

            return Task.FromResult(Result.Failure<string>(new Error("", "Unsupported file type.", ErrorType.BadRequest)));

        }

        // Specialized upload for image files.
        public Task<Result<string>> UploadImageAsync(IFormFile image, string folderName = "images", CancellationToken cancellationToken = default)
            => UploadAsync(image, "images", MaxImageSize, ImageExtensions, cancellationToken);

        // Specialized upload for video files.
        public Task<Result<string>> UploadVideoAsync(IFormFile video, string folderName = "videos", CancellationToken cancellationToken = default)
            => UploadAsync(video, "videos", MaxVideoSize, VideoExtensions, cancellationToken);

        // Deletes a file from the server's local storage given its relative path.
        public async Task<Result> DeleteFileAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return Result.Failure(new Error("", "File path is invalid.", ErrorType.BadRequest));

            var normalizedRelative = NormalizeToRelativePath(relativePath);
            if (string.IsNullOrWhiteSpace(normalizedRelative))
                return Result.Failure(new Error("", "File path is invalid.", ErrorType.BadRequest));

            // Map relative URL path to physical disk path
            var physicalPath = Path.Combine(_env.WebRootPath, normalizedRelative.Replace("/", "\\"));

            if (!File.Exists(physicalPath))
                return Result.Failure(new Error("", "File not found.", ErrorType.NotFound));

            try
            {
                // Attempt secure file deletion
                SafeDeleteFile(physicalPath);
                return Result.Success();
            }
            catch
            {
                return Result.Failure(new Error("", "Failed to delete the file.", ErrorType.InternalServerError));
            }
        }

        public async Task<Result<string>> CreateVideoThumbnailAsync(string videoUrl, string folderName = "thumbnails", CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(videoUrl))
                return Result.Failure<string>(new Error("", "Video url is invalid.", ErrorType.BadRequest));

            var normalizedRelative = NormalizeToRelativePath(videoUrl);
            if (string.IsNullOrWhiteSpace(normalizedRelative))
                return Result.Failure<string>(new Error("", "Video url is invalid.", ErrorType.BadRequest));

            var videoPhysicalPath = Path.Combine(_env.WebRootPath, normalizedRelative.Replace("/", "\\"));
            if (!File.Exists(videoPhysicalPath))
                return Result.Failure<string>(new Error("", "Video file not found.", ErrorType.NotFound));

            var targetFolder = Path.Combine(_env.WebRootPath, "Files", folderName);
            Directory.CreateDirectory(targetFolder);

            var thumbName = $"{Guid.NewGuid():N}.jpg";
            var thumbPhysicalPath = Path.Combine(targetFolder, thumbName);

            // Wait for our turn to use FFmpeg (concurrency limit)
            await _ffmpegSemaphore.WaitAsync(cancellationToken);
            try
            {
                // Create a 30-second timeout for the thumbnail generation
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(TimeSpan.FromSeconds(30));

                var conversion = await FFmpeg.Conversions.FromSnippet.Snapshot(videoPhysicalPath, thumbPhysicalPath, TimeSpan.FromSeconds(1));
                await conversion.Start(cts.Token);

                if (!File.Exists(thumbPhysicalPath))
                {
                    return Result.Failure<string>(new Error("", "Failed to generate video thumbnail.", ErrorType.InternalServerError));
                }

                var relativePath = Path.Combine("Files", folderName, thumbName).Replace("\\", "/");
                var fullUrl = $"{GetBaseUrl()}/{relativePath}";
                return Result.Success(fullUrl);
            }
            catch (OperationCanceledException)
            {
                return Result.Failure<string>(new Error("", "Thumbnail generation timed out.", ErrorType.InternalServerError));
            }
            catch (Exception ex)
            {
                return Result.Failure<string>(new Error("", $"FFmpeg error: {ex.Message}", ErrorType.InternalServerError));
            }
            finally
            {
                _ffmpegSemaphore.Release();
            }
        }

        // Core upload logic performing comprehensive security checks and physical storage.
        private async Task<Result<string>> UploadAsync(IFormFile file, string folderName, long maxSize, HashSet<string> allowedExtensions, CancellationToken cancellationToken)
        {
            // Validate basic file properties
            if (file is null || file.Length == 0 || file.Length > maxSize)
                return Result.Failure<string>(new Error("", "Invalid image file.", ErrorType.BadRequest));

            var safeOriginalName = Path.GetFileName(file.FileName);
            var ext = Path.GetExtension(safeOriginalName)?.ToLowerInvariant();

            // Validate extension and content type consistency
            if (string.IsNullOrWhiteSpace(ext) || !allowedExtensions.Contains(ext))
                return Result.Failure<string>(new Error("", "Unsupported file type.", ErrorType.BadRequest));

            if (!ContentTypes.TryGetValue(ext, out var expectedContentTypes))
                return Result.Failure<string>(new Error("", "Unsupported file type.", ErrorType.BadRequest));

            bool isValidContentType = false;
            foreach (var expectedType in expectedContentTypes)
            {
                if (string.Equals(expectedType, file.ContentType, StringComparison.OrdinalIgnoreCase))
                {
                    isValidContentType = true;
                    break;
                }
            }

            if (!isValidContentType)
                return Result.Failure<string>(new Error("", "Invalid content type.", ErrorType.BadRequest));

            // Perform deep binary signature verification
            if (!IsValidFileSignature(file, ext))
                return Result.Failure<string>(new Error("", "File content does not match its extension.", ErrorType.BadRequest));

            // Ensure destination directory exists
            var targetFolder = Path.Combine(_env.WebRootPath, "Files", folderName);
            Directory.CreateDirectory(targetFolder);

            // Generate unique filename and persist to disk
            var storedName = $"{Guid.NewGuid():N}{ext}";
            var physicalPath = Path.Combine(targetFolder, storedName);

            try
            {
                await using var fs = new FileStream(
                    physicalPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.Read);

                await file.CopyToAsync(fs, cancellationToken);
            }
            catch
            {
                // Rollback on failure
                SafeDeleteFile(physicalPath);
                return Result.Failure<string>(new Error("", "Failed to save the file.", ErrorType.InternalServerError));
            }

            // Construct and return the publicly accessible URL
            var relativePath = Path.Combine("Files", folderName, storedName).Replace("\\", "/");
            var fullUrl = $"{GetBaseUrl()}/{relativePath}";

            return Result.Success(fullUrl);
        }

        // Checks if the file header matches known signatures for the given extension.
        private bool IsValidFileSignature(IFormFile file, string ext)
        {
            if (!FileSignatures.ContainsKey(ext))
                return false;

            using var stream = file.OpenReadStream();
            var header = new byte[16];
            var bytesRead = stream.Read(header, 0, header.Length);

            // Match against all valid signatures for this extension
            foreach (var signature in FileSignatures[ext])
            {
                if (bytesRead >= signature.Length)
                {
                    bool match = true;
                    for (int i = 0; i < signature.Length; i++)
                    {
                        if (header[i] != signature[i])
                        {
                            match = false;
                            break;
                        }
                    }
                    if (match)
                        return true;
                }
            }

            return false;
        }

        // Resolves the absolute base URL of the current application from the HTTP request context.
        private string GetBaseUrl()
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null)
                return "";

            return $"{request.Scheme}://{request.Host}";
        }

        private static string? NormalizeToRelativePath(string pathOrUrl)
        {
            if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out var uri))
            {
                var abs = uri.AbsolutePath.TrimStart('/');
                return string.IsNullOrWhiteSpace(abs) ? null : abs.Replace("\\", "/");
            }

            var trimmed = pathOrUrl.Trim().TrimStart('/');
            return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed.Replace("\\", "/");
        }

        // Attempts to delete a file with multiple retries to handle common I/O locking issues.
        private void SafeDeleteFile(string physicalPath)
        {
            if (!File.Exists(physicalPath))
                return;

            for (int attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    File.Delete(physicalPath);
                    return;
                }
                catch
                {
                    Thread.Sleep(100);
                }
            }
        }
    }
}
