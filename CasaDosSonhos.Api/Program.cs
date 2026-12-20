using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Security;
using CasaDosSonhos.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Neon")));

builder.Services.AddHttpClient<HubSpotService>();
builder.Services.AddScoped<LeadAttributionService>();
builder.Services.AddScoped<AdminApiKeyFilter>();
builder.Services.AddScoped<AdminApiKeyEndpointFilter>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
        policy.SetIsOriginAllowed(origin =>
   origin.StartsWith("http://127.0.0.1") ||
   origin.StartsWith("http://localhost") ||
   origin.EndsWith(".vercel.app") ||
   origin == "https://www.casadossonhosluxo.com.br" ||
   origin == "https://casadossonhosluxo.com.br")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Angular");
app.UseStaticFiles();
app.MapControllers();

app.MapGet("/api/db-check", async (AppDbContext db, ILogger<Program> logger) =>
{
    try
    {
        var podeConectar = await db.Database.CanConnectAsync();
        return Results.Ok(new { podeConectar });
    }
    catch (Exception ex)
    {
                logger.LogError("Falha na verificação de conexão com o banco. Tipo de erro: {TipoErro}", ex.GetType().Name);
        return Results.Json(new { erro = "Não foi possível verificar a conexão com o banco de dados." }, statusCode: 500);
    }
}).AddEndpointFilter<AdminApiKeyEndpointFilter>();

app.Run();
