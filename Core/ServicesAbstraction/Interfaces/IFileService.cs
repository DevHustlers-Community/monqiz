using Microsoft.AspNetCore.Http;

namespace ServicesAbstraction.Interfaces
{
    public interface IFileService
    {
        Task<string> UploadImageAsync(IFormFile file, string folderName, long maxSizeBytes = 5 * 1024 * 1024);

        void DeleteFile(string? relativePath);
    }
}