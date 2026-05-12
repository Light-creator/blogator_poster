// Редактор статей(всплывающее окно с полями ввода)

import { Component, Input, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { IArticleCreate, IArticle } from '../../../../../model/article/IArticle';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-add-article-modal',
  standalone: false,
  templateUrl: './add-article-modal.component.html',
  styleUrl: './add-article-modal.component.css'
})
export class AddArticleModalComponent implements OnInit {
  protected articleForm: FormGroup;

  // Функция-создатель/редактор
  @Input() creator!: (article: IArticleCreate, publishNow: boolean) => Promise<IArticle>;

  // Если передана статья – форма заполнится её данными
  @Input() article?: IArticle;

  // Событие уведомления родителя
  public event: Subject<void> = new Subject<void>();

  constructor(public bsModalRef: BsModalRef, private fb: FormBuilder) {
    this.articleForm = this.fb.group({
      title: [''],
      content: [''],
      description: [''],
      authorName: [''],
      authorUrl: [''],
      publishToTelegram: [false]
    });
  }

  ngOnInit() {
    // Предзаполнение полей, если передана статья для редактирования
    if (this.article) {
      this.articleForm.patchValue({
        title: this.article.title,
        content: this.article.content,
        description: this.article.description,
        authorName: this.article.authorName,
        authorUrl: this.article.authorUrl
      });
    }
  }

  protected async submit() {
    const { publishToTelegram, ...articleData } = this.articleForm.value;
    await this.creator(articleData, publishToTelegram);
    this.event.next();
    this.bsModalRef.hide();
  }
}