namespace G_ASP_NET_83_MVC06.Services.Interfaces
{
    public interface IAttatchmentService
    {
        Task<string?> UploadAsync(Stream fileStream,string fileName,string folderName,CancellationToken ct=default);
        bool DeleteAsync(string fileName, string folderName);

        (Stream Stream,string ContentType)? GetFile(string fileName, string folderName);
    }
}
