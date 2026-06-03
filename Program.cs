using System.Text.Json;

namespace SpaceNewsApp
{
    class Program
    {
        public static async Task Main(string[] args)
        {
            var loadData = await LoadArticleAsync();
            GroupBySiteNewsDateDisplayArticles(loadData);
        }
        public static async Task<List<Article>> LoadArticleAsync()
        {

            using var articles = new HttpClient();
            var responseString = await articles.GetStringAsync("https://api.spaceflightnewsapi.net/v4/articles?_limit=1000");

            JsonSerializerOptions jsOption = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var articleResponse = JsonSerializer.Deserialize<ArticleResponse>(responseString, jsOption);

            return articleResponse?.Results ?? new List<Article>();

        }
        public static void GroupBySiteNewsDateDisplayArticles(List<Article> articles)
        {
            var groupArticlesByMonth = articles
                // 1. Group by Site and Month (using a parsing-friendly format)
                .GroupBy(g => new { g.NewsSite, MonthString = g.PublishedAt.ToString("yyyy-MM-01") })
                .OrderByDescending(o => o.Count())
                .Select((m, index) =>
                {
                    // 2. Turn the group's month string back into a DateTime to format it as text
                    DateTime dateKey = DateTime.Parse(m.Key.MonthString);

                    return new
                    {
                        newsSite = m.Key.NewsSite,
                        rank = index + 1,
                        // FIX: Get the date text directly from the group key, NOT by joining the list
                        publishedDate = dateKey.ToString("MMMM yyyy"),
                        countPublished = m.Count()
                    };
                }).ToList();

            foreach (var display in groupArticlesByMonth)
            {
                Console.WriteLine($"{display.rank} {display.publishedDate} {display.newsSite} {display.countPublished}");
            }
        }


    }

}