# CancellationToken no ASP.NET Core — demo

Repo de exemplo do tema "CancellationToken no ASP.NET Core" (.NET 10, EF Core 10, PostgreSQL 17 via Docker).

## Estrutura
- `CancellationTokenDemo.Api`: API minimal com:
  - `/relatorio/sem-token`: consulta sem propagar o token
  - `/relatorio/com-token`: consulta com o `CancellationToken` do request
  - `/produtos`: `ToListAsync(ct)`
- `CancellationTokenDemo.Tests`: dois testes de cancelamento (loop em C# e consulta no banco).
- `docker-compose.yml`: PostgreSQL 17 local (usuário/senha `postgres`, banco `cts`, porta 5432). Só para desenvolvimento.

## Achado: SQLite não interrompe a consulta
Teste inicial com CTE recursiva no SQLite: cancelar em 300 ms não parou a consulta; levou ~70 s.
Trocado por PostgreSQL: o cancelamento da consulta funciona (teste passa em menos de 3 s).

## Rodar
```
docker compose up -d
dotnet test
dotnet run --project CancellationTokenDemo.Api
```

## Medições (PostgreSQL 17 local, n = 50 000 000, cliente cancela em t = 1 s)
| Rota | Baseline (completa) | Após cancelamento do cliente, a query no banco para |
|---|---|---|
| `/relatorio/sem-token` | 16,1 s | ~13 s depois (roda até o fim) |
| `/relatorio/com-token` | 16,1 s | ~1 s depois (para) |

Método: `pg_stat_activity` (query ativa com `WITH RECURSIVE`) observada a cada ~0,7 s; cancelamento do cliente em t = 5 s após o início.
