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
}