namespace Imsat.Game.Server.Model.Minio
{
    public interface IFileStorageService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType = "application/octet-stream", CancellationToken ct = default);
        Task<Stream> DownloadFileAsync(string fileId, CancellationToken ct = default);
        Task DeleteFileAsync(string fileId, CancellationToken ct = default);
        Task<bool> FileExistsAsync(string fileId, CancellationToken ct = default);
        Task<string> GetPresignedUrlAsync(string fileId, int expiryMinutes = 60, CancellationToken ct = default);
        Task UpdateFileAsync(Stream fileStream, string fileId, string fileName, string contentType = "application/octet-stream", CancellationToken ct = default);
    }
}
