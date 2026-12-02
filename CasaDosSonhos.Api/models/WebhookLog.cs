
using Microsoft.Extensions.Configuration;
using Npgsql;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets("7246c12a-62ab-4582-a013-3d33c6bb0b59")
    .Build();

var connectionString = configuration.GetConnectionString("Neon");

await using var connection = new NpgsqlConnection(connectionString);
await connection.OpenAsync();

var leadId = Guid.Parse("5fdfc9db-71cb-4c63-8aba-6614ca8dfbd9");

const string sql = """
    SELECT "TipoEvento", "Status", "Resposta", "CreatedAt"
    FROM "WebhookLogs"
    WHERE "LeadId" = @leadId
    ORDER BY "CreatedAt" DESC;
    """;

await using var command = new NpgsqlCommand(sql, connection);
command.Parameters.AddWithValue("leadId", leadId);

await using var reader = await command.ExecuteReaderAsync();

Console.WriteLine("=== LOGS DE INTEGRAÇÃO HUBSPOT ===");

while (await reader.ReadAsync())
{
    Console.WriteLine("--------------------------------");
    Console.WriteLine($"Evento: {reader["TipoEvento"]}");
    Console.WriteLine($"Status: {reader["Status"]}");
    Console.WriteLine($"Resposta: {reader["Resposta"]}");
    Console.WriteLine($"Data: {reader["CreatedAt"]}");
}
