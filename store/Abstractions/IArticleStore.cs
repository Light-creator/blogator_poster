namespace BlogAtor.Store.Abstrations;

using BlogAtor.Core.Entity;
using BlogAtor.Framework.Store;

public interface IArticleStore : IEntityStore<Article>
{
    Task<Article> UpdateEntityAsync(Article entity);
    Task<ICollection<Article>> GetPublishedArticlesAsync();
    Task<ICollection<Article>> GetArticlesByUserAsync(long userId);
    Task<Article?> GetByTelegraphUrlAsync(string url);
    Task<ICollection<Article>> GetDraftArticlesAsync();
}
