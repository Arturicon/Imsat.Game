using Imsat.Game.Server;
using NUnit.Framework;
using FluentAssertions.Common;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Net.Http;
using System.IO;
using System.Net.Http.Json;
using TestProject.AuxiliaryClasses;
using System;
using Microsoft.AspNetCore.Mvc;
using Imsat.Game.Server.WebApi.Request_Response;
using System.Linq;
using Imsat.Game.Server.WebApi.DTOs;
using DotNet.Testcontainers.Builders;
using Microsoft.Extensions.DependencyInjection;
using Imsat.Game.Server.Services;
using DotNet.Testcontainers.Containers;
using Imsat.Game.Server.Model.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using ashapes;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Imsat.Game.Server.Model.DbContexts;

namespace TestProject
{
    internal class TestGameController
    {
        private IContainer _pgContainer;
        private string _connectionString;

        [OneTimeSetUp]
        public async Task SetupContainer()
        {
            string postgresPwd = "pgpwd";
            _pgContainer = new ContainerBuilder()
               .WithName(Guid.NewGuid().ToString("N"))
               .WithImage("postgres:16")
               .WithHostname(Guid.NewGuid().ToString("N"))
               .WithExposedPort(5432)
               .WithPortBinding(5432, true)
               .WithEnvironment("POSTGRES_PASSWORD", postgresPwd)
               .WithEnvironment("PGDATA", "/pgdata")
               .WithTmpfsMount("/pgdata")
               .WithWaitStrategy(Wait.ForUnixContainer().UntilCommandIsCompleted("psql -U postgres -c \"select 1\""))
               .Build();

            await _pgContainer.StartAsync();
            _connectionString = TestUtilities.CreateConnectionString(_pgContainer.Hostname, _pgContainer.GetMappedPublicPort(5432), postgresPwd).ConnectionString;
        }


        [OneTimeTearDown]
        public async Task TearDown()
        {
            await _pgContainer.DisposeAsync();
        }

        [Test]
        public async Task Test_CreateGame()
        {
            var appFactory = new AppFixture(host => BuildWebHostBuilder(host, _connectionString));
            var client = appFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", "testToken");


            var result = await client.PostAsync("api/game/create", null);
            Assert.That(result.IsSuccessStatusCode);
            var response = await result.Content.ReadFromJsonAsync<SaveGameResponse>();
            Assert.That(!response.Errors.Any());

            void BuildWebHostBuilder(IWebHostBuilder webHostBuilder, string connectStr)
            {
                webHostBuilder
                    .SetDbConnectionString(connectStr)
                    .EnsureCreatedDatabase(connectStr);
            }
        }

        [Test]
        public async Task Test_GetGame()
        {
            int gameId = 666;
            var appFactory = new AppFixture(host => BuildWebHostBuilder(host, gameId, _connectionString));
            var client = appFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", "testToken");
            var result = await client.GetAsync($"api/game/{gameId}");

            Assert.That(result.IsSuccessStatusCode);
            var game = await result.Content.ReadFromJsonAsync<GamePlanDto>();
            Assert.That(game.Id, Is.EqualTo(gameId));

            void BuildWebHostBuilder(IWebHostBuilder webHostBuilder, int gameId, string connectStr)
            {
                webHostBuilder
                    .SetDbConnectionString(connectStr)
                    .EnsureCreatedDatabase(connectStr)
                    .ConfigureTestServices(async services =>
                {
                    var db = services.BuildServiceProvider().GetRequiredService<GamePlanDbContext>();
                    await db.Games.AddAsync(new GamePlan { Id = gameId });
                    await db.SaveChangesAsync();
                });
            }
        }


