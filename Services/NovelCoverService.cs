namespace NovelSiteMVC.Services
{
    public class NovelCoverService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024;

        private readonly IWebHostEnvironment _env;

        public NovelCoverService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string? Validate(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return "Sadece JPG, PNG veya WebP formatında resim yükleyebilirsiniz.";

            if (file.Length > MaxFileSize)
                return "Kapak resmi en fazla 5 MB olabilir.";

            return null;
        }

        public async Task<string?> SaveAsync(IFormFile? file, int novelId, string? existingPath)
        {
            if (file == null || file.Length == 0)
                return existingPath;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "novels");
            Directory.CreateDirectory(uploadsDir);

            DeletePhysicalFile(existingPath);

            var fileName = $"{novelId}{ext}";
            var fullPath = Path.Combine(uploadsDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/novels/{fileName}";
        }

        public void DeletePhysicalFile(string? coverPath)
        {
            if (string.IsNullOrEmpty(coverPath))
                return;

            var relative = coverPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, relative);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
