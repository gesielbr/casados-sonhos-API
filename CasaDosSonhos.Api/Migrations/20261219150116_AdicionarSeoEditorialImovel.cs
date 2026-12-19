using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarSeoEditorialImovel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SeoDescricao",
                table: "Imoveis",
                type: "character varying(180)",
                maxLength: 180,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeoTitulo",
                table: "Imoveis",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SeoDescricao",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "SeoTitulo",
                table: "Imoveis");
        }
    }
}
