using CancellationTokenDemo.Api;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CancellationTokenDemo.Tests;

public class RelatorioServiceTests
{
    [Fact]
    public async Task Com_token_cancelado_interrompe_a_consulta_rapidamente()
    {
        var dbFile = Path.Combine(Path.GetTempPath(), $"cts-demo-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<AppDb>().UseSqlite($"Data Source={dbFile}").Options;

        await using var db = new AppDb(options);
        await db.Database.EnsureCreatedAsync();
        var svc = new RelatorioService(db);

        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // Trabalho grande: sem cancelamento levaria muito mais que 2s.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => svc.ContarEmMemoriaAsync(10_000_000_000, cts.Token));

        sw.Stop();
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(2), $"Demorou {sw.Elapsed.TotalSeconds:F2}s");

        await db.Database.EnsureDeletedAsync();
    }
}
