using ArticleList.Models;

namespace ArticleList.Dtos;

public class NoteResponse
{
    public int Id {get; set;}
    public string Text {get; set;} = "";
    public DateTimeOffset CreatedAt {get; set;}

    public static NoteResponse FromNote(Note note)
    {
        return new NoteResponse { Id = note.Id, Text = note.Text, CreatedAt = note.CreatedAt };
    }
}
