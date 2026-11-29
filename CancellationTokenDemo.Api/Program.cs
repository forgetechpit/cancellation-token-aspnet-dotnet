using CancellationTokenDemo.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDb>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")
        ?? "Host=localhost;Port=5432;Database=cts;Username=postgres;Password=postgres"));
builder.Services.AddScoped<RelatorioService>();

var app = builder.Build();

// Cliente desistiu: o OperationCanceledException é esperado, não é erro. Registra como informação e responde 499.
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (OperationCanceledException) when (ctx.RequestAborted.IsCancellationRequested)
    {
        app.Logger.LogInformation("Request cancelado pelo cliente: {Path}", ctx.Request.Path);
        ctx.Response.StatusCode = 499;
    }
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    await db.Database.EnsureCreatedAsync();
}

// Sem propagar o token: a query roda até o fim mesmo com o cliente desconectado.
app.MapGet("/relatorio/sem-token", async (RelatorioService svc, long? n) =>
    Results.Ok(new { contagem = await svc.ContarSemTokenAsync(n ?? 50_000_000) }));

// Com o token do request: a query para quando o cliente desconecta.
app.MapGet("/relatorio/com-token", async (RelatorioService svc, CancellationToken ct, long? n) =>
    Results.Ok(new { contagem = await svc.ContarComTokenAsync(n ?? 50_000_000, ct) }));

app.MapGet("/produtos", async (AppDb db, CancellationToken ct) =>
    Results.Ok(await db.Produtos.AsNoTracking().ToListAsync(ct)));

app.Run();

public partial class Program { }
