namespace BlogAtor.Core.Publishers;

using System.Text;
using System.Text.Json;
using BlogAtor.Core.Abstractions;
using BlogAtor.Core.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

public class TelegramPublisher : ISocialMediaPublisher
{
    private readonly HttpClient _httpClient;
    private readonly ITelegramBotClient _botClient;
    private readonly ILogger<TelegramPublisher> _logger;
    private readonly string _telegraphAccessToken;
    private readonly string _telegramChannelId;

    public TelegramPublisher(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<TelegramPublisher> logger)
    {
        _httpClient = httpClientFactory.CreateClient();
        _logger = logger;
        
    _telegraphAccessToken = configuration["Telegraph:AccessToken"] ?? "3d5e72ce1f0853ba76cb5da930b45ed56776ba6efc57cf0a23a5e4b8248d";
    _telegramChannelId = configuration["Telegram:ChannelId"] ?? "-1003978030428";
    var telegramBotToken = configuration["Telegram:BotToken"] ?? "8740030639:AAGbqp-PG8HMe-UPljvPZITpQlTWwRbjjTg";
        
        _botClient = new TelegramBotClient(telegramBotToken);
    }

    public async Task<PublicationResult> PublishAsync(Article article)
    {
        var result = new PublicationResult();
        
        try
        {
            // Шаг 1: Публикация в Telegra.ph
            var telegraphUrl = await PublishToTelegraphAsync(article);
            if (string.IsNullOrEmpty(telegraphUrl))
            {
                result.Success = false;
                result.ErrorMessage = "Failed to publish to Telegra.ph";
                return result;
            }
            
            result.Url = telegraphUrl;
            
            // Шаг 2: Отправка сообщения в Telegram канал
            var telegramMessageId = await SendToTelegramAsync(article, telegraphUrl);
            if (!string.IsNullOrEmpty(telegramMessageId))
            {
                result.TelegramMessageId = telegramMessageId;
            }
            
            result.Success = true;
            _logger.LogInformation("Successfully published article '{Title}' to {Url}", 
                article.Title, telegraphUrl);
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Error publishing article '{Title}'", article.Title);
        }
        
        return result;
    }

    private async Task<string?> PublishToTelegraphAsync(Article article)
    {
        var telegraphApiUrl = "https://api.telegra.ph";
        
        // Конвертируем HTML контент в формат Telegra.ph
        var content = ConvertHtmlToTelegraphNodes(article.Content);
        
        var createPageRequest = new
        {
            access_token = _telegraphAccessToken,
            title = article.Title,
            author_name = article.AuthorName ?? "BlogAtor",
            author_url = article.AuthorUrl ?? "",
            content = content,
            return_content = false
        };
        
        var json = JsonSerializer.Serialize(createPageRequest);
        var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync($"{telegraphApiUrl}/createPage", httpContent);
        var responseJson = await response.Content.ReadAsStringAsync();
        
        using var doc = JsonDocument.Parse(responseJson);
        var root = doc.RootElement;
        
        if (root.GetProperty("ok").GetBoolean())
        {
            var path = root.GetProperty("result").GetProperty("path").GetString();
            return $"https://telegra.ph/{path}";
        }
        
        var error = root.GetProperty("error").GetString();
        _logger.LogError("Telegraph API error: {Error}", error);
        return null;
    }

    private List<object> ConvertHtmlToTelegraphNodes(string html)
    {
        // Простая конвертация HTML в ноды Telegra.ph
        // Для сложного HTML потребуется более продвинутый парсер
        var nodes = new List<object>();
        
        if (string.IsNullOrWhiteSpace(html))
        {
            return nodes;
        }

        // Разбиваем по параграфам
        var paragraphs = html.Split(new[] { "</p>", "<p>", "<br>", "<br/>", "<br />" }, 
            StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var paragraph in paragraphs)
        {
            var cleanText = System.Net.WebUtility.HtmlDecode(paragraph.Trim());
            if (!string.IsNullOrWhiteSpace(cleanText))
            {
                nodes.Add(new { tag = "p", children = new[] { cleanText } });
            }
        }
        
        return nodes;
    }

    private async Task<string?> SendToTelegramAsync(Article article, string telegraphUrl)
    {
      if (_botClient == null || string.IsNullOrEmpty(_telegramChannelId))
      {
        _logger.LogWarning("Telegram bot not configured");
        return null;
      }

      // Формируем красивое сообщение для Telegram
      var messageText = new StringBuilder();
      messageText.AppendLine($"📝 <b>{EscapeHtml(article.Title)}</b>");
      messageText.AppendLine();

      if (!string.IsNullOrEmpty(article.Description))
      {
        messageText.AppendLine($"{EscapeHtml(article.Description)}");
        messageText.AppendLine();
      }

      messageText.AppendLine($"🔗 <a href=\"{telegraphUrl}\">Читать статью полностью</a>");

      if (!string.IsNullOrEmpty(article.AuthorName))
      {
        messageText.AppendLine();
        messageText.AppendLine($"✍️ <i>{EscapeHtml(article.AuthorName)}</i>");
      }

      try
      {
        // Исправленный вызов - убран параметр disableWebPagePreview
        var message = await _botClient.SendMessage(
            chatId: _telegramChannelId,
            text: messageText.ToString(),
            parseMode: ParseMode.Html
            // Параметр disableWebPagePreview удален
            );

        return message.MessageId.ToString();
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Failed to send message to Telegram channel");
        return null;
      }
    } 

    private static string EscapeHtml(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        
        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");
    }
}
