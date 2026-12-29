namespace ArticleList.Models;

public class Note
{
    public int Id {get; set;}
    public string Text {get; set;} = "";
    public DateTimeOffset CreatedAt {get; set;}
    public int ArticleId {get; set;}
}
