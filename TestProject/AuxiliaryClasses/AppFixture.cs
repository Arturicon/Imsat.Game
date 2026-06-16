using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using DotNet.Testcontainers.Containers;
using Testcontainers.PostgreSql;
using Imsat.Game.Server.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Threading.Tasks;
using DotNet.Testcontainers.Builders;
using System;
using Npgsql;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Microsoft.AspNetCore.TestHost;
using Imsat.Game.Server.Services;

namespace TestProject.AuxiliaryClasses
{
    class AppFixture : WebApplicationFactory<Program>
    {
        private readonly Action<IWebHostBuilder> _buildWebHost;
        public AppFixture(Action<IWebHostBuilder> buildWebHost) 
        {
            _buildWebHost = buildWebHost;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            _buildWebHost?.Invoke(builder);
        }

    }
}


