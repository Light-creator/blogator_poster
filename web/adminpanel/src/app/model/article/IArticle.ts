// файл - описание из чего состоит статья (поля) и какие данные нужны для её публикации

// Описание статьи. Точно как сущность Article из твоего файла.
// Данные для создания/обновления статьи (без id, его сервер выдаст сам).
export interface IArticle {
  id: number;
  title: string;
  content: string;
  description: string;
  authorName: string;
  authorUrl: string;
  status?: string;               // "Published" / "Draft"
  telegraphUrl?: string;         // ссылка на Telegraph
  telegramMessageId?: string;    // ID сообщения в Telegram
  publishedAt?: string;          // дата публикации
}

export interface IArticleCreate {
  title: string;
  content: string;
  description: string;
  authorName: string;
  authorUrl: string;
}

// Данные для немедленной публикации (кнопка "Опубликовать сразу").
export interface IPublishNowRequest {
  title: string;
  content: string;
  description: string;
  authorName: string;
  authorUrl: string;
  publishToTelegram: boolean;
}