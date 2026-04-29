namespace BlogAtor.API.Controllers;

using System.Security.Claims;
using BlogAtor.Core.Abstractions;
using BlogAtor.Core.Entity;
using BlogAtor.API.Models;
using BlogAtor.Store.Abstrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Требуем авторизацию
public class CrossPosterController : APIControllerBase
{
    private readonly ISocialMediaPublisher _publisher;
    private readonly IArticleStore _articleStore;
    
    public CrossPosterController(
        ISocialMediaPublisher publisher,
        IArticleStore articleStore,
        IUserStore userStore
        ) : base(userStore)
    {
        _publisher = publisher;
        _articleStore = articleStore;
    }
    
    /// <summary>
    /// Публикация новой статьи в Telegra.ph и Telegram
    /// </summary>
    [HttpPost("publish")]
    [ProducesResponseType<APIResponse<ArticleResponseModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<APIResponse<ArticleResponseModel>>> PublishArticleAsync(
        [FromBody] PublishArticleRequest request)
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            var errorInfo = new ErrorInfo("TitleRequiredError");
            return BadRequest(APIResponse.Error(errorInfo));
        }
        
        if (string.IsNullOrWhiteSpace(request.Content))
        {
            var errorInfo = new ErrorInfo("ContentRequiredError");
            return BadRequest(APIResponse.Error(errorInfo));
        }
        
        // Получаем ID текущего пользователя из JWT токена
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
        {
            var errorInfo = new ErrorInfo("InvalidUserError");
            return Unauthorized(APIResponse.Error(errorInfo));
        }
        
        var user = await _userStore.GetByIdAsync(userId);
        if (user == null)
        {
            var errorInfo = new ErrorInfo("UserNotFoundError");
            return Unauthorized(APIResponse.Error(errorInfo));
        }
        
        // Создаем статью
        var article = new Article
        {
            Title = request.Title,
            Content = request.Content,
            AuthorName = request.AuthorName ?? user.Username,
            AuthorUrl = request.AuthorUrl,
            CreatedBy = user,
            CreatedAt = DateTime.UtcNow,
            Status = ArticleStatus.Published
        };
        
        // Публикуем через паблишер
        var publicationResult = await _publisher.PublishAsync(article);
        
        if (!publicationResult.Success)
        {
            var errorInfo = new ErrorInfo("PublicationError");
            return StatusCode(StatusCodes.Status500InternalServerError, APIResponse.Error(errorInfo));
        }
        
        // Сохраняем информацию о публикации
        article.TelegraphUrl = publicationResult.Url;
        article.TelegramMessageId = publicationResult.TelegramMessageId;
        article.PublishedAt = DateTime.UtcNow;
        
        // await _articleStore.AddEntityAsync(article);
        
        var response = new ArticleResponseModel
        {
            Title = article.Title,
            TelegraphUrl = article.TelegraphUrl,
            TelegramMessageId = article.TelegramMessageId,
            PublishedAt = article.PublishedAt.Value
        };
        
        
        return Ok(APIResponse.Success(response));
    }

    /// <summary>
    /// Публикация статьи по ID (существующей в БД)
    /// </summary>
    [HttpPost("publish/{articleId}")]
    [ProducesResponseType<APIResponse<ArticleResponseModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<APIResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<APIResponse<ArticleResponseModel>>> PublishArticleByIdAsync(long articleId)
    {
        // Получаем статью из БД
        var article = await _articleStore.GetByIdAsync(articleId);
        if (article == null)
        {
            return NotFound(APIResponse.Error(new ErrorInfo("ArticleNotFoundError")));
        }
        
        // Проверяем, что статья не опубликована
        if (article.Status == ArticleStatus.Published && !string.IsNullOrEmpty(article.TelegraphUrl))
        {
            // Статья уже опубликована, возвращаем существующие данные
            var existingResponse = new ArticleResponseModel
            {
                Id = article.Id,
                Title = article.Title,
                TelegraphUrl = article.TelegraphUrl,
                TelegramMessageId = article.TelegramMessageId,
                PublishedAt = article.PublishedAt,
                Status = article.Status.ToString()
            };
            
            return Ok(APIResponse.Success(existingResponse));
        }
        
        // Публикуем через паблишер
        var publicationResult = await _publisher.PublishAsync(article);
        
        if (!publicationResult.Success)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                APIResponse.Error(new ErrorInfo("PublicationError")));
        }
        
        // Обновляем статью результатами публикации
        article.TelegraphUrl = publicationResult.Url;
        article.TelegramMessageId = publicationResult.TelegramMessageId;
        article.PublishedAt = DateTime.UtcNow;
        article.Status = ArticleStatus.Published;
        
        await _articleStore.UpdateEntityAsync(article);
        
        var response = new ArticleResponseModel
        {
            Id = article.Id,
            Title = article.Title,
            TelegraphUrl = publicationResult.Url ?? string.Empty,
            TelegramMessageId = publicationResult.TelegramMessageId,
            PublishedAt = article.PublishedAt,
            Status = article.Status.ToString()
        };
        
        return Ok(APIResponse.Success(response));
    }
    
}
