using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CasaDosSonhos.Api.Migrations
{
    /// <inheritdoc />
    public partial class NeonNegociosFunil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE ""WebhookLogs""
                SET ""LeadId"" = NULL
                WHERE ""LeadId"" IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM ""Leads"" l WHERE l.""Id"" = ""WebhookLogs"".""LeadId""
                  );

                UPDATE ""WebhookLogs""
                SET ""EventoId"" = NULL
                WHERE ""EventoId"" IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM ""Eventos"" e WHERE e.""Id"" = ""WebhookLogs"".""EventoId""
                  );
            ");

            migrationBuilder.AddColumn<int>(
                name: "HttpStatusCode",
                table: "WebhookLogs",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "WebhookLogs",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProximaTentativaEm",
                table: "WebhookLogs",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimaTentativaEm",
                table: "WebhookLogs",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "WebhookLogs",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTime>(
                name: "HubspotSincronizadoEm",
                table: "Leads",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HubspotSyncStatus",
                table: "Leads",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Pendente");

            migrationBuilder.AddColumn<string>(
                name: "HubspotUltimoErro",
                table: "Leads",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaginaDeOrigem",
                table: "Leads",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Referrer",
                table: "Leads",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Leads",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.Sql("ALTER TABLE \"Leads\" ADD COLUMN IF NOT EXISTS \"UserCity\" text;");

            migrationBuilder.Sql("ALTER TABLE \"Leads\" ADD COLUMN IF NOT EXISTS \"UserCountry\" text;");

            migrationBuilder.Sql("ALTER TABLE \"Leads\" ADD COLUMN IF NOT EXISTS \"UserRegion\" text;");

            migrationBuilder.Sql("ALTER TABLE \"Leads\" ADD COLUMN IF NOT EXISTS \"VisitorId\" text;");

            migrationBuilder.AddColumn<bool>(
                name: "EhFechado",
                table: "EstagiosFunil",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EhGanho",
                table: "EstagiosFunil",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "HubspotPipelineId",
                table: "EstagiosFunil",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HubspotStageId",
                table: "EstagiosFunil",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Probabilidade",
                table: "EstagiosFunil",
                type: "numeric(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Corretores",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Corretores",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Corretores",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HubspotOwnerId",
                table: "Corretores",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Corretores",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.CreateTable(
                name: "Negocios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LeadId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: true),
                    ImovelId = table.Column<Guid>(type: "uuid", nullable: true),
                    CorretorId = table.Column<Guid>(type: "uuid", nullable: true),
                    EstagioFunilId = table.Column<Guid>(type: "uuid", nullable: true),
                    Nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    HubspotDealId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    HubspotContactId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    HubspotPipelineId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    HubspotStageId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    ValorSolicitado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Probabilidade = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: true),
                    ValorPonderado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Origem = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TipoNegocio = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TipoImovelNegociado = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Prioridade = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Descricao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DataPrevistaFechamento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DataFechamento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StatusSincronizacao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Pendente"),
                    SincronizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UltimoErroSincronizacao = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Negocios", x => x.Id);
                    table.CheckConstraint("CK_Negocios_Probabilidade", "\"Probabilidade\" IS NULL OR (\"Probabilidade\" >= 0 AND \"Probabilidade\" <= 1)");
                    table.CheckConstraint("CK_Negocios_StatusSincronizacao", "\"StatusSincronizacao\" IN ('Pendente', 'Parcial', 'Sincronizado', 'Falha')");
                    table.CheckConstraint("CK_Negocios_Valores", "(\"Valor\" IS NULL OR \"Valor\" >= 0) AND (\"ValorSolicitado\" IS NULL OR \"ValorSolicitado\" >= 0) AND (\"ValorPonderado\" IS NULL OR \"ValorPonderado\" >= 0)");
                    table.ForeignKey(
                        name: "FK_Negocios_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Negocios_Corretores_CorretorId",
                        column: x => x.CorretorId,
                        principalTable: "Corretores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Negocios_EstagiosFunil_EstagioFunilId",
                        column: x => x.EstagioFunilId,
                        principalTable: "EstagiosFunil",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Negocios_Imoveis_ImovelId",
                        column: x => x.ImovelId,
                        principalTable: "Imoveis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Negocios_Leads_LeadId",
                        column: x => x.LeadId,
                        principalTable: "Leads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EstagiosFunil",
                columns: new[] { "Id", "Ativo", "HubspotPipelineId", "HubspotStageId", "Nome", "Ordem", "Probabilidade" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000101"), true, "default", "1504084044", "Novo lead", 1, 0.10m });

            migrationBuilder.CreateIndex(
                name: "IX_WebhookLogs_CreatedAt",
                table: "WebhookLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_WebhookLogs_Destino_Status",
                table: "WebhookLogs",
                columns: new[] { "Destino", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_WebhookLogs_EventoId",
                table: "WebhookLogs",
                column: "EventoId");

            migrationBuilder.CreateIndex(
                name: "IX_WebhookLogs_IdempotencyKey",
                table: "WebhookLogs",
                column: "IdempotencyKey",
                unique: true,
                filter: "\"IdempotencyKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WebhookLogs_LeadId",
                table: "WebhookLogs",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_WebhookLogs_ProximaTentativaEm",
                table: "WebhookLogs",
                column: "ProximaTentativaEm");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_CreatedAt",
                table: "Leads",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_Email",
                table: "Leads",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_FormularioDeOrigem",
                table: "Leads",
                column: "FormularioDeOrigem");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_HubspotContactId",
                table: "Leads",
                column: "HubspotContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_HubspotDealId",
                table: "Leads",
                column: "HubspotDealId",
                unique: true,
                filter: "\"HubspotDealId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_HubspotSyncStatus",
                table: "Leads",
                column: "HubspotSyncStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_OrigemDoLead",
                table: "Leads",
                column: "OrigemDoLead");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_VisitorId",
                table: "Leads",
                column: "VisitorId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Leads_HubspotSyncStatus",
                table: "Leads",
                sql: "\"HubspotSyncStatus\" IN ('Pendente', 'Parcial', 'Sincronizado', 'Falha')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Leads_ImovelCorretor",
                table: "Leads",
                sql: "(\"ImovelId\" IS NULL AND \"CorretorId\" IS NULL) OR (\"ImovelId\" IS NOT NULL AND \"CorretorId\" IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_EstagiosFunil_HubspotPipelineId_HubspotStageId",
                table: "EstagiosFunil",
                columns: new[] { "HubspotPipelineId", "HubspotStageId" },
                unique: true,
                filter: "\"HubspotPipelineId\" IS NOT NULL AND \"HubspotStageId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EstagiosFunil_Ordem",
                table: "EstagiosFunil",
                column: "Ordem");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EstagiosFunil_GanhoFechado",
                table: "EstagiosFunil",
                sql: "\"EhGanho\" = false OR \"EhFechado\" = true");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EstagiosFunil_Probabilidade",
                table: "EstagiosFunil",
                sql: "\"Probabilidade\" IS NULL OR (\"Probabilidade\" >= 0 AND \"Probabilidade\" <= 1)");

            migrationBuilder.CreateIndex(
                name: "IX_Corretores_Ativo",
                table: "Corretores",
                column: "Ativo");

            migrationBuilder.CreateIndex(
                name: "IX_Corretores_Email",
                table: "Corretores",
                column: "Email",
                unique: true,
                filter: "\"Email\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Corretores_HubspotOwnerId",
                table: "Corretores",
                column: "HubspotOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_ClienteId",
                table: "Negocios",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_CorretorId",
                table: "Negocios",
                column: "CorretorId");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_CreatedAt",
                table: "Negocios",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_EstagioFunilId",
                table: "Negocios",
                column: "EstagioFunilId");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_HubspotContactId",
                table: "Negocios",
                column: "HubspotContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_HubspotDealId",
                table: "Negocios",
                column: "HubspotDealId",
                unique: true,
                filter: "\"HubspotDealId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_ImovelId",
                table: "Negocios",
                column: "ImovelId");

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_LeadId",
                table: "Negocios",
                column: "LeadId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Negocios_StatusSincronizacao",
                table: "Negocios",
                column: "StatusSincronizacao");

            migrationBuilder.AddForeignKey(
                name: "FK_WebhookLogs_Eventos_EventoId",
                table: "WebhookLogs",
                column: "EventoId",
                principalTable: "Eventos",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_WebhookLogs_Leads_LeadId",
                table: "WebhookLogs",
                column: "LeadId",
                principalTable: "Leads",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
            migrationBuilder.Sql(@"
                UPDATE ""Leads""
                SET
                    ""UpdatedAt"" = ""CreatedAt"",
                    ""HubspotSyncStatus"" = CASE
                        WHEN ""HubspotDealId"" IS NOT NULL THEN 'Sincronizado'
                        WHEN ""HubspotContactId"" IS NOT NULL THEN 'Parcial'
                        ELSE 'Pendente'
                    END,
                    ""HubspotSincronizadoEm"" = CASE
                        WHEN ""HubspotDealId"" IS NOT NULL THEN ""CreatedAt""
                        ELSE NULL
                    END;

                UPDATE ""WebhookLogs""
                SET
                    ""UpdatedAt"" = ""CreatedAt"",
                    ""UltimaTentativaEm"" = COALESCE(""UltimaTentativaEm"", ""CreatedAt"");

                INSERT INTO ""Negocios"" (
                    ""Id"", ""LeadId"", ""ClienteId"", ""ImovelId"", ""CorretorId"",
                    ""EstagioFunilId"", ""Nome"", ""HubspotDealId"", ""HubspotContactId"",
                    ""HubspotPipelineId"", ""HubspotStageId"", ""Valor"", ""ValorSolicitado"",
                    ""Probabilidade"", ""ValorPonderado"", ""Origem"", ""TipoNegocio"",
                    ""TipoImovelNegociado"", ""Prioridade"", ""Descricao"",
                    ""DataPrevistaFechamento"", ""DataFechamento"", ""StatusSincronizacao"",
                    ""SincronizadoEm"", ""UltimoErroSincronizacao"", ""CreatedAt"", ""UpdatedAt""
                )
                SELECT
                    gen_random_uuid(),
                    l.""Id"",
                    NULL,
                    l.""ImovelId"",
                    l.""CorretorId"",
                    e.""Id"",
                    LEFT(l.""Nome"" || ' - ' || COALESCE(i.""Nome"", 'Lead home'), 200),
                    l.""HubspotDealId"",
                    l.""HubspotContactId"",
                    'default',
                    '1504084044',
                    i.""Preco"",
                    i.""Preco"",
                    COALESCE(e.""Probabilidade"", 0.10),
                    CASE
                        WHEN i.""Preco"" IS NULL THEN NULL
                        ELSE i.""Preco"" * COALESCE(e.""Probabilidade"", 0.10)
                    END,
                    l.""OrigemDoLead"",
                    'newbusiness',
                    i.""TipoImovel"",
                    NULL,
                    l.""Mensagem"",
                    date_trunc('day', l.""CreatedAt"") + INTERVAL '90 days',
                    NULL,
                    CASE
                        WHEN l.""HubspotDealId"" IS NOT NULL THEN 'Sincronizado'
                        WHEN l.""HubspotContactId"" IS NOT NULL THEN 'Parcial'
                        ELSE 'Pendente'
                    END,
                    CASE
                        WHEN l.""HubspotDealId"" IS NOT NULL THEN l.""CreatedAt""
                        ELSE NULL
                    END,
                    NULL,
                    l.""CreatedAt"",
                    l.""CreatedAt""
                FROM ""Leads"" l
                LEFT JOIN ""Imoveis"" i ON i.""Id"" = l.""ImovelId""
                LEFT JOIN ""EstagiosFunil"" e ON e.""HubspotStageId"" = '1504084044'
                ON CONFLICT (""LeadId"") DO NOTHING;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WebhookLogs_Eventos_EventoId",
                table: "WebhookLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_WebhookLogs_Leads_LeadId",
                table: "WebhookLogs");

            migrationBuilder.DropTable(
                name: "Negocios");

            migrationBuilder.DropIndex(
                name: "IX_WebhookLogs_CreatedAt",
                table: "WebhookLogs");

            migrationBuilder.DropIndex(
                name: "IX_WebhookLogs_Destino_Status",
                table: "WebhookLogs");

            migrationBuilder.DropIndex(
                name: "IX_WebhookLogs_EventoId",
                table: "WebhookLogs");

            migrationBuilder.DropIndex(
                name: "IX_WebhookLogs_IdempotencyKey",
                table: "WebhookLogs");

            migrationBuilder.DropIndex(
                name: "IX_WebhookLogs_LeadId",
                table: "WebhookLogs");

            migrationBuilder.DropIndex(
                name: "IX_WebhookLogs_ProximaTentativaEm",
                table: "WebhookLogs");

            migrationBuilder.DropIndex(
                name: "IX_Leads_CreatedAt",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_Email",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_FormularioDeOrigem",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_HubspotContactId",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_HubspotDealId",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_HubspotSyncStatus",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_OrigemDoLead",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_Leads_VisitorId",
                table: "Leads");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Leads_HubspotSyncStatus",
                table: "Leads");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Leads_ImovelCorretor",
                table: "Leads");

            migrationBuilder.DropIndex(
                name: "IX_EstagiosFunil_HubspotPipelineId_HubspotStageId",
                table: "EstagiosFunil");

            migrationBuilder.DropIndex(
                name: "IX_EstagiosFunil_Ordem",
                table: "EstagiosFunil");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EstagiosFunil_GanhoFechado",
                table: "EstagiosFunil");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EstagiosFunil_Probabilidade",
                table: "EstagiosFunil");

            migrationBuilder.DropIndex(
                name: "IX_Corretores_Ativo",
                table: "Corretores");

            migrationBuilder.DropIndex(
                name: "IX_Corretores_Email",
                table: "Corretores");

            migrationBuilder.DropIndex(
                name: "IX_Corretores_HubspotOwnerId",
                table: "Corretores");

            migrationBuilder.DeleteData(
                table: "EstagiosFunil",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000101"));

            migrationBuilder.DropColumn(
                name: "HttpStatusCode",
                table: "WebhookLogs");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "WebhookLogs");

            migrationBuilder.DropColumn(
                name: "ProximaTentativaEm",
                table: "WebhookLogs");

            migrationBuilder.DropColumn(
                name: "UltimaTentativaEm",
                table: "WebhookLogs");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "WebhookLogs");

            migrationBuilder.DropColumn(
                name: "HubspotSincronizadoEm",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "HubspotSyncStatus",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "HubspotUltimoErro",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "PaginaDeOrigem",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "Referrer",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "EhFechado",
                table: "EstagiosFunil");

            migrationBuilder.DropColumn(
                name: "EhGanho",
                table: "EstagiosFunil");

            migrationBuilder.DropColumn(
                name: "HubspotPipelineId",
                table: "EstagiosFunil");

            migrationBuilder.DropColumn(
                name: "HubspotStageId",
                table: "EstagiosFunil");

            migrationBuilder.DropColumn(
                name: "Probabilidade",
                table: "EstagiosFunil");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Corretores");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Corretores");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Corretores");

            migrationBuilder.DropColumn(
                name: "HubspotOwnerId",
                table: "Corretores");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Corretores");
        }
    }
}
