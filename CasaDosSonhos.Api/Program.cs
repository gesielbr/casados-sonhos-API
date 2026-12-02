using CasaDosSonhos.Api.Data;
using CasaDosSonhos.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Neon")));

builder.Services.AddHttpClient<HubSpotService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
        policy.SetIsOriginAllowed(origin =>
           origin.StartsWith("http://127.0.0.1") ||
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

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/db-check", async (AppDbContext db) =>
{
    try
    {
        var podeConectar = await db.Database.CanConnectAsync();
        return Results.Ok(new { podeConectar });
    }
    catch (Exception ex)
    {
        return Results.Json(new
        {
            erro = ex.Message,
            detalhe = ex.InnerException?.Message
        }, statusCode: 500);
    }
});

app.Run();