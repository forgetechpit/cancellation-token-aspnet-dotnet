using Microsoft.EntityFrameworkCore;

namespace CancellationTokenDemo.Api;

// Simula uma consulta pesada no banco (CTE recursiva no SQLite).
// Mesma consulta nos dois métodos: a única diferença é propagar ou não o CancellationToken.
public class RelatorioService(AppDb db)
{
    public Task<long> ContarSemTokenAsync(long n) =>
        db.Database.SqlQueryRaw<long>(Sql(n)).SingleAsync();

    public Task<long> ContarComTokenAsync(long n, CancellationToken ct) =>
        db.Database.SqlQueryRaw<long>(Sql(n)).SingleAsync(ct);

    // Loop em C#: o token é checado a cada iteração, então cancela de fato.
    public Task<long> ContarEmMemoriaAsync(long n, CancellationToken ct) => Task.Run(() =>
    {
        long total = 0;
        for (long i = 0; i < n; i++)
        {
            ct.ThrowIfCancellationRequested();
            total++;
        }
        return total;
    }, ct);

    private static string Sql(long n) =>
        $"WITH RECURSIVE c(x) AS (SELECT 1 UNION ALL SELECT x + 1 FROM c WHERE x < {n}) SELECT count(*) AS \"Value\" FROM c";
}
