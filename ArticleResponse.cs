namespace SpaceNewsApp;

public class ArticleResponse
{
    public int Count { get; set; }
    public string? Next { get; set; }
    public string? Previous { get; set; }
    public List<Article> Results { get; set; } = new List<Article>();
}
