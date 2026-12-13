using CinemaBooking.Services.IServices;

namespace CinemaBooking.Services;

public class FileUpload : IFileUpload
{
    private readonly IWebHostEnvironment _env;

    public FileUpload(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> UploadFileAsync(IFormFile file, string folderPath)
    {
        var uploadsFolder = Path.Combine(_env.WebRootPath, folderPath);
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return fileName;
    }

    public void DeleteFile(string? fileName, string folderPath)
    {
        if (string.IsNullOrEmpty(fileName)) return;

        var filePath = Path.Combine(_env.WebRootPath, folderPath, fileName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
