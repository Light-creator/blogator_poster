namespace BlogAtor.Store.Sql.Stores;

using BlogAtor.Core.Entity;
using BlogAtor.Store.Abstrations;
using BlogAtor.Store.Sql.Data;
using Microsoft.EntityFrameworkCore;

public class ArticleStore : EntityStoreServiceBase<Article, DbArticle>, IArticleStore
{
    public ArticleStore(BlogContext context, IServiceProvider serviceProvider) 
        : base(context, serviceProvider)
    {
    }
    
    public async Task<Article> UpdateEntityAsync(Article entity)
    {
        var dbArticle = await DbSet.FindAsync(entity.Id);
        if (dbArticle == null)
        {
            throw new InvalidOperationException($"Article with id {entity.Id} not found");
        }
        
        dbArticle.Title = entity.Title;
        dbArticle.Content = entity.Content;
        dbArticle.Description = entity.Description;
        dbArticle.AuthorName = entity.AuthorName;
        dbArticle.AuthorUrl = entity.AuthorUrl;
        dbArticle.TelegraphUrl = entity.TelegraphUrl;
        dbArticle.TelegramMessageId = entity.TelegramMessageId;
        dbArticle.PublishedAt = entity.PublishedAt;
        dbArticle.RepublishedAt = entity.RepublishedAt;
        dbArticle.Status = entity.Status;
        
        await Context.SaveChangesAsync();
        return dbArticle.ToEntity();
    }
    
    public async Task<ICollection<Article>> GetPublishedArticlesAsync()
    {
        return await DbSet
            .Where(a => a.Status == ArticleStatus.Published)
            .OrderByDescending(a => a.PublishedAt)
            .Select(a => a.ToEntity())
            .ToListAsync();
    }
    
    public async Task<ICollection<Article>> GetArticlesByUserAsync(long userId)
    {
        return await DbSet
            .Where(a => a.CreatedById == userId)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => a.ToEntity())
            .ToListAsync();
    }
    
    public async Task<Article?> GetByTelegraphUrlAsync(string url)
    {
        var dbArticle = await DbSet
            .FirstOrDefaultAsync(a => a.TelegraphUrl == url);
        return dbArticle?.ToEntity();
    }
    
    public async Task<ICollection<Article>> GetDraftArticlesAsync()
    {
        return await DbSet
            .Where(a => a.Status == ArticleStatus.Draft)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => a.ToEntity())
            .ToListAsync();
    }
}
