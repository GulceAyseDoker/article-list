namespace ArticleList.Models;

public class Article
{
    public int Id {get; set;}
    public string Title {get; set;} = "";
    public string Author {get; set;} = "";
    public int Year {get; set;}
    public string? Url {get; set;}
    public string? Abstract {get; set;}
    public ReadingStatus Status {get; set;}
    public string? PdfPath {get; set;}
    public List<Tag> Tags {get; set;} = [];
    public List<Note> Notes {get; set;} = [];
}
