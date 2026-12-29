using System.ComponentModel.DataAnnotations;

namespace ArticleList.Dtos;

public class TagRequest
{
    [Required]
    public string Name {get; set;} = "";
}
