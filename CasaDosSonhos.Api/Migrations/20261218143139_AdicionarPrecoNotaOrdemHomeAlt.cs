using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarPrecoNotaOrdemHomeAlt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Imagens_ImovelId",
                table: "Imagens");

            migrationBuilder.AddColumn<int>(
                name: "OrdemHome",
                table: "Imoveis",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrecoNota",
                table: "Imoveis",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Alt",
                table: "Imagens",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Imoveis_OrdemHome",
                table: "Imoveis",
                column: "OrdemHome",
                unique: true,
                filter: "\"OrdemHome\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Imagens_ImovelId",
                table: "Imagens",
                column: "ImovelId",
                unique: true,
                filter: "\"IsPrincipal\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Imagens_ImovelId_Ordem",
                table: "Imagens",
                columns: new[] { "ImovelId", "Ordem" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Imoveis_OrdemHome",
                table: "Imoveis");

            migrationBuilder.DropIndex(
                name: "IX_Imagens_ImovelId",
                table: "Imagens");

            migrationBuilder.DropIndex(
                name: "IX_Imagens_ImovelId_Ordem",
                table: "Imagens");

            migrationBuilder.DropColumn(
                name: "OrdemHome",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "PrecoNota",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "Alt",
                table: "Imagens");

            migrationBuilder.CreateIndex(
                name: "IX_Imagens_ImovelId",
                table: "Imagens",
                column: "ImovelId");
        }
    }
}
