using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.AuxiliaryClasses
{
    internal static class TestUtilities
    {
        public static NpgsqlConnectionStringBuilder CreateConnectionString(string host, int port, string password)
        {
            return new NpgsqlConnectionStringBuilder
            {
                Host = host,
                Port = port,
                Database = "test_ci_database",
                Username = "postgres",
                Password = password
            };
        }
    }
}
