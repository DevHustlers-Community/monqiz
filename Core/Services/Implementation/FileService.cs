using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Services.Implementation
{
    public class FileService(IWebHostEnvironment _webHostEnvironment) : IFileService
    {
        private const long DefaultMaxImageSizeBytes = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public async Task<string> UploadImageAsync(IFormFile file, string folderName, long maxSizeBytes = DefaultMaxImageSizeBytes)
        {
            if (file is null || file.Length == 0)
                throw new BadRequestException("Please select an image.");

            if (file.Length > maxSizeBytes)
            {
                var maxSizeMb = Math.Round(maxSizeBytes / (1024d * 1024d), 2);
                throw new BadRequestException($"Image size cannot exceed ({maxSizeMb} MB).");
            }
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(extension) || !AllowedImageExtensions.Contains(extension))
            {
                var allowedFormats = string.Join(", ", AllowedImageExtensions);
                throw new BadRequestException($"Unsupported image format. Allowed formats: {allowedFormats}.");
            }

            var webRoot = Path.Combine(GetRootPath(), "uploads");
            var safeFolderName = folderName.Trim('/', '\\');
            var uploadsFolder = ResolveSafePath(webRoot, Path.Combine(webRoot, safeFolderName));
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var filePath = ResolveSafePath(webRoot, Path.Combine(uploadsFolder, fileName));

            await using (var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                await file.CopyToAsync(stream);
            }
            return $"/uploads/{safeFolderName.Replace('\\', '/')}/{fileName}";
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;
            try
            {
                var rootPath = GetRootPath();
                var uploadsRoot = Path.Combine(rootPath, "uploads");
                var cleanRelativePath = relativePath
                    .TrimStart('/', '\\')
                    .Replace('/', Path.DirectorySeparatorChar)
                    .Replace('\\', Path.DirectorySeparatorChar);

                var fullPath = ResolveSafePath(uploadsRoot, Path.Combine(rootPath, cleanRelativePath));

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception)
            {
                // TODO Log in Loger
            }
        }

        private string GetRootPath()
            => string.IsNullOrWhiteSpace(_webHostEnvironment.WebRootPath)
                ? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot")
                : _webHostEnvironment.WebRootPath;

        private static string ResolveSafePath(string rootDirectory, string candidatePath)
        {
            var resolvedRoot = Path.GetFullPath(rootDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var resolvedCandidate = Path.GetFullPath(candidatePath);

            if (!resolvedCandidate.StartsWith(resolvedRoot, StringComparison.OrdinalIgnoreCase))
                throw new BadRequestException("Invalid file path.");

            return resolvedCandidate;
        }
    }
}