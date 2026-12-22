using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Class08.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarPrecosCidade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PrecoBase",
                table: "Cidades",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecoMinuto",
                table: "Cidades",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrecoBase",
                table: "Cidades");

            migrationBuilder.DropColumn(
                name: "PrecoMinuto",
                table: "Cidades");
        }
    }
}
