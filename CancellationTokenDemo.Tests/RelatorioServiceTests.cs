using CancellationTokenDemo.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CancellationTokenDemo.Tests;

public class RelatorioServiceTests
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=cts;Username=postgres;Password=postgres";

    [Fact]
    public async Task Em_memoria_com_token_cancelado_interrompe_rapidamente()
    {
        var options = new DbContextOptionsBuilder<AppDb>().UseNpgsql(ConnectionString).Options;
        await using var db = new AppDb(options);
        var svc = new RelatorioService(db, NullLogger<RelatorioService>.Instance);

        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));
        var sw = System.Diagnostics.Stopwatch.StartNew();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => svc.ContarEmMemoriaAsync(10_000_000_000, cts.Token));

        sw.Stop();
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(2), $"Demorou {sw.Elapsed.TotalSeconds:F2}s");
    }

    [Fact]
    public async Task Consulta_no_banco_com_token_cancelado_interrompe_rapidamente()
    {
        var options = new DbContextOptionsBuilder<AppDb>().UseNpgsql(ConnectionString).Options;
        await using var db = new AppDb(options);
        var svc = new RelatorioService(db, NullLogger<RelatorioService>.Instance);

        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
        var sw = System.Diagnostics.Stopwatch.StartNew();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => svc.ContarComTokenAsync(500_000_000, cts.Token));

        sw.Stop();
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(3), $"Demorou {sw.Elapsed.TotalSeconds:F2}s");
    }
}
