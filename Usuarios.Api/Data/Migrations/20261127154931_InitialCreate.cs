using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Usuarios.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261127154931_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Perfiles",
            columns: table => new
            {
                UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Correo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                CreadoEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ActualizadoEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Perfiles", x => x.UsuarioId);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Perfiles_Correo",
            table: "Perfiles",
            column: "Correo",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Perfiles");
    }
}