        [Test]
        public async Task Test_SaveGame()
        {
            //var appFactory = new AppFixture(host => BuildWebHostBuilder(host, _connectionString));
            //var client = appFactory.CreateClient();
            //client.DefaultRequestHeaders.Add("Authorization", "testToken");
            //var saveRequest = new SaveGameRequest
            //{
            //    Id = 1,
            //    Name = "TestGame",
            //    Phases = new CreatePhaseRequest[]
            //    {
            //        new CreatePhaseRequest
            //        {
            //            Id =Guid.Parse("72a76f55-e59c-4f4c-9d0d-35f76fecc296"),
            //            Name = "Phase 1",
            //            Base64Document = "dGVzIHN0cmluZwo=",
            //            DocumentName = "newDocument1",
            //        },
            //        new CreatePhaseRequest
            //        {
            //            Id =Guid.Parse("c2845158-ff16-4573-940a-481cdf5b7a21"),
            //            Name = "Phase 3",
            //            Base64Document = "dGVzIHN0cmluZwo=",
            //            DocumentName = "newDocument2",
            //        }
            //    }
            //};

            //var content = JsonContent.Create(saveRequest);
            //var result = await client.PostAsync($"api/game/save", content);
            //Assert.That(result.IsSuccessStatusCode);

            //using (var scope = appFactory.Services.CreateScope())
            //{
            //    var db = scope.ServiceProvider.GetRequiredService<GamePlanDbContext>();
            //    Assert.That(db.Games.Count, Is.EqualTo(1));
            //    Assert.That(db.Phases.Count, Is.EqualTo(2));
            //    Assert.That(db.Documents.Count, Is.EqualTo(2));
            //    Assert.That(db.Games.Find(1), Is.Not.Null);

            //    var phase1 = await db.Phases.Include(x => x.Document).FirstOrDefaultAsync(x => x.Id == Guid.Parse("72a76f55-e59c-4f4c-9d0d-35f76fecc296"));
            //    var phase2 = await db.Phases.FindAsync(Guid.Parse("77d88cc2-5191-4ab3-b327-7b45079aea45"));
            //    var phase3 = await db.Phases.Include(x => x.Document).FirstOrDefaultAsync(x => x.Id == Guid.Parse("c2845158-ff16-4573-940a-481cdf5b7a21"));

            //    Assert.That(phase1, Is.Not.Null);
            //    Assert.That(phase2, Is.Null);
            //    Assert.That(phase3, Is.Not.Null);

            //    Assert.That(phase1.Document.Name, Is.EqualTo("newDocument1"));
            //    Assert.That(phase3.Document.Name, Is.EqualTo("newDocument2"));
            //}

            //void BuildWebHostBuilder(IWebHostBuilder webHostBuilder, string connectStr)
            //{
            //    webHostBuilder
            //        .SetDbConnectionString(connectStr)
            //        .EnsureCreatedDatabase(connectStr)
            //        .ConfigureTestServices(async services =>
            //        {
            //            var db = services.BuildServiceProvider().GetRequiredService<GamePlanDbContext>();
            //            await db.AddAsync(new GamePlan
            //            {
            //                Id = 1,
            //                Name = "TestGame",
            //                CreationTime = DateTime.UtcNow,
            //                Phases = new List<PhaseModel>
            //                {
            //                    new PhaseModel
            //                    {
            //                         Id =Guid.Parse("72a76f55-e59c-4f4c-9d0d-35f76fecc296"),
            //                         Name = "Phase 1",
            //                         Document = new DocumentModel
            //                         {
            //                             Name = "oldDocument1",
            //                         }
            //                    },
            //                    new PhaseModel
            //                    {
            //                         Id =Guid.Parse("77d88cc2-5191-4ab3-b327-7b45079aea45"),
            //                         Name = "Phase 2",
            //                    },
            //                }
            //            });
            //            await db.SaveChangesAsync();
            //        });
            //}
        }


        [Test]
        public async Task Should_ResolveDependency()
        {
            //using (var _scope = _appFactory.Services.CreateScope())
            //{
            //    var service = _scope.ServiceProvider.GetRequiredService<ITokenService>();
            //    Assert.That(service, Is.Not.Null);
            //    Assert.That(service, Is.AssignableTo<ITokenService>());
            //}
        }
    }
}


