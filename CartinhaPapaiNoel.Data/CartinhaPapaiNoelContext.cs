using CartinhaPapaiNoel.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartinhaPapaiNoel.Data;

public class CartinhaPapaiNoelContext : DbContext
{
    public CartinhaPapaiNoelContext(DbContextOptions<CartinhaPapaiNoelContext> options) : base(options)
    {
    }

    public DbSet<Letter> Letters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CartinhaPapaiNoelContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}