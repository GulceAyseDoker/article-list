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
    public async Task<ActionResult<List<Article>>> GetAll()
    {
        return await _service.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Article>> GetById(int id)
    {
        var article = await _service.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }
        return article;
    }

    [HttpPost]
    public async Task<ActionResult<Article>> Create(Article article)
    {
        var created = await _service.CreateAsync(article);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // Update ve Delete → sende
    [HttpPut("{id}")]
    public async Task<ActionResult<Article>> Update(int id, Article article)
    {
        var updated = await _service.UpdateAsync(id, article);
        if (updated == null)
        {
            return NotFound();
        }
        return updated;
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

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, ReadingStatus status)
    {
        var article = await _service.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }

        article.Status = status;
        await _service.UpdateAsync(id, article);
        return NoContent();
    }

    
}