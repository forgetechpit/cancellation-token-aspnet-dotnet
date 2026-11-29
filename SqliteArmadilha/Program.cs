using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

// Armadilha: o SQLite não tem E/S assíncrona. Cancelar o token não interrompe a consulta.
const long n = 50_000_000;
var sql = $"WITH RECURSIVE c(x) AS (SELECT 1 UNION ALL SELECT x + 1 FROM c WHERE x < {n}) SELECT count(*) AS \"Value\" FROM c";

await Medir("sem token", CancellationToken.None);
await Medir("com token cancelado em 0,3 s", new CancellationTokenSource(300).Token);

async Task Medir(string rotulo, CancellationToken ct)
{
    await using var db = new Ctx();
    var sw = Stopwatch.StartNew();
    try
    {
        var r = await db.Database.SqlQueryRaw<long>(sql).SingleAsync(ct);
        Console.WriteLine($"{rotulo}: terminou em {sw.Elapsed.TotalSeconds:F1} s (resultado {r})");
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"{rotulo}: OperationCanceledException só depois de {sw.Elapsed.TotalSeconds:F1} s");
    }
}

class Ctx : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder o) => o.UseSqlite("Data Source=:memory:");
}
