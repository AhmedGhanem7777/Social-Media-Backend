using Microsoft.AspNetCore.Http;
using SocialMediaApp.Application.Abstraction.Results.Pattern;

namespace SocialMediaApp.Application.Abstraction.Contracts.FileService
{
    public interface IFileService
    {
        Task<Result<string>> UploadFileAsync(IFormFile file, CancellationToken cancellationToken = default);
        Task<Result<string>> UploadImageAsync(IFormFile image, string folderName = "images", CancellationToken cancellationToken = default);
        Task<Result<string>> UploadVideoAsync(IFormFile video, string folderName = "videos", CancellationToken cancellationToken = default);
        Task<Result<string>> CreateVideoThumbnailAsync(string videoUrl, string folderName = "thumbnails", CancellationToken cancellationToken = default);
        Task<Result> DeleteFileAsync(string relativePath);
    }
}
