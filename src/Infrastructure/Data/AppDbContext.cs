using BookApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Infrastructure.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Username)
            .IsUnique();

        modelBuilder.Entity<Author>()
            .HasOne(a => a.LastModifiedByUser)
            .WithMany()
            .HasForeignKey(a => a.LastModifiedBy)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Book>()
            .HasOne(a => a.LastModifiedByUser)
            .WithMany()
            .HasForeignKey(a => a.LastModifiedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
