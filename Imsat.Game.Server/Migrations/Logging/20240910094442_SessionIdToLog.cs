using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Imsat.Game.Server.Migrations.Logging
{
    public partial class SessionIdToLog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SessionId",
                schema: "loggame",
                table: "Logs",
                type: "integer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SessionId",
                schema: "loggame",
                table: "Logs");
        }
    }
}
