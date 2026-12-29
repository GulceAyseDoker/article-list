using ArticleList.Data;
using ArticleList.Models;
using Microsoft.EntityFrameworkCore;

namespace ArticleList.Services;

public class ArticleService
{
    // readonly ile sadece constructor içinde set edilebilir. readonly ile dbcontexti set ettik ve artık değiştirilemez.
    private readonly AppDbContext _db;
    public ArticleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Article>> GetAllAsync()
    {
        return await _db.Articles.ToListAsync();
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _db.Articles.FindAsync(id);
    }

    public async Task<Article> CreateAsync(Article article)
    {
        article.Id = 0; // Ensure the ID is set to 0 so that EF Core generates a new ID for the article
        _db.Articles.Add(article);
        await _db.SaveChangesAsync();
        return article;
    }

    public async Task<Article?> UpdateAsync(int id, Article article)
    {
        var existing = await _db.Articles.FindAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Title = article.Title;
        existing.Author = article.Author;
        existing.Year = article.Year;
        existing.Url = article.Url;
        existing.Abstract = article.Abstract;
        existing.Status = article.Status;
        
        await _db.SaveChangesAsync();
     
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Articles.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _db.Articles.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}