using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class CompletarEstagiosFunil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EstagiosFunil",
                columns: new[] { "Id", "Ativo", "HubspotPipelineId", "HubspotStageId", "Nome", "Ordem", "Probabilidade" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000102"), true, "default", "1504376669", "Qualificação do comprador", 2, 0.10m },
                    { new Guid("00000000-0000-0000-0000-000000000103"), true, "default", "1504376670", "Seleção de propriedades", 3, 0.30m },
                    { new Guid("00000000-0000-0000-0000-000000000104"), true, "default", "1504376671", "Visualização de propriedades", 4, 0.40m },
                    { new Guid("00000000-0000-0000-0000-000000000105"), true, "default", "1509286440", "Rascunho da oferta", 5, 0.60m },
                    { new Guid("00000000-0000-0000-0000-000000000106"), true, "default", "1509153024", "Negociação", 6, 0.80m },
                    { new Guid("00000000-0000-0000-0000-000000000107"), true, "default", "1509153025", "Aprovação de empréstimos", 7, 0.90m }
                });

            migrationBuilder.InsertData(
                table: "EstagiosFunil",
                columns: new[] { "Id", "Ativo", "EhFechado", "EhGanho", "HubspotPipelineId", "HubspotStageId", "Nome", "Ordem", "Probabilidade" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000108"), true, true, true, "default", "1509153026", "Propriedade vendida", 8, 1.00m });

            migrationBuilder.InsertData(
                table: "EstagiosFunil",
                columns: new[] { "Id", "Ativo", "EhFechado", "HubspotPipelineId", "HubspotStageId", "Nome", "Ordem", "Probabilidade" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000109"), true, true, "default", "1509153027", "Negócio perdido", 9, 0.00m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000102"));

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000103"));

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000104"));

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000105"));

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000106"));

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000107"));

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000108"));

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000109"));
        }
    }
}
