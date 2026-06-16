using Imsat.Game.DTO;
using Imsat.Game.Model.Api;
using Imsat.Game.Server.Model.DbContexts;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.Model.Minio;
using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Vtd.NodeJsNative.Stuff;
using Microsoft.EntityFrameworkCore;

namespace Imsat.Game.Server.Model.GameStorage
{
    public class DbGameRepository : IGamePlanRepository
    {
        private readonly GamePlanDbContext _dbContext;
        private readonly IFileStorageService _fileStorage;
        private readonly ILogger<DbGameRepository> _logger;

        public DbGameRepository(
            GamePlanDbContext dbContext,
            IFileStorageService fileStorage,
            ILogger<DbGameRepository> logger)
        {
            _dbContext = dbContext;
            _fileStorage = fileStorage;
            _logger = logger;
        }

        public async Task<ApiCallResult> UpdateFileAsync(Stream fileStream, Guid fileId, CancellationToken ct = default)
        {
            var fileResult = await GetGameFile(fileId);
            if (!fileResult.IsSuccess)
            {
                return ApiCallResult.CreateError(fileResult.ErrorMessage);
            }
            await _fileStorage.UpdateFileAsync(fileStream, fileResult.Value.MinioId, fileResult.Value.Name, ct: ct);
            return ApiCallResult.CreateSuccess();
        }
        public async Task<ApiCallResult<FileModel>> UploadFile(Stream fileStream, string fileName, string contentType, CancellationToken ct = default)
        {
            try
            {
                var minioId = await _fileStorage.UploadFileAsync(fileStream, fileName, contentType, ct);
                if (minioId == null)
                    return ApiCallResult.CreateError<FileModel>("Save Minio problem");
                var file = new FileModel
                {
                    Id = Guid.NewGuid(),
                    Name = fileName,
                    MinioId = minioId,
                };
                await _dbContext.AddAsync(file, ct);
                await _dbContext.SaveChangesAsync(ct);
                return ApiCallResult.CreateSuccess(file);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<FileModel>(ex.Message);
            }
        }


        public Task<ApiCallResult> ArchiveGame(int gameId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiCallResult<int>> CreateGame(
            string name,
            List<GameMember> members,
            string templateName,
            byte[] templateData,
            Phase phase,
            string ownerId)
        {
            try
            {
                var minioId = await UploadFile(templateData, templateName);
                await SaveUsers(members.Select(x => x.User).ToList());
                await HandleMembers(members, templateData);

                var plan = new GamePlan
                {
                    Name = name,
                    Phase = phase,
                    CreationTime = DateTime.UtcNow,
                    UserId = ownerId,
                    Members = members.ToList(),
                    Template = new FileModel { Name = templateName, MinioId = minioId }
                };
                _dbContext.Add(plan);
                await _dbContext.SaveChangesAsync();
                return ApiCallResult.CreateSuccess(plan.Id);
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<int>(ex.ToString());
            }

            async Task<string> UploadFile(byte[] templateData, string templateName)
            {
                using var ms = new MemoryStream(templateData);
                return await _fileStorage.UploadFileAsync(ms, templateName, "application/octet-stream");
            }

            async Task HandleMembers(List<GameMember> members, byte[] templateData)
            {
                foreach (var member in members)
                {
                    member.File = new FileModel
                    {
                        Id = Guid.NewGuid(),
                        Name = member.Name,
                        MinioId = await UploadFile(templateData, member.Name),
                    };
                    member.UserId = member.User.Id;
                    member.User = null;
                }
            }
        }

        private async Task SaveUsers(IEnumerable<UserModel> users)
        {
            foreach (var user in users)
            {
                var existedUser = await _dbContext.FindAsync<UserModel>(user.Id);
                if (existedUser == null)
                {
                    _dbContext.Add(user);
                }
            }
            await _dbContext.SaveChangesAsync();
        }

        public Task<ApiCallResult> DeleteGame(int gameId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiCallResult<GamePlan>> GetGame(int gameId)
        {
            try
            {
                var game = await _dbContext.Games
                    .Where(x => x.Id == gameId)
                    .Include(x => x.Members)
                        .ThenInclude(m => m.User)
                    .Include(x => x.Members)
                        .ThenInclude(m => m.File)
                    .SingleOrDefaultAsync();

                return game != null
                    ? ApiCallResult.CreateSuccess(game)
                    : ApiCallResult.CreateError<GamePlan>("No game with such id");
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<GamePlan>(ex.ToString());
            }

        }


        public async Task<ApiCallResult<Stream>> GetGameFile(string minioId)
        {
            var stream = await _fileStorage.DownloadFileAsync(minioId);
            return ApiCallResult.CreateSuccess(stream);
        }
        public async Task<ApiCallResult<FileModel>> GetGameFile(Guid fileId)
        {
            var fileModel = await _dbContext.FindAsync<FileModel>(fileId);
            if (fileModel == null)
                return ApiCallResult.CreateError<FileModel>("No file in sql db");
            return ApiCallResult.CreateSuccess(fileModel);
        }

        public async Task<ApiCallResult<List<GamePlan>>> GetGames(bool archiveInclude, string? ownerId, string? participationId)
        {
            try
            {
                var game = await _dbContext.Games
                    .AsNoTracking()
                    .Where(x => archiveInclude || !x.Archive)
                    .Where(x => string.IsNullOrEmpty(ownerId) || x.UserId.Equals(ownerId))
                    .Include(x => x.Members)
                    .ThenInclude(m => m.User)
                    .Where(x => string.IsNullOrEmpty(participationId) || x.Members.Any(x => x.UserId.Equals(participationId)))
                    .ToListAsync();

                return game != null
                    ? ApiCallResult.CreateSuccess(game)
                    : ApiCallResult.CreateError<List<GamePlan>>("No game with such id");
            }
            catch (Exception ex)
            {
                return ApiCallResult.CreateError<List<GamePlan>>(ex.ToString());
            }
        }


        public Task<ApiCallResult> SavePlayerScheme(Stream stream, int fileId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiCallResult> SetGameAccess(int gameId, bool access)
        {
            var gameResult = await this.GetGame(gameId);
            if(!gameResult.IsSuccess)
                return ApiCallResult.CreateError("No game");
            gameResult.Value.Active = access;
            await _dbContext.SaveChangesAsync();
            return ApiCallResult.CreateSuccess();
        }
    }
}

