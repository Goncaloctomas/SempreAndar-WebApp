using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Class08.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarTrotinetes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "Birthday",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdCidade",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdCriador",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nome",
                table: "AspNetUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Paises",
                columns: table => new
                {
                    IdPais = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdAdmin = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paises", x => x.IdPais);
                    table.ForeignKey(
                        name: "FK_Paises_AspNetUsers_IdAdmin",
                        column: x => x.IdAdmin,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Cidades",
                columns: table => new
                {
                    IdCidade = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    IdPais = table.Column<int>(type: "int", nullable: false),
                    IdAdmin = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cidades", x => x.IdCidade);
                    table.ForeignKey(
                        name: "FK_Cidades_AspNetUsers_IdAdmin",
                        column: x => x.IdAdmin,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Cidades_Paises_IdPais",
                        column: x => x.IdPais,
                        principalTable: "Paises",
                        principalColumn: "IdPais",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Estacionamentos",
                columns: table => new
                {
                    IdEstacionamento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Capacidade = table.Column<int>(type: "int", nullable: false),
                    NAtual = table.Column<int>(type: "int", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    IdCidade = table.Column<int>(type: "int", nullable: false),
                    IdAdmin = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estacionamentos", x => x.IdEstacionamento);
                    table.ForeignKey(
                        name: "FK_Estacionamentos_AspNetUsers_IdAdmin",
                        column: x => x.IdAdmin,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Estacionamentos_Cidades_IdCidade",
                        column: x => x.IdCidade,
                        principalTable: "Cidades",
                        principalColumn: "IdCidade",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Trotinetes",
                columns: table => new
                {
                    IdTrotinete = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Bateria = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<bool>(type: "bit", nullable: false),
                    IdEstacionamento = table.Column<int>(type: "int", nullable: true),
                    IdAdmin = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trotinetes", x => x.IdTrotinete);
                    table.ForeignKey(
                        name: "FK_Trotinetes_AspNetUsers_IdAdmin",
                        column: x => x.IdAdmin,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Trotinetes_Estacionamentos_IdEstacionamento",
                        column: x => x.IdEstacionamento,
                        principalTable: "Estacionamentos",
                        principalColumn: "IdEstacionamento");
                });

            migrationBuilder.CreateTable(
                name: "Alugueres",
                columns: table => new
                {
                    IdAlugar = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataHoraLevantamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataHoraEntrega = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Bateria = table.Column<int>(type: "int", nullable: false),
                    FotoEntrega = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdUtilizador = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdTrotinete = table.Column<int>(type: "int", nullable: false),
                    IdEstLevantamento = table.Column<int>(type: "int", nullable: false),
                    IdEstDeposito = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alugueres", x => x.IdAlugar);
                    table.ForeignKey(
                        name: "FK_Alugueres_AspNetUsers_IdUtilizador",
                        column: x => x.IdUtilizador,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Alugueres_Estacionamentos_IdEstDeposito",
                        column: x => x.IdEstDeposito,
                        principalTable: "Estacionamentos",
                        principalColumn: "IdEstacionamento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Alugueres_Estacionamentos_IdEstLevantamento",
                        column: x => x.IdEstLevantamento,
                        principalTable: "Estacionamentos",
                        principalColumn: "IdEstacionamento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Alugueres_Trotinetes_IdTrotinete",
                        column: x => x.IdTrotinete,
                        principalTable: "Trotinetes",
                        principalColumn: "IdTrotinete",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_IdCidade",
                table: "AspNetUsers",
                column: "IdCidade");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_IdCriador",
                table: "AspNetUsers",
                column: "IdCriador");

            migrationBuilder.CreateIndex(
                name: "IX_Alugueres_IdEstDeposito",
                table: "Alugueres",
                column: "IdEstDeposito");

            migrationBuilder.CreateIndex(
                name: "IX_Alugueres_IdEstLevantamento",
                table: "Alugueres",
                column: "IdEstLevantamento");

            migrationBuilder.CreateIndex(
                name: "IX_Alugueres_IdTrotinete",
                table: "Alugueres",
                column: "IdTrotinete");

            migrationBuilder.CreateIndex(
                name: "IX_Alugueres_IdUtilizador",
                table: "Alugueres",
                column: "IdUtilizador");

            migrationBuilder.CreateIndex(
                name: "IX_Cidades_IdAdmin",
                table: "Cidades",
                column: "IdAdmin");

            migrationBuilder.CreateIndex(
                name: "IX_Cidades_IdPais",
                table: "Cidades",
                column: "IdPais");

            migrationBuilder.CreateIndex(
                name: "IX_Estacionamentos_IdAdmin",
                table: "Estacionamentos",
                column: "IdAdmin");

            migrationBuilder.CreateIndex(
                name: "IX_Estacionamentos_IdCidade",
                table: "Estacionamentos",
                column: "IdCidade");

            migrationBuilder.CreateIndex(
                name: "IX_Paises_IdAdmin",
                table: "Paises",
                column: "IdAdmin");

            migrationBuilder.CreateIndex(
                name: "IX_Trotinetes_IdAdmin",
                table: "Trotinetes",
                column: "IdAdmin");

            migrationBuilder.CreateIndex(
                name: "IX_Trotinetes_IdEstacionamento",
                table: "Trotinetes",
                column: "IdEstacionamento");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetUsers_IdCriador",
                table: "AspNetUsers",
                column: "IdCriador",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Cidades_IdCidade",
                table: "AspNetUsers",
                column: "IdCidade",
                principalTable: "Cidades",
                principalColumn: "IdCidade",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetUsers_IdCriador",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Cidades_IdCidade",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Alugueres");

            migrationBuilder.DropTable(
                name: "Trotinetes");

            migrationBuilder.DropTable(
                name: "Estacionamentos");

            migrationBuilder.DropTable(
                name: "Cidades");

            migrationBuilder.DropTable(
                name: "Paises");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_IdCidade",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_IdCriador",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IdCidade",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IdCriador",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Nome",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Birthday",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
