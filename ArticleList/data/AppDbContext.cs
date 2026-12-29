using ArticleList.Models;
using Microsoft.EntityFrameworkCore;

namespace ArticleList.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

//: DbContext inheritance, db ile konuşan hazır kod EF coredan geliyor.
    public DbSet<Article> Articles { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Note> Notes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // NOCASE: "NLP" ve "nlp" aynı sayılır. Unique index aynı ismin ikinci kez eklenmesini engeller.
        modelBuilder.Entity<Tag>().Property(t => t.Name).UseCollation("NOCASE");
        modelBuilder.Entity<Tag>().HasIndex(t => t.Name).IsUnique();

        // Makale silinince notları da silinir.
        modelBuilder.Entity<Article>()
            .HasMany(a => a.Notes)
            .WithOne()
            .HasForeignKey(n => n.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
