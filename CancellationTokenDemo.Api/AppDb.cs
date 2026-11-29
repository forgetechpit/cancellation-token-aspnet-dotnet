using Microsoft.EntityFrameworkCore;

namespace CancellationTokenDemo.Api;

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasData(
                new Produto(1, "Café", 12.50m),
                new Produto(2, "Pão de queijo", 6.90m),
                new Produto(3, "Suco de laranja", 9.00m));
        });
    }
}

public record Produto(int Id, string Nome, decimal Preco);
