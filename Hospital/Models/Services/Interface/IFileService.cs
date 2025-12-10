namespace Hospital.Models.Services.Interface
{
    public interface IFileService
    {
        public Task<string> Upload(IFormFile file, string location);
        public bool DeleteFile(string filePath);
    }
}
