using System.Text.Json.Serialization;

public class Article
{
    [JsonPropertyName("news_site")]
    public string NewsSite { get; set; } = string.Empty;

    [JsonPropertyName("published_at")]
    public DateTime PublishedAt { get; set; }
}