using System.ComponentModel.DataAnnotations;
using ArticleList.Models;

namespace ArticleList.Dtos;

// POST ve PUT isteklerinde kullanıcının gönderebileceği alanlar. Id, etiket ve not burada yok.
public class ArticleRequest
{
    [Required]
    public string Title {get; set;} = "";
    public string Author {get; set;} = "";
    public int Year {get; set;}
    public string? Url {get; set;}
    public string? Abstract {get; set;}
    [EnumDataType(typeof(ReadingStatus))]
    public ReadingStatus Status {get; set;}
}
