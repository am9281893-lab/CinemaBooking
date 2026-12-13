namespace CinemaBooking.Services.IServices;

public interface IFileUpload
{
    Task<string> UploadFileAsync(IFormFile file, string folderPath);
    void DeleteFile(string? fileName, string folderPath);
}
