
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text.Json;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets("7246c12a-62ab-4582-a013-3d33c6bb0b59")
    .Build();

var token = configuration["HubSpot:AccessToken"];

using var client = new HttpClient();
client.BaseAddress = new Uri("https://api.hubapi.com");
client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", token);

async Task Consultar(string titulo, string endpoint)
{
    Console.WriteLine($"\n========== {titulo} ==========");

    var response = await client.GetAsync(endpoint);
    var content = await response.Content.ReadAsStringAsync();

    Console.WriteLine($"Status HTTP: {(int)response.StatusCode}");

    using var document = JsonDocument.Parse(content);

    Console.WriteLine(JsonSerializer.Serialize(
        document.RootElement,
        new JsonSerializerOptions { WriteIndented = true }
    ));
}

await Consultar(
    "CONTATO CRIADO",
    "/crm/v3/objects/contacts/266716710281?properties=email,firstname,lastname,phone"
);

await Consultar(
    "NEGÓCIO CRIADO",
    "/crm/v3/objects/deals/68925739106?properties=dealname,pipeline,dealstage,id_do_lead_casa_dos_sonhos"
);
