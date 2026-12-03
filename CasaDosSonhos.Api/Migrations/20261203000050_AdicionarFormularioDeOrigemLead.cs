using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarFormularioDeOrigemLead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FormularioDeOrigem",
                table: "Leads",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormularioDeOrigem",
                table: "Leads");
        }
    }
}
