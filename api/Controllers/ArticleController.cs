namespace BlogAtor.API.Controllers;

using System.Security.Claims;
using BlogAtor.Core.Entity;
using BlogAtor.Store.Abstrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ArticleController : APIControllerBase
{
    private readonly IArticleStore _articleStore;
    private readonly ILogger<ArticleController> _logger;
    
    public ArticleController(
        IUserStore userStore,
        IArticleStore articleStore,
        ILogger<ArticleController> logger) : base(userStore)
    {
        _articleStore = articleStore;
        _logger = logger;
    }
    
    [HttpGet]
    [ProducesResponseType<APIResponse<ICollection<ArticleResponseModel>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<APIResponse<ICollection<ArticleResponseModel>>>> GetArticlesAsync()
    {
        var articles = await _articleStore.GetAllAsync();
        var results = articles.Select(MapToResponse).ToList();
        return Ok(APIResponse.Success(results));
    }
    
    [HttpGet("{id}")]
    [ProducesResponseType<APIResponse<ArticleResponseModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<APIResponse<ArticleResponseModel>>> GetArticleAsync(long id)
    {
        var article = await _articleStore.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound(APIResponse.Error(new ErrorInfo("ArticleNotFoundError")));
        }
        
        return Ok(APIResponse.Success(MapToResponse(article)));
    }
    
    [HttpPost("draft")]
    [ProducesResponseType<APIResponse<ArticleResponseModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<APIResponse<ArticleResponseModel>>> CreateDraftAsync(
        [FromBody] CreateArticleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(APIResponse.Error(new ErrorInfo("TitleRequiredError")));
        }
        
        var userId = await GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(APIResponse.Error(new ErrorInfo("InvalidUserError")));
        }
        
        var user = await _userStore.GetByIdAsync(userId.Value);
        
        var article = new Article
        {
            Title = request.Title,
            Content = request.Content ?? string.Empty,
            Description = request.Description,
            AuthorName = request.AuthorName ?? user?.Username,
            AuthorUrl = request.AuthorUrl,
            CreatedById = userId.Value,
            CreatedAt = DateTime.UtcNow,
            Status = ArticleStatus.Draft
        };
        
        await _articleStore.AddEntityAsync(article);
        
        return Ok(APIResponse.Success(MapToResponse(article)));
    }
    
    [HttpPut("{id}")]
    [ProducesResponseType<APIResponse<ArticleResponseModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<APIResponse<ArticleResponseModel>>> UpdateArticleAsync(
        long id, [FromBody] CreateArticleRequest request)
    {
        var article = await _articleStore.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound(APIResponse.Error(new ErrorInfo("ArticleNotFoundError")));
        }
        
        article.Title = request.Title ?? article.Title;
        article.Content = request.Content ?? article.Content;
        article.Description = request.Description ?? article.Description;
        article.AuthorName = request.AuthorName ?? article.AuthorName;
        article.AuthorUrl = request.AuthorUrl ?? article.AuthorUrl;
        
        await _articleStore.UpdateEntityAsync(article);
        
        return Ok(APIResponse.Success(MapToResponse(article)));
    }
    
    [HttpDelete("{id}")]
    [ProducesResponseType<APIResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<APIResponse>> DeleteArticleAsync(long id)
    {
        var article = await _articleStore.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound(APIResponse.Error(new ErrorInfo("ArticleNotFoundError")));
        }
        
        await _articleStore.DeleteEntityAsync(article);
        
        return Ok(APIResponse.Success());
    }
    
    [HttpGet("published")]
    [ProducesResponseType<APIResponse<ICollection<ArticleResponseModel>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<APIResponse<ICollection<ArticleResponseModel>>>> GetPublishedAsync()
    {
        var articles = await _articleStore.GetPublishedArticlesAsync();
        return Ok(APIResponse.Success(articles.Select(MapToResponse).ToList()));
    }
    
    [HttpGet("drafts")]
    [ProducesResponseType<APIResponse<ICollection<ArticleResponseModel>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<APIResponse<ICollection<ArticleResponseModel>>>> GetDraftsAsync()
    {
        var articles = await _articleStore.GetDraftArticlesAsync();
        return Ok(APIResponse.Success(articles.Select(MapToResponse).ToList()));
    }
    
    private ArticleResponseModel MapToResponse(Article article)
    {
        return new ArticleResponseModel
        {
            Id = article.Id,
            Title = article.Title,
            Content = article.Content,
            Description = article.Description,
            AuthorName = article.AuthorName,
            TelegraphUrl = article.TelegraphUrl,
            TelegramMessageId = article.TelegramMessageId,
            CreatedAt = article.CreatedAt,
            PublishedAt = article.PublishedAt,
            Status = article.Status.ToString()
        };
    }
}

public class CreateArticleRequest
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public string? Description { get; set; }
    public string? AuthorName { get; set; }
    public string? AuthorUrl { get; set; }
}

public class ArticleResponseModel
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? Description { get; set; }
    public string? AuthorName { get; set; }
    public string? TelegraphUrl { get; set; }
    public string? TelegramMessageId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
