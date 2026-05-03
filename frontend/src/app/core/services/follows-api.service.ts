import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

import { appEnv } from '../config/app-env';
import { Follow } from '../models/follow.model';
import { FollowUserRequest } from '../models/follow-user-request.model';

@Injectable({
  providedIn: 'root',
})
export class FollowsApiService {
  private readonly http = inject(HttpClient);

  follow(request: FollowUserRequest) {
    return this.http.post<Follow>(`${appEnv.apiBaseUrl}/follows`, request);
  }

  getFollowing(followerId: string) {
    return this.http.get<Follow[]>(`${appEnv.apiBaseUrl}/follows/${followerId}`);
  }

  unfollow(request: FollowUserRequest) {
    return this.http.delete(`${appEnv.apiBaseUrl}/follows`, { body: request });
  }
}
