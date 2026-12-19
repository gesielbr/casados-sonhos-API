using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarClassificacaoEGaleriaImovel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GaleriaLayout",
                table: "Imoveis",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PadraoImovel",
                table: "Imoveis",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "alto-padrao");

            migrationBuilder.AddColumn<string>(
                name: "RotuloBusca",
                table: "Imoveis",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoImovel",
                table: "Imoveis",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "casa");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Imoveis_GaleriaLayout",
                table: "Imoveis",
                sql: "\"GaleriaLayout\" IS NULL OR \"GaleriaLayout\" IN ('lateral', 'palco')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Imoveis_PadraoImovel",
                table: "Imoveis",
                sql: "\"PadraoImovel\" IN ('luxo', 'alto-padrao', 'padrao')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Imoveis_TipoImovel",
                table: "Imoveis",
                sql: "\"TipoImovel\" IN ('casa', 'apartamento', 'terreno', 'cobertura', 'sitio', 'chacara', 'comercial')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Imoveis_GaleriaLayout",
                table: "Imoveis");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Imoveis_PadraoImovel",
                table: "Imoveis");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Imoveis_TipoImovel",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "GaleriaLayout",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "PadraoImovel",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "RotuloBusca",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "TipoImovel",
                table: "Imoveis");
        }
    }
}
