using Imsat.Game.DTO;
using Imsat.Game.Model.Api;
using Imsat.Game.Model.Entities;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.WebApi.DTOs;
using Imsat.Vtd.NodeJsNative;
using Imsat.Vtd.NodeJsNative.Stuff;
using Microsoft.AspNetCore.Mvc;

namespace Imsat.Game.Server.Model.GameStorage
{
    public interface IGamePlanRepository
    {
        Task<ApiCallResult<int>> CreateGame(string name,
            List<GameMember> members,
            string templateName,
            byte[] templateData,
            Phase phase,
            string ownerId);
        Task<ApiCallResult> DeleteGame(int gameId);
        Task<ApiCallResult> ArchiveGame(int gameId);
        Task<ApiCallResult> SetGameAccess(int gameId, bool access);
        Task<ApiCallResult<GamePlan>> GetGame(int gameId);
        Task<ApiCallResult<List<GamePlan>>> GetGames(bool archiveInclude, string? ownerId = null, string? participationId = null);
        Task<ApiCallResult<FileModel>> GetGameFile(Guid fileId);
        Task<ApiCallResult<Stream>> GetGameFile(string minioId);
        Task<ApiCallResult> SavePlayerScheme(Stream stream, int fileId);
        Task<ApiCallResult<FileModel>> UploadFile(Stream fileStream, string fileName, string contentType, CancellationToken ct = default);
        Task<ApiCallResult> UpdateFileAsync(Stream fileStream, Guid fileId, CancellationToken ct = default);

        //Task RemoveGame();
    }
}
