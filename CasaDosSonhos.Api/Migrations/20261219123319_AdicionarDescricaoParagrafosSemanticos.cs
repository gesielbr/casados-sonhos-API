using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarDescricaoParagrafosSemanticos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Descricao",
                table: "Imoveis",
                newName: "DescricaoParagrafo1");

            migrationBuilder.Sql(
                "UPDATE \"Imoveis\" SET \"DescricaoParagrafo1\" = '' WHERE \"DescricaoParagrafo1\" IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "DescricaoParagrafo1",
                table: "Imoveis",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescricaoParagrafo2",
                table: "Imoveis",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescricaoParagrafo3",
                table: "Imoveis",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescricaoParagrafo4",
                table: "Imoveis",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescricaoParagrafo4",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "DescricaoParagrafo3",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "DescricaoParagrafo2",
                table: "Imoveis");

            migrationBuilder.AlterColumn<string>(
                name: "DescricaoParagrafo1",
                table: "Imoveis",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: false);

            migrationBuilder.RenameColumn(
                name: "DescricaoParagrafo1",
                table: "Imoveis",
                newName: "Descricao");
        }
    }
}
