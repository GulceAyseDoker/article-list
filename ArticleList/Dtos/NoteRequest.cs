using System.ComponentModel.DataAnnotations;

namespace ArticleList.Dtos;

public class NoteRequest
{
    [Required]
    public string Text {get; set;} = "";
}
