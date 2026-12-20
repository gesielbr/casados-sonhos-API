using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Security;
using CasaDosSonhos.Api.Services;
using Microsoft.EntityFrameworkCore;

using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("leads", httpContext =>
    {
        var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        var ip = forwardedFor?.Split(',')[0].Trim();

        if (string.IsNullOrWhiteSpace(ip))
        {
            ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            ip,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0
            });
    });
});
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
        policy.WithOrigins(
                "http://localhost:4200",
                "http://127.0.0.1:4200",
                "https://casadossonhosluxo.com.br",
                "https://www.casadossonhosluxo.com.br",
                "https://casa-dos-sonhos-angular-orca.vercel.app")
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
app.UseRateLimiter();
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
