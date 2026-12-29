using ArticleList.Models;

namespace ArticleList.Exporters;

public interface IArticleExporter
{
    string Export(Article article);
}
