using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CancellationTokenDemo.Api;

// Simula uma consulta pesada no banco (CTE recursiva no PostgreSQL).
// Mesma consulta nos dois métodos: a única diferença é propagar ou não o CancellationToken.
// Loga o tempo real da consulta no servidor, para medir sem depender do cliente.
public class RelatorioService(AppDb db, ILogger<RelatorioService> log)
{
    public async Task<long> ContarSemTokenAsync(long n)
    {
        var sw = Stopwatch.StartNew();
        var r = await db.Database.SqlQueryRaw<long>(Sql(n)).SingleAsync();
        log.LogInformation("MEDICAO sem-token concluiu em {Seg:F2}s (sem cancelamento)", sw.Elapsed.TotalSeconds);
        return r;
    }

    public async Task<long> ContarComTokenAsync(long n, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var r = await db.Database.SqlQueryRaw<long>(Sql(n)).SingleAsync(ct);
            log.LogInformation("MEDICAO com-token concluiu em {Seg:F2}s", sw.Elapsed.TotalSeconds);
            return r;
        }
        catch (OperationCanceledException)
        {
            log.LogInformation("MEDICAO com-token cancelado em {Seg:F2}s", sw.Elapsed.TotalSeconds);
            throw;
        }
    }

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
