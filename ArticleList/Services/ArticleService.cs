using ArticleList.Data;
using ArticleList.Dtos;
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

    public async Task<List<Article>> GetAllAsync(string? tag, ReadingStatus? status, string? search)
    {
        // Sorgu burada çalışmaz, sadece hazırlanır. Veritabanına ToListAsync ile gidilir.
        IQueryable<Article> query = _db.Articles.Include(a => a.Tags);

        if (!string.IsNullOrWhiteSpace(tag))
        {
            var tagName = tag.Trim();
            query = query.Where(a => a.Tags.Any(t => t.Name == tagName));
        }

        if (status != null)
        {
            query = query.Where(a => a.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            // LIKE içinde % ve _ özel karakterdir. Normal karakter gibi aransınlar diye önlerine \ koyuyoruz.
            var text = search.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
            query = query.Where(a => EF.Functions.Like(a.Title, $"%{text}%", "\\"));
        }

        return await query.ToListAsync();
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _db.Articles.Include(a => a.Tags).FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Article> CreateAsync(ArticleRequest request)
    {
        var article = new Article
        {
            Title = request.Title,
            Author = request.Author,
            Year = request.Year,
            Url = request.Url,
            Abstract = request.Abstract,
            Status = request.Status
        };

        _db.Articles.Add(article);
        await _db.SaveChangesAsync();
        return article;
    }

    public async Task<Article?> UpdateAsync(int id, ArticleRequest request)
    {
        var existing = await GetByIdAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Title = request.Title;
        existing.Author = request.Author;
        existing.Year = request.Year;
        existing.Url = request.Url;
        existing.Abstract = request.Abstract;
        existing.Status = request.Status;

        await _db.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> UpdateStatusAsync(int id, ReadingStatus status)
    {
        var existing = await _db.Articles.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        existing.Status = status;
        await _db.SaveChangesAsync();
        return true;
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

    public async Task<Article?> AddTagAsync(int articleId, string name)
    {
        var article = await GetByIdAsync(articleId);
        if (article == null)
        {
            return null;
        }

        var tagName = name.Trim();

        // Etiket daha önce oluşturulduysa onu kullan, yoksa yenisini oluştur.
        var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name == tagName);
        if (tag == null)
        {
            tag = new Tag { Name = tagName };
        }

        // Makalede bu etiket zaten varsa tekrar ekleme.
        if (!article.Tags.Contains(tag))
        {
            article.Tags.Add(tag);
            await _db.SaveChangesAsync();
        }

        return article;
    }

    public async Task<bool> RemoveTagAsync(int articleId, int tagId)
    {
        var article = await GetByIdAsync(articleId);
        var tag = article?.Tags.FirstOrDefault(t => t.Id == tagId);
        if (article == null || tag == null)
        {
            return false;
        }

        // Sadece makale ile etiket arasındaki bağlantı silinir, etiketin kendisi kalır.
        article.Tags.Remove(tag);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<Note>?> GetNotesAsync(int articleId)
    {
        var article = await _db.Articles.Include(a => a.Notes).FirstOrDefaultAsync(a => a.Id == articleId);
        return article?.Notes;
    }

    public async Task<Note?> AddNoteAsync(int articleId, string text)
    {
        var article = await _db.Articles.FindAsync(articleId);
        if (article == null)
        {
            return null;
        }

        var note = new Note { Text = text, CreatedAt = DateTimeOffset.UtcNow, ArticleId = articleId };
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
        return note;
    }

    public async Task<bool> DeleteNoteAsync(int articleId, int noteId)
    {
        // Notun gerçekten bu makaleye ait olduğunu da kontrol ediyoruz.
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == noteId && n.ArticleId == articleId);
        if (note == null)
        {
            return false;
        }

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
        return true;
    }
}
