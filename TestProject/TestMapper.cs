using Imsat.Game.DTO;
using Imsat.Game.Server.Model;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.WebApi.DTOs;
using Mapster;
using Microsoft.VisualBasic.ApplicationServices;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject
{
    public class TestMapper
    {
        private TypeAdapterConfig _config;

        [SetUp]
        public void Setup()
        {
            _config = new TypeAdapterConfig();
            _config.Apply(new RegisterMapper());
        }

        [Test]
        public void Test_UserModel()
        {
            var user = new UserModel
            {
                Id = "2334f34f3",
                Username = "Test User",
                Email = "test@example.com"
            };

            // Act
            var shortUser = user.Adapt<ShortUser>(_config);

            Assert.That(shortUser.UserId, Is.EqualTo(user.Id));
            Assert.That(shortUser.Username, Is.EqualTo(user.Username));

            var mappedBackUser = shortUser.Adapt<UserModel>(_config);
            Assert.That(mappedBackUser.Id, Is.EqualTo(shortUser.UserId));
            Assert.That(mappedBackUser.Username, Is.EqualTo(shortUser.Username));
        }

        [Test]
        public void Test_FileModel()
        {
            var model_source = new FileModel
            {
                Id = Guid.NewGuid(),
                Name = "Test_File",
                MinioId = "t4f43f3f"
            };
            var dto_source = new FileDto(Guid.NewGuid(), "dfgdf", "fefer", "application/octet-stream");

            var dto_result = model_source.Adapt<FileDto>(_config);
            var model_result = dto_source.Adapt<FileModel>(_config);

            Assert.That(dto_result.Type, Is.EqualTo("application/octet-stream"));
            Assert.That(dto_result.Name, Is.EqualTo(model_source.Name));
            Assert.That(dto_result.MinioId, Is.EqualTo(model_source.MinioId));
            Assert.That(dto_result.Id, Is.EqualTo(model_source.Id));


            Assert.That(model_result.MinioId, Is.EqualTo(dto_source.MinioId));
            Assert.That(model_result.Id, Is.EqualTo(dto_source.Id));
            Assert.That(model_result.Name, Is.EqualTo(dto_source.Name));
        }


        [Test]
        public void Test_GameMember()
        {
            // Arrange
            var member = new GameMember
            {
                Id = 123,
                Name = "Игрок1",
                User = new UserModel
                {
                    Id = "44445ggfdfd",
                    Username = "testuser",
                    Email = "test@example.com",
                    
                },
                File = new FileModel
                {
                    Id = Guid.NewGuid(),
                    Name = "avatar.png",
                }
            };

            // Act
            var dto = member.Adapt<GameMemberDto>(_config);

            // Assert
            Assert.Multiple(() =>
            {
                // Проверяем поля GameMemberDto
                Assert.That(dto.Id, Is.EqualTo(member.Id));
                Assert.That(dto.Name, Is.EqualTo(member.Name));

                // Проверяем вложенный ShortUser
                Assert.That(dto.User, Is.Not.Null);
                Assert.That(dto.User.UserId, Is.EqualTo(member.User.Id));
                Assert.That(dto.User.Username, Is.EqualTo(member.User.Username));

                // Проверяем вложенный FileDto
                Assert.That(dto.File, Is.Not.Null);
                Assert.That(dto.File.MinioId, Is.EqualTo(member.File.MinioId));
                Assert.That(dto.File.Id, Is.EqualTo(member.File.Id));
                Assert.That(dto.File.Name, Is.EqualTo(member.File.Name));
            });


            var newModel = dto.Adapt<GameMember>(_config);
            Assert.Multiple(() =>
            {
                // Проверяем поля GameMemberDto
                Assert.That(dto.Id, Is.EqualTo(newModel.Id));
                Assert.That(dto.Name, Is.EqualTo(newModel.Name));

                // Проверяем вложенный ShortUser
                Assert.That(dto.User, Is.Not.Null);
                Assert.That(dto.User.UserId, Is.EqualTo(newModel.User.Id));
                Assert.That(dto.User.Username, Is.EqualTo(newModel.User.Username));

                // Проверяем вложенный FileDto
                Assert.That(dto.File, Is.Not.Null);
                Assert.That(dto.File.Id, Is.EqualTo(newModel.File.Id));
                Assert.That(dto.File.MinioId, Is.EqualTo(newModel.File.MinioId));
                Assert.That(dto.File.Name, Is.EqualTo(newModel.File.Name));
            });
        }


       

        [Test]
        public void Test_GamePlan()
        {
            // Проверьте, есть ли конфигурация для GameDto → GamePlan
            var originalGamePlan = new GamePlan
            {
                Id = 12345,
                Name = "RoundTrip Игра",
                Active = true,
                Archive = false,
                Deleted = false,
                Phase = Phase.Third,
                CreationTime = new DateTime(2024, 12, 25, 18, 0, 0),
                Members = new List<GameMember>
            {
                new()
                {
                    Id = 10,
                    Name = "RT Игрок1",
                    User = new UserModel { Id = "23d323", Username = "rtuser1", Email = "rt1@test.com" },
                    File = new FileModel { Id = Guid.NewGuid(), Name = "rt1.png", MinioId="rtf1" }
                }
            },
                Template = new FileModel
                {
                    Id = Guid.NewGuid(),
                    Name = "rt_template.pdf",
                    MinioId = "rtf1"
                }
            };

            // Act - полный цикл: GamePlan → GameDto → GamePlan
            var dto = originalGamePlan.Adapt<GameDto>(_config);
            var restoredGamePlan = dto.Adapt<GamePlan>(_config);

            // Assert
            Assert.Multiple(() =>
            {
                // Основные поля
                Assert.That(restoredGamePlan.Id, Is.EqualTo(originalGamePlan.Id));
                Assert.That(restoredGamePlan.Name, Is.EqualTo(originalGamePlan.Name));
                Assert.That(restoredGamePlan.Phase, Is.EqualTo(originalGamePlan.Phase));
                Assert.That(restoredGamePlan.Active, Is.EqualTo(originalGamePlan.Active));
                Assert.That(restoredGamePlan.Archive, Is.EqualTo(originalGamePlan.Archive));
                Assert.That(restoredGamePlan.CreationTime, Is.EqualTo(originalGamePlan.CreationTime));

                // Члены команды
                Assert.That(restoredGamePlan.Members, Has.Count.EqualTo(1));
                Assert.That(restoredGamePlan.Members[0].Id, Is.EqualTo(originalGamePlan.Members[0].Id));
                Assert.That(restoredGamePlan.Members[0].Name, Is.EqualTo(originalGamePlan.Members[0].Name));
                Assert.That(restoredGamePlan.Members[0].User.Id, Is.EqualTo(originalGamePlan.Members[0].User.Id));
                Assert.That(restoredGamePlan.Members[0].User.Username, Is.EqualTo(originalGamePlan.Members[0].User.Username));
                Assert.That(restoredGamePlan.Members[0].File.Id, Is.EqualTo(originalGamePlan.Members[0].File.Id));
                Assert.That(restoredGamePlan.Members[0].File.Name, Is.EqualTo(originalGamePlan.Members[0].File.Name));

                // Шаблон
                Assert.That(restoredGamePlan.Template.Id, Is.EqualTo(originalGamePlan.Template.Id));
                Assert.That(restoredGamePlan.Template.Name, Is.EqualTo(originalGamePlan.Template.Name));
            });
        }
    }


}
