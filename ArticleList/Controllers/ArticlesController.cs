using System.ComponentModel.DataAnnotations;
using System.Text;
using ArticleList.Dtos;
using ArticleList.Exporters;
using ArticleList.Models;
using ArticleList.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArticleList.Controllers;

[ApiController]
[Route("articles")]
public class ArticlesController : ControllerBase
{
    private const long MaxPdfSize = 20 * 1024 * 1024; // 20 MB

    private readonly ArticleService _service;
    private readonly IArticleExporter _exporter;

    public ArticlesController(ArticleService service, IArticleExporter exporter)
    {
        _service = service;
        _exporter = exporter;
    }

    [HttpGet]
    public async Task<ActionResult<List<ArticleResponse>>> GetAll(string? tag, ReadingStatus? status, string? search)
    {
        var articles = await _service.GetAllAsync(tag, status, search);
        return articles.Select(ArticleResponse.FromArticle).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ArticleResponse>> GetById(int id)
    {
        var article = await _service.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }
        return ArticleResponse.FromArticle(article);
    }

    [HttpPost]
    public async Task<ActionResult<ArticleResponse>> Create(ArticleRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ArticleResponse.FromArticle(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ArticleResponse>> Update(int id, ArticleRequest request)
    {
        var updated = await _service.UpdateAsync(id, request);
        if (updated == null)
        {
            return NotFound();
        }
        return ArticleResponse.FromArticle(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    // status nullable: gönderilmezse null olur ve [Required] 400 döndürür.
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [Required] ReadingStatus? status)
    {
        var updated = await _service.UpdateStatusAsync(id, status!.Value);
        if (!updated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpPost("{id}/tags")]
    public async Task<ActionResult<ArticleResponse>> AddTag(int id, TagRequest request)
    {
        var article = await _service.AddTagAsync(id, request.Name);
        if (article == null)
        {
            return NotFound();
        }
        return ArticleResponse.FromArticle(article);
    }

    [HttpDelete("{id}/tags/{tagId}")]
    public async Task<IActionResult> RemoveTag(int id, int tagId)
    {
        var removed = await _service.RemoveTagAsync(id, tagId);
        if (!removed)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("{id}/notes")]
    public async Task<ActionResult<List<NoteResponse>>> GetNotes(int id)
    {
        var notes = await _service.GetNotesAsync(id);
        if (notes == null)
        {
            return NotFound();
        }
        return notes.Select(NoteResponse.FromNote).ToList();
    }

    [HttpPost("{id}/notes")]
    public async Task<ActionResult<NoteResponse>> AddNote(int id, NoteRequest request)
    {
        var note = await _service.AddNoteAsync(id, request.Text);
        if (note == null)
        {
            return NotFound();
        }
        return CreatedAtAction(nameof(GetNotes), new { id }, NoteResponse.FromNote(note));
    }

    [HttpDelete("{id}/notes/{noteId}")]
    public async Task<IActionResult> DeleteNote(int id, int noteId)
    {
        var deleted = await _service.DeleteNoteAsync(id, noteId);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("{id}/bibtex")]
    public async Task<IActionResult> GetBibTex(int id)
    {
        var article = await _service.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }
        return Content(_exporter.Export(article), "text/plain; charset=utf-8");
    }

    [HttpPost("{id}/pdf")]
    public async Task<IActionResult> UploadPdf(int id, IFormFile file)
    {
        if (file.Length > MaxPdfSize)
        {
            return Problem("PDF en fazla 20 MB olabilir.", statusCode: 400);
        }
        if (!await IsPdfAsync(file))
        {
            return Problem("Dosya PDF değil.", statusCode: 400);
        }

        var saved = await _service.SavePdfAsync(id, file);
        if (!saved)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("{id}/pdf")]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var stream = await _service.OpenPdfAsync(id);
        if (stream == null)
        {
            return NotFound();
        }
        // Cevap gönderilince stream'i ASP.NET Core kapatır.
        return File(stream, "application/pdf", $"article{id}.pdf");
    }

    // Uzantı ve Content-Type kolayca değiştirilebilir. Bu yüzden dosyanın başına bakıyoruz: PDF'ler "%PDF-" ile başlar.
    private static async Task<bool> IsPdfAsync(IFormFile file)
    {
        var header = new byte[5];
        using var stream = file.OpenReadStream();
        await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
        return Encoding.ASCII.GetString(header) == "%PDF-";
    }
}
