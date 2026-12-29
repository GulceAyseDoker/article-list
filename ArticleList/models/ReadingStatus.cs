using System.Text.Json.Serialization;

namespace ArticleList.Models;

[JsonConverter(typeof(JsonStringEnumConverter<ReadingStatus>))]

public enum ReadingStatus
{
    ToRead,
    Reading,
    Finished
}