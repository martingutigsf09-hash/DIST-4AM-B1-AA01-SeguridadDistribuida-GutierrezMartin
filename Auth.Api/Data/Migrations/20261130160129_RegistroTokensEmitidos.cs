using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auth.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261130160129_RegistroTokensEmitidos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TokensEmitidos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Correo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Identificador = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                HashToken = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                EmitidoEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpiraEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TokensEmitidos", x => x.Id);
                table.ForeignKey(
                    name: "FK_TokensEmitidos_AspNetUsers_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_TokensEmitidos_Correo",
            table: "TokensEmitidos",
            column: "Correo");

        migrationBuilder.CreateIndex(
            name: "IX_TokensEmitidos_Identificador",
            table: "TokensEmitidos",
            column: "Identificador",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TokensEmitidos_UsuarioId",
            table: "TokensEmitidos",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TokensEmitidos");
    }
}
