// Компонент списка статей

import { Component, OnInit } from '@angular/core';
import { ArticleAPIService } from '../../../../service/API/article-api.service';
import { CrossposterAPIService } from '../../../../service/API/crossposter-api.service';
import { IArticle, IArticleCreate } from '../../../../model/article/IArticle';
import { PopupNotificationService } from '../../../../service/popup-notification.service';
import { AddArticleModalComponent } from './add-article-modal/add-article-modal.component';
import { BsModalService, BsModalRef } from 'ngx-bootstrap/modal';

@Component({
  selector: 'app-articles',
  standalone: false,
  templateUrl: './articles.component.html',
  styleUrl: './articles.component.css'
})
export class ArticlesComponent implements OnInit {
  protected articles: IArticle[] = [];
  protected bsModalRef?: BsModalRef;
  protected filter: 'all' | 'drafts' | 'published' = 'drafts';

  constructor(
    private articleApi: ArticleAPIService,
    private crossposterApi: CrossposterAPIService,
    private notification: PopupNotificationService,
    private modalService: BsModalService
  ) {}

  async ngOnInit() {
    await this.applyFilter();
  }

  // Загрузка статей в зависимости от фильтра
  protected async applyFilter() {
    switch (this.filter) {
      case 'all':
        this.articles = await this.articleApi.getAll();
        break;
      case 'drafts':
        this.articles = await this.articleApi.getDrafts();
        break;
      case 'published':
        this.articles = await this.articleApi.getPublished();
        break;
    }
  }

  // Смена фильтра и обновление списка
  protected async setFilter(filter: 'all' | 'drafts' | 'published') {
    this.filter = filter;
    await this.applyFilter();
  }

  // Открытие модалки создания
  protected openCreateModal() {
    this.bsModalRef = this.modalService.show(AddArticleModalComponent, {
      initialState: {
        creator: (article: IArticleCreate, publishNow: boolean) => this.addArticle(article, publishNow)
      }
    });
    this.bsModalRef.content?.event?.subscribe(() => this.applyFilter());
  }

  // Открытие модалки редактирования
  protected openEditModal(article: IArticle) {
    this.bsModalRef = this.modalService.show(AddArticleModalComponent, {
      initialState: {
        creator: (updated: IArticleCreate, publishNow: boolean) => this.updateArticle(article.id, updated, publishNow),
        article: article   // передаём данные для предзаполнения
      }
    });
    this.bsModalRef.content?.event?.subscribe(() => this.applyFilter());
  }

  // Создание статьи (с возможной немедленной публикацией)
  protected async addArticle(article: IArticleCreate, publishNow: boolean): Promise<IArticle> {
    const newArticle = await this.articleApi.createDraft(article);
    this.notification.success('ArticleCreated');
    if (publishNow) {
      await this.crossposterApi.publishNow({
        ...article,
        publishToTelegram: true
      });
      this.notification.success('ArticlePublished');
    }
    await this.applyFilter();
    return newArticle;
  }

  // Обновление статьи (с возможной публикацией после обновления)
  protected async updateArticle(id: number, article: IArticleCreate, publishNow: boolean): Promise<IArticle> {
    const updated = await this.articleApi.update(id, article);
    this.notification.success('ArticleUpdated');
    if (publishNow) {
      await this.crossposterApi.publishNow({
        ...article,
        publishToTelegram: true
      });
      this.notification.success('ArticlePublished');
    }
    await this.applyFilter();
    return updated;
  }

  // Удаление с подтверждением
  protected async deleteArticle(id: number) {
    if (!confirm('Удалить статью?')) return;
    await this.articleApi.remove(id);
    this.notification.success('ArticleDeleted');
    await this.applyFilter();
  }

  // Публикация существующей статьи по ID
  protected async publishExisting(id: number) {
    await this.crossposterApi.publishExisting(id);
    this.notification.success('ArticlePublished');
    await this.applyFilter();
  }
}