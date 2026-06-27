using Microsoft.EntityFrameworkCore;

namespace backend.Models;

public class PgContext : DbContext
{
    public PgContext(DbContextOptions<PgContext> options)
        : base(options)
    { }

    public DbSet<Yarn> Yarns { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UsersYarn> UsersYarns { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    { }
}