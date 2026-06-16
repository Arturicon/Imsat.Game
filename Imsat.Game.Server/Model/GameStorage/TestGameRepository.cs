//using Imsat.Game.DTO;
//using Imsat.Game.Model.Api;
//using Imsat.Game.Server.Model.Entities;
//using Imsat.Game.Server.WebApi.DTOs;
//using Imsat.Vtd.NodeJsNative.Stuff;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Office.Interop.Excel;

//namespace Imsat.Game.Server.Model.GameStorage
//{

//    public class TestGameRepository : IGamePlanRepository
//    {
//        private readonly ILogger<IGamePlanRepository> _logger;
//        private static readonly List<GameDto> _games = GetTestGames().ToList();

//        public TestGameRepository(ILogger<IGamePlanRepository> logger)
//        {
//            _logger = logger;
//        }
//        public async Task<ApiCallResult> SetGameAccess(int gameId, bool access)
//        {
//            var game = _games.FirstOrDefault(x => x.Id == gameId);
//            if (game != null)
//            {
//                _games.Remove(game);
//                _games.Add(game with { Active = access });
//                return ApiCallResult.CreateSuccess();
//            }
//            return ApiCallResult.CreateError("No game with such id");
//        }
//        public async Task<ApiCallResult> ArchiveGame(int gameId)
//        {
//            var game = _games.FirstOrDefault(x => x.Id == gameId);
//            if (game != null)
//            {
//                _games.Remove(game);
//                _games.Add(game with { Archive = true });
//                return ApiCallResult.CreateSuccess();
//            }
//            return ApiCallResult.CreateError("No game with such id");
//        }

//        public async Task<ApiCallResult<int>> CreateGame(
//            string name,
//            IEnumerable<GameMemberDto> members,
//            string templateName,
//            byte[] templateData,
//            string userId,
//            Phase phase)
//        {
//            var id = _games.Max(x => x.Id) + 1;
//            var game = new GameDto(id, name, phase, false, DateTime.UtcNow, members, new FileDto(Guid.NewGuid(), "11", templateName, null), false);
//            _games.Add(game);
//            return ApiCallResult.CreateSuccess(id);
//        }

//        public async Task<ApiCallResult> DeleteGame(int gameId)
//        {
//            var game = _games.FirstOrDefault(x => x.Id == gameId);
//            if (game != null)
//            {
//                _games.Remove(game);
//                return ApiCallResult.CreateSuccess();
//            }
//            return ApiCallResult.CreateError("No game with such id");
//        }

//        public async Task<ApiCallResult<GameDto>> GetGame(int gameId)
//        {
//            var game = _games.FirstOrDefault(x => x.Id == gameId);
//            if (game != null)
//            {
//                return ApiCallResult.CreateSuccess(game);
//            }
//            return ApiCallResult.CreateError<GameDto>("No game with such id");
//        }

//        public Task<ApiCallResult<PageData>> GetGameFile(string fileId)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<ApiCallResult<List<GameInfoDto>>> GetGameParticipations(string userId)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<ApiCallResult<IEnumerable<GameDto>>> GetGames(string userId)
//        {
//            throw new NotImplementedException();
//        }

//        public async Task<ApiCallResult<IEnumerable<GameInfoDto>>> GetGamesInfo(string userId, bool archiveInclude)
//        {
//            return ApiCallResult.CreateSuccess(_games.Where(x => archiveInclude || !x.Archive).Select(x => new GameInfoDto
//            (
//                Id: x.Id,
//                Name: x.Name,
//                CreationTime: x.CreationTime,
//                Archive: x.Archive
//            )));
//        }



//        public Task<ApiCallResult> SavePlayerScheme(Stream stream, int pageId)
//        {
//            throw new NotImplementedException();
//        }



//        private static IEnumerable<GameDto> GetTestGames()
//        {
//            //    // 1. Активная игра в разработке с двумя участниками
//            //    yield return new GameDto(
//            //        Id: 100,
//            //        Name: "Cyberpunk 2078",
//            //        Phase: Phase.Third,
//            //        Active: false,
//            //        CreationTime: new DateTime(2024, 1, 15),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Lead Developer", new ShortUser("u101", "alex_dev"), new FileDto("500", "lead_avatar.png", "image/png")) { Id = 100 },
//            //new GameMemberDto("Game Designer", new ShortUser("u102", "jane_design"), new FileDto("501", "designer.jpg", "image/jpeg")) { Id = 100 }
//            //        },
//            //        new FileDto("1001", "RPG_Template_v2", ""),
//            //        Archive: false
//            //    );

//            //    // 2. Игра в тестировании, один участник, без файла
//            //    yield return new GameDto(
//            //        Id: 101,
//            //        Name: "Space Shooter",
//            //        Phase: Phase.Third,
//            //        Active: false,
//            //        CreationTime: new DateTime(2024, 2, 20),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("QA Engineer", new ShortUser("u201", "tester_mike"), null) { Id = 101 }
//            //        },
//            //        new FileDto("1002", "Arcade_Template", ""),
//            //        Archive: false
//            //    );

//            //    // 3. Завершенная игра в архиве, несколько участников с файлами
//            //    yield return new GameDto(
//            //        Id: 102,
//            //        Name: "Old Quest",
//            //        Phase: Phase.Third,
//            //        Active: false,
//            //        CreationTime: new DateTime(2022, 5, 10),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Producer", new ShortUser("u301", "producer_alice"), new FileDto("601", "producer_doc.pdf", "application/pdf")) { Id = 102 },
//            //new GameMemberDto("Artist", new ShortUser("u302", "artist_bob"), new FileDto("602", "concept_art.png", "image/png")) { Id = 102 },
//            //new GameMemberDto("Sound Designer", new ShortUser("u303", "sound_charlie"), null) { Id = 102 }
//            //        },
//            //        new FileDto("1003", "RPG_Template_v1", ""),
//            //        Archive: true
//            //    );

//            //    // 4. Игра в пре-продакшене, без даты создания
//            //    yield return new GameDto(
//            //        Id: 103,
//            //        Name: "Strategy Master",
//            //        Phase: Phase.First,
//            //        Active: false,
//            //        CreationTime: null,
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Game Director", new ShortUser("u401", "director_david"), null) { Id = 103 }
//            //        },
//            //        new FileDto("1004", "Strategy_Template", ""),
//            //        Archive: false
//            //    );

//            //    // 5. Масштабная игра со многими участниками
//            //    yield return new GameDto(
//            //        Id: 104,
//            //        Name: "MMO Universe",
//            //        Phase: Phase.First,
//            //        Active: false,
//            //        CreationTime: new DateTime(2023, 8, 1),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Lead", new ShortUser("u501", "lead_emma"), new FileDto("701", "lead.jpg", "image/jpeg")) { Id = 104 },
//            //new GameMemberDto("Backend Dev", new ShortUser("u502", "backend_frank"), new FileDto("702", "backend.svg", "image/svg+xml")) { Id = 104 },
//            //new GameMemberDto("Frontend Dev", new ShortUser("u503", "frontend_grace"), new FileDto("703", "frontend.png", "image/png")) { Id = 104 },
//            //new GameMemberDto("Designer", new ShortUser("u504", "design_hank"), null) { Id = 104 }
//            //        },
//            //        new FileDto("1005", "MMO_Template", ""),
//            //        Archive: false
//            //    );

//            //    // 6. Замороженный проект в архиве, пустой список участников
//            //    yield return new GameDto(
//            //        Id: 105,
//            //        Name: "Cancelled Project",
//            //        Phase: Phase.First,
//            //        Active: false,
//            //        CreationTime: new DateTime(2021, 3, 15),
//            //        Members: Enumerable.Empty<GameMemberDto>(),
//            //        new FileDto("1006", "Legacy_Template", ""),
//            //        Archive: true
//            //    );

//            //    // 7. Игра в бета-тестировании с одним участником (без файла)
//            //    yield return new GameDto(
//            //        Id: 106,
//            //        Name: "Beta Shooter",
//            //        Phase: Phase.Second,
//            //        Active: true,
//            //        CreationTime: new DateTime(2024, 3, 10),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Beta Coordinator", new ShortUser("u701", "beta_ian"), null) { Id = 106 }
//            //        },
//            //        new FileDto("1007", "FPS_Template", ""),
//            //        Archive: false
//            //    );

//            //    // 8. Игра с VtdId null у одного из участников
//            //    yield return new GameDto(
//            //        Id: 107,
//            //        Name: "Indie Puzzle",
//            //        Phase: Phase.Second,
//            //        Active: false,
//            //        CreationTime: new DateTime(2023, 11, 5),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Creator", new ShortUser("u801", "indie_jack"), new FileDto("801", "studio_logo.png", "image/png")) { Id = 107 },
//            //new GameMemberDto("Helper", new ShortUser("u802", "helper_lisa"), null) { Id = null } // VtdId может быть null
//            //        },
//            //        new FileDto("1008", "Puzzle_Template", ""),
//            //        Archive: false
//            //    );

//            //    // 9. Заархивированный учебный проект
//            //    yield return new GameDto(
//            //        Id: 108,
//            //        Name: "Learning Project",
//            //        Phase: Phase.Third,
//            //        Active: false,
//            //        CreationTime: new DateTime(2020, 9, 20),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Student", new ShortUser("u901", "learner_nick"), new FileDto("901", "certificate.pdf", "application/pdf")) { Id = 108 }
//            //        },
//            //        new FileDto("1009", "Education_Template", ""),
//            //        Archive: true
//            //    );

//            //    // 10. Активная игра без файлов у участников
//            //    yield return new GameDto(
//            //        Id: 109,
//            //        Name: "Multiplayer Arena",
//            //        Phase: Phase.Third,
//            //        Active: true,
//            //        CreationTime: new DateTime(2024, 1, 1),
//            //        Members: new[]
//            //        {
//            //new GameMemberDto("Admin", new ShortUser("u1001", "admin_oliver"), null) { Id = 109 },
//            //new GameMemberDto("Moderator", new ShortUser("u1002", "mod_emma"), null) { Id = 109 },
//            //new GameMemberDto("Developer", new ShortUser("u1003", "dev_paul"), null) { Id = 109 }
//            //        },
//            //        new FileDto("1010", "PvP_Template", ""),
//            //        Archive: false
//            //    );

//            yield break;
//        }

//        public Task<ApiCallResult<int>> CreateGame(string name, IEnumerable<GameMember> members, string templateName, byte[] templateData, Phase phase)
//        {
//            throw new NotImplementedException();
//        }

//        Task<ApiCallResult<GamePlan>> IGamePlanRepository.GetGame(int gameId)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<ApiCallResult<List<GamePlan>>> GetGames(string userId, bool archiveInclude)
//        {
//            throw new NotImplementedException();
//        }

//        Task<ApiCallResult<Stream>> IGamePlanRepository.GetGameFile(string fileId)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}

