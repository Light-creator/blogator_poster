namespace BlogAtor.Core.Abstractions;

using BlogAtor.Core.Entity;

public interface ISocialMediaPublisher
{
    Task<PublicationResult> PublishAsync(Article article);
}

public class PublicationResult
{
    public bool Success { get; set; }
    public string? Url { get; set; }
    public string? ErrorMessage { get; set; }
    public string? TelegramMessageId { get; set; }
}
