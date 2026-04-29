namespace BlogAtor.Store.Sql.Data;

using BlogAtor.Core.Entity;

public class DbArticle : Article, IDbEntity<Article>
{
    public DbArticle()
    {
        // Пустой конструктор для EF Core
    }
    
    public DbArticle(Article entity)
    {
        Id = entity.Id;
        Title = entity.Title;
        Content = entity.Content;
        Description = entity.Description;
        AuthorName = entity.AuthorName;
        AuthorUrl = entity.AuthorUrl;
        TelegraphUrl = entity.TelegraphUrl;
        TelegramMessageId = entity.TelegramMessageId;
        CreatedById = entity.CreatedById;
        CreatedAt = entity.CreatedAt;
        PublishedAt = entity.PublishedAt;
        RepublishedAt = entity.RepublishedAt;
        Status = entity.Status;
    }
    
    public Article ToEntity() => new Article()
    {
      Id = Id,
      Title = Title,
      Content = Content,
      Description = Description,
      AuthorName = AuthorName,
      AuthorUrl = AuthorUrl,
      TelegraphUrl = TelegraphUrl,
      TelegramMessageId = TelegramMessageId,
      CreatedById = CreatedById,
      CreatedBy = CreatedBy, // Просто присваиваем, без .ToEntity()
      CreatedAt = CreatedAt,
      PublishedAt = PublishedAt,
      RepublishedAt = RepublishedAt,
      Status = Status
    };
}
