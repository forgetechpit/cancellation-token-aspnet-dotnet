# CancellationToken no ASP.NET Core — demo

Repo de exemplo do tema "CancellationToken no ASP.NET Core" (.NET 10, EF Core 10, SQLite).

## Estrutura
- `CancellationTokenDemo.Api`: API minimal com:
  - `/relatorio/sem-token`: consulta sem propagar o token
  - `/relatorio/com-token`: consulta com o `CancellationToken` do request
  - `/produtos`: `ToListAsync(ct)`
- `CancellationTokenDemo.Tests`: teste de cancelamento.

## Achado: SQLite não interrompe a consulta
Teste inicial com CTE recursiva no SQLite: cancelar em 300 ms não parou a consulta; levou ~70 s.
Por isso o teste atual usa loop em C# (`ContarEmMemoriaAsync`), que respeita o token.
Para mostrar cancelamento real no banco, usar SQL Server ou PostgreSQL.

## Rodar
```
dotnet test
dotnet run --project CancellationTokenDemo.Api
```
