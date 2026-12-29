using System.ComponentModel.DataAnnotations;
using ArticleList.Dtos;
using ArticleList.Models;
using ArticleList.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArticleList.Controllers;

[ApiController]
[Route("articles")]
public class ArticlesController : ControllerBase
{
    private readonly ArticleService _service;

    public ArticlesController(ArticleService service)
    {
        _service = service;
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
}
