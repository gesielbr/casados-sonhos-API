using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarOgImagemImovel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OgImagemAlt",
                table: "Imoveis",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OgImagemAltura",
                table: "Imoveis",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OgImagemLargura",
                table: "Imoveis",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OgImagemTipo",
                table: "Imoveis",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OgImagemUrl",
                table: "Imoveis",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Imoveis_OgImagem",
                table: "Imoveis",
                sql: "(\"OgImagemUrl\" IS NULL AND \"OgImagemAlt\" IS NULL AND \"OgImagemTipo\" IS NULL AND \"OgImagemLargura\" IS NULL AND \"OgImagemAltura\" IS NULL) OR (\"OgImagemUrl\" IS NOT NULL AND \"OgImagemAlt\" IS NOT NULL AND \"OgImagemTipo\" IN ('image/jpeg', 'image/png', 'image/webp') AND \"OgImagemLargura\" > 0 AND \"OgImagemAltura\" > 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Imoveis_OgImagem",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "OgImagemAlt",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "OgImagemAltura",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "OgImagemLargura",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "OgImagemTipo",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "OgImagemUrl",
                table: "Imoveis");
        }
    }
}
