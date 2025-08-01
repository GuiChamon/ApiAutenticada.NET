using Microsoft.EntityFrameworkCore;
using DotNetApiSwaggerAuth.Models;

namespace DotNetApiSwaggerAuth.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Produto>()
                    .Property(p => p.Preco)
                    .HasColumnType("decimal(18,2)");
            }
    }
}