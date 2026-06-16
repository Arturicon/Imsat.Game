using Imsat.Game.Server.Model.DbContexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.AuxiliaryClasses
{
    internal static class WebHostBuilderExtensions
    {
        public static IWebHostBuilder SetDbConnectionString(this IWebHostBuilder webHostBuilder, string connectionString)
        {
            webHostBuilder.ConfigureAppConfiguration((host, configBuilder) =>
            {
                configBuilder.AddInMemoryCollection(
                    new List<KeyValuePair<string, string>>
                    {
                        KeyValuePair.Create("ConnectionStrings:PostgresConnection", connectionString)
                    });
            });
            return webHostBuilder;
        }

        public static IWebHostBuilder EnsureCreatedDatabase(this IWebHostBuilder webHostBuilder, string connectionString)
        {
            webHostBuilder.ConfigureTestServices(services =>
            {
                services.AddDbContext<GamePlanDbContext>(options => options.UseNpgsql(connectionString));
                var db = services.BuildServiceProvider().GetRequiredService<GamePlanDbContext>();
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
            });
            return webHostBuilder;
        }
    }
}
