using EstoqueMateriais.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EstoqueMateriais.Api.Infrastructure.Database
{
    public class EstoqueDbContext : DbContext
    {
        public EstoqueDbContext(DbContextOptions<EstoqueDbContext> options) : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produto>().ToTable("Produtos");
            modelBuilder.Entity<Produto>().HasKey(p => p.Id);

            modelBuilder.Entity<Produto>()
                .Property(p => p.Sku)
                .HasConversion(
                    sku => sku.Valor,
                    valor => new Domain.ValueObjects.Sku(valor)
                );
        }
    }
}
