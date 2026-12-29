using ArticleList.Models;

namespace ArticleList.Dtos;

public class ArticleResponse
{
    public int Id {get; set;}
    public string Title {get; set;} = "";
    public string Author {get; set;} = "";
    public int Year {get; set;}
    public string? Url {get; set;}
    public string? Abstract {get; set;}
    public ReadingStatus Status {get; set;}
    public List<TagResponse> Tags {get; set;} = [];

    public static ArticleResponse FromArticle(Article article)
    {
        return new ArticleResponse
        {
            Id = article.Id,
            Title = article.Title,
            Author = article.Author,
            Year = article.Year,
            Url = article.Url,
            Abstract = article.Abstract,
            Status = article.Status,
            Tags = article.Tags.Select(t => new TagResponse { Id = t.Id, Name = t.Name }).ToList()
        };
    }
}
