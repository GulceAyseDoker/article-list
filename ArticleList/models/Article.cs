using System.ComponentModel.DataAnnotations;

namespace ArticleList.Models;

public class Article
{
    public int Id {get; set;}
    [Required]
    public string Title {get; set;} = "";
    public string Author {get; set;} = "";
    public int Year {get; set;}
    public string? Url {get; set;}
    public string? Abstract {get; set;}
    public ReadingStatus Status {get; set;}
}