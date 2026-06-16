using Minio;

namespace Imsat.Game.Server.Model.Minio
{
    public class MinioFileStorageService : IFileStorageService
    {
        private readonly IMinioClient _minioClient;
        private readonly string _bucketName;

        public MinioFileStorageService(IMinioClient minioClient, IConfiguration configuration)
        {
            _minioClient = minioClient;
            _bucketName = configuration["Minio:BucketName"] ?? "czt-files";
        }

        private async Task EnsureBucketExistsAsync(CancellationToken ct)
        {
            try
            {
                var bucketExists = await _minioClient.BucketExistsAsync(new BucketExistsArgs().WithBucket(_bucketName), ct);
                if (!bucketExists)
                {
                    await _minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(_bucketName), ct);
                }
            }
            catch(Exception ex)
            {
                throw;
            }

        }

        /// <summary>
        /// Перезаписать файл
        /// </summary>
        /// <param name="fileStream"></param>
        /// <param name="fileId"></param>
        /// <param name="contentType"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task UpdateFileAsync(Stream fileStream, string fileId, string fileName, string contentType, CancellationToken ct = default)
        {
            await EnsureBucketExistsAsync(ct);

            var exists = await FileExistsAsync(fileId, ct);
            if (!exists)
            {
                throw new FileNotFoundException($"File '{fileName}' not found in MinIO");
            }

            var args = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileId)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length)
                .WithContentType(contentType);

            await _minioClient.PutObjectAsync(args, ct);
        }

        /// <summary>
        /// Создаем новый файл
        /// </summary>
        /// <param name="fileStream"></param>
        /// <param name="fileName"></param>
        /// <param name="contentType"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, CancellationToken ct = default)
        {
            await EnsureBucketExistsAsync(ct);

            // Генерируем уникальное имя, чтобы избежать коллизий
            var fileId = $"{Guid.NewGuid()}_{fileName}";

            var args = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileId)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length)
                .WithContentType(contentType);

            await _minioClient.PutObjectAsync(args, ct);
            return fileId;
        }

        /// <summary>
        /// Скачивание файла через сервер
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<Stream> DownloadFileAsync(string fileId, CancellationToken ct = default)
        {
            var exists = await FileExistsAsync(fileId, ct);
            if (!exists)
            {
                throw new FileNotFoundException($"File not found in MinIO");
            }
            var memoryStream = new MemoryStream();

            var args = new GetObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileId)
                .WithCallbackStream(stream => stream.CopyTo(memoryStream));

            var info = await _minioClient.GetObjectAsync(args, ct);
            memoryStream.Position = 0;
            return memoryStream;
        }

        public async Task DeleteFileAsync(string fileId, CancellationToken ct = default)
        {
            var args = new RemoveObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileId);

            await _minioClient.RemoveObjectAsync(args, ct);
        }

        public async Task<bool> FileExistsAsync(string fileId, CancellationToken ct = default)
        {
            try
            {
                var args = new StatObjectArgs()
                    .WithBucket(_bucketName)
                    .WithObject(fileId);

                await _minioClient.StatObjectAsync(args, ct);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Скачивание фала на прямую из минио по сслыке в обход сервера (быстрее)
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="expiryMinutes"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        public async Task<string> GetPresignedUrlAsync(string fileId, int expiryMinutes = 60, CancellationToken ct = default)
        {
            var args = new PresignedGetObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileId)
                .WithExpiry(expiryMinutes);

            return await _minioClient.PresignedGetObjectAsync(args);
        }
    }
}
