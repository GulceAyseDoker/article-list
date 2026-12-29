namespace ArticleList.Dtos;

// Tag modelinden farkı: Articles listesi yok, bu yüzden cevapta döngü oluşmaz.
public class TagResponse
{
    public int Id {get; set;}
    public string Name {get; set;} = "";
}
