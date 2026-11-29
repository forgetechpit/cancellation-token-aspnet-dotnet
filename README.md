# CancellationToken no ASP.NET Core — demo

Repo de exemplo do tema "CancellationToken no ASP.NET Core" (.NET 10, EF Core 10, PostgreSQL 17 via Docker).

## Estrutura
- `CancellationTokenDemo.Api`: API minimal com:
  - `/relatorio/sem-token`: consulta sem propagar o token
  - `/relatorio/com-token`: consulta com o `CancellationToken` do request
  - `/produtos`: `ToListAsync(ct)`
  - Log `MEDICAO` com o tempo real da consulta no servidor (base das medições abaixo)
- `SqliteArmadilha`: console que mostra o SQLite ignorando o cancelamento.
  - Middleware: `OperationCanceledException` com o request abortado vira log informativo e status 499.
- `CancellationTokenDemo.Tests`: dois testes de cancelamento (loop em C# e consulta no banco).
- `docker-compose.yml`: PostgreSQL 17 local (usuário/senha `postgres`, banco `cts`, porta 5432). Só para desenvolvimento.

## Achado: SQLite não interrompe a consulta
O projeto `SqliteArmadilha` roda a mesma CTE recursiva (50 milhões de linhas) no SQLite: sem token leva ~8 a 10 s; com o token cancelado em 0,3 s a chamada só volta no fim (7,6 s numa execução), porque o SQLite não tem E/S assíncrona. No PostgreSQL o cancelamento funciona (medições abaixo).

## Rodar
```
docker compose up -d
dotnet test
dotnet run --project SqliteArmadilha
dotnet run --project CancellationTokenDemo.Api
```

## Medições (PostgreSQL 17 local, n = 50 000 000, cliente desiste em 1 s)
Medidas no servidor, pelo log `MEDICAO` do próprio endpoint (3 rodadas):

| Rota | Consulta (tempo no servidor) | Depois da desistência do cliente |
|---|---|---|
| `/relatorio/sem-token` | 14,05 s; 14,07 s; 16,16 s | roda até o fim: ~13 a 15 s depois |
| `/relatorio/com-token` | cancelada em 1,06 s; 1,07 s; 1,09 s | para ~0,1 s depois |

Uma execução por rota em cada rodada, máquina local; os números são indicativos.

Obs.: medições anteriores pelo `pg_stat_activity` no lado do cliente deram ~0,3 s para `sem-token`, o que era artefato do método. Não usar.
