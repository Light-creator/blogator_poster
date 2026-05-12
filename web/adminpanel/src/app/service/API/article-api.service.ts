// Сервис для статей

import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { APIServiceBaseService } from './apiservice-base.service';
import { IArticle, IArticleCreate } from '../../model/article/IArticle';
import { lastValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ArticleAPIService extends APIServiceBaseService {
  private readonly cArticleEndpoint = '/article';
  private readonly cDraftsEndpoint = '/article/drafts';
  private readonly cPublishedEndpoint = '/article/published';

  constructor(private http: HttpClient) {
    super(http);
  }

  public async getAll(): Promise<IArticle[]> {
    return await this.get<IArticle[]>(this.cArticleEndpoint);
  }

  public async getDrafts(): Promise<IArticle[]> {
    return await this.get<IArticle[]>(this.cDraftsEndpoint);
  }

  public async getPublished(): Promise<IArticle[]> {
    return await this.get<IArticle[]>(this.cPublishedEndpoint);
  }

  public async createDraft(article: IArticleCreate): Promise<IArticle> {
    // APIServiceBaseService.post<T, D>(path, data) – нужны два типа!
    return await this.post<IArticle, IArticleCreate>(
      `${this.cArticleEndpoint}/draft`,
      article
    );
  }

  public async update(id: number, article: IArticleCreate): Promise<IArticle> {
    // Для PUT используем HttpClient напрямую, т.к. в базовом сервисе нет метода put.
    // Базовый URL (/api) добавится из окружения или прокси.
    return await lastValueFrom(
      this.http.put<IArticle>(`/api${this.cArticleEndpoint}/${id}`, article)
    );
  }

  public async remove(id: number): Promise<void> {
    // Вызываем базовый delete, который шлёт DELETE-запрос.
    // Тип данных для удаления – void (или любой другой, если нужно).
    await super.delete<void, void>(`${this.cArticleEndpoint}/${id}`, undefined!);
  }
}