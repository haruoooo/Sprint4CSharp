using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiscoApostaV2.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_USER",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Nome = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "DATE", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_USER", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ATENDIMENTO_CONSULTA",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    AppUserId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DataHora = table.Column<DateTime>(type: "DATE", nullable: false),
                    Profissional = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    Observacoes = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ATENDIMENTO_CONSULTA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ATENDIMENTO_CONSULTA_APP_USER_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "APP_USER",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EVENTO_RISCO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    AppUserId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Tipo = table.Column<string>(type: "NVARCHAR2(60)", maxLength: 60, nullable: false),
                    DataHora = table.Column<DateTime>(type: "DATE", nullable: false),
                    Descricao = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EVENTO_RISCO", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EVENTO_RISCO_APP_USER_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "APP_USER",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ATENDIMENTO_CONSULTA_AppUserId",
                table: "ATENDIMENTO_CONSULTA",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EVENTO_RISCO_AppUserId",
                table: "EVENTO_RISCO",
                column: "AppUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ATENDIMENTO_CONSULTA");

            migrationBuilder.DropTable(
                name: "EVENTO_RISCO");

            migrationBuilder.DropTable(
                name: "APP_USER");
        }
    }
}
