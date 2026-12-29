using System.Text;
using ArticleList.Models;

namespace ArticleList.Exporters;

public class BibTexExporter : IArticleExporter
{
    public string Export(Article article)
    {
        // Her alan ayrı bir satır. Boş alanlar listeye hiç eklenmez.
        var fields = new List<string>();

        AddField(fields, "title", Escape(article.Title));
        AddField(fields, "author", Escape(article.Author));

        // Yıl gönderilmediyse 0 olur, bu durumda yazmıyoruz.
        if (article.Year > 0)
        {
            AddField(fields, "year", article.Year.ToString());
        }

        AddField(fields, "url", EscapeUrl(article.Url));
        AddField(fields, "abstract", Escape(article.Abstract));

        // @misc: dergi adı tutmadığımız için. @article türünde journal alanı zorunludur.
        return $"@misc{{article{article.Id},\n{string.Join(",\n", fields)}\n}}\n";
    }

    private static void AddField(List<string> fields, string name, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            fields.Add($"  {name} = {{{value.Trim()}}}");
        }
    }

    // LaTeX'te özel anlamı olan karakterleri normal metin olarak görünecek hale getirir.
    private static string Escape(string? text)
    {
        var result = new StringBuilder();

        foreach (var c in text ?? "")
        {
            result.Append(c switch
            {
                '&' or '%' or '$' or '#' or '_' => "\\" + c,
                '{' => "\\textbraceleft{}",
                '}' => "\\textbraceright{}",
                '\\' => "\\textbackslash{}",
                '~' => "\\textasciitilde{}",
                '^' => "\\textasciicircum{}",
                '\r' or '\n' => " ",
                _ => c.ToString()
            });
        }

        return result.ToString();
    }

    // URL'de \_ gibi kaçışlar adresi bozar. Sadece alanı erken kapatabilecek süslü parantezleri kodluyoruz.
    private static string EscapeUrl(string? url)
    {
        return (url ?? "").Replace("{", "%7B").Replace("}", "%7D");
    }
}
