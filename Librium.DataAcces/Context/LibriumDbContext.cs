using Microsoft.EntityFrameworkCore;
using Librium.Domain.Entities;

namespace Librium.DataAcces.Context;

public class LibriumDbContext : DbContext
{
    public LibriumDbContext(DbContextOptions<LibriumDbContext> options) : base(options) { }

    public DbSet<Author>   Authors    => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book>     Books      => Set<Book>();
    public DbSet<Member>   Members    => Set<Member>();
    public DbSet<Loan>     Loans      => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Author>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.FirstName).IsRequired().HasMaxLength(100);
            e.Property(a => a.LastName).IsRequired().HasMaxLength(100);
            e.Property(a => a.Nationality).HasMaxLength(100);
            e.Property(a => a.Biography).HasMaxLength(1000);
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.Property(c => c.Description).HasMaxLength(500);
            e.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Book>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.Title).IsRequired().HasMaxLength(300);
            e.Property(b => b.ISBN).IsRequired().HasMaxLength(20);
            e.HasIndex(b => b.ISBN).IsUnique();

            e.HasOne(b => b.Author)
             .WithMany(a => a.Books)
             .HasForeignKey(b => b.AuthorId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(b => b.Category)
             .WithMany(c => c.Books)
             .HasForeignKey(b => b.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Member>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.FirstName).IsRequired().HasMaxLength(100);
            e.Property(m => m.LastName).IsRequired().HasMaxLength(100);
            e.Property(m => m.Email).IsRequired().HasMaxLength(200);
            e.Property(m => m.MemberCode).IsRequired().HasMaxLength(50);
            e.HasIndex(m => m.Email).IsUnique();
            e.HasIndex(m => m.MemberCode).IsUnique();
        });

        modelBuilder.Entity<Loan>(e =>
        {
            e.HasKey(l => l.Id);
            e.Property(l => l.FineAmount).HasColumnType("decimal(18,2)");

            e.HasOne(l => l.Book)
             .WithMany(b => b.Loans)
             .HasForeignKey(l => l.BookId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(l => l.Member)
             .WithMany(m => m.Loans)
             .HasForeignKey(l => l.MemberId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
