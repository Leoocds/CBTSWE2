using Microsoft.EntityFrameworkCore;
using GerenciamentoProd.Models;


namespace GerenciamentoProd.Data
{
public class AppDbContext : DbContext
{
public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


public DbSet<Produto> Produtos { get; set; }
}
}