namespace BlogAtor.Core.Entity;

using BlogAtor.Framework.Entity;

public class Article : EntityBase
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? AuthorName { get; set; }
    public string? AuthorUrl { get; set; }
    public string? TelegraphUrl { get; set; }
    public string? TelegramMessageId { get; set; }
    public long CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public DateTime? RepublishedAt { get; set; }
    public ArticleStatus Status { get; set; } = ArticleStatus.Draft;
}

public enum ArticleStatus
{
    Draft,
    Published,
    Archived
}
