using Hospital.Models.Services.Interface;

namespace Hospital.Models.Services.Implementations
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FileService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public bool DeleteFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            // إزالة / من البداية لو موجودة
            filePath = filePath.TrimStart('/');

            // بناء المسار الكامل داخل wwwroot
            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, filePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }

            return false;
        }

        public async Task<string> Upload(IFormFile file, string location)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            try
            {
                var extension = Path.GetExtension(file.FileName);
                var fileName = Guid.NewGuid().ToString("N") + extension;

                // بنستخدم Combine لأنه آمن
                var folderPath = Path.Combine(_webHostEnvironment.WebRootPath, location);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fullPath = Path.Combine(folderPath, fileName);

                using (var fileStream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // ارجع مسار جاهز للعرض في <img>
                return $"/{location}/{fileName}".Replace("//", "/");
            }
            catch
            {
                return string.Empty;
            }
        }

    }
}
