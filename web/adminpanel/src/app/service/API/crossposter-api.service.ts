// Сервис для кросспостинга

import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { APIServiceBaseService } from './apiservice-base.service';
import { IPublishNowRequest } from '../../model/article/IArticle';

@Injectable({ providedIn: 'root' })
export class CrossposterAPIService extends APIServiceBaseService {
  private readonly cCrossposterEndpoint = '/crossposter';

  constructor(private http: HttpClient) {
    super(http);
  }

  public async publishNow(request: IPublishNowRequest): Promise<void> {
    return await this.post<void, IPublishNowRequest>(
      `${this.cCrossposterEndpoint}/publish`,
      request
    );
  }

  public async publishExisting(articleId: number): Promise<void> {
    return await this.post<void, null>(
      `${this.cCrossposterEndpoint}/publish/${articleId}`,
      null
    );
  }
}