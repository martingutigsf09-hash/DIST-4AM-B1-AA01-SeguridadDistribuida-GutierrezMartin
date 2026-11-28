using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notificaciones.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261127154934_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EnviosCorreo",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Destinatario = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Asunto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CreadoEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                EnviadoEnUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                Error = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EnviosCorreo", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EnviosCorreo");
    }
}
