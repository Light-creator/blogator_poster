namespace BlogAtor.API.Models;

public class PublishArticleRequest
{
    public string Title { get; set; }
    public string Content { get; set; } // HTML контент
    public string? AuthorName { get; set; }
    public string? AuthorUrl { get; set; }
    public bool PublishToTelegram { get; set; } = true;
}

public class ArticleResponseModel
{
    public string Title { get; set; }
    public string TelegraphUrl { get; set; }
    public string? TelegramMessageId { get; set; }
    public DateTime PublishedAt { get; set; }
}
