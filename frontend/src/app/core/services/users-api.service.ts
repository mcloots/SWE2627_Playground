import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

import { appEnv } from '../config/app-env';
import { User } from '../models/user.model';
import { CreateUserFromIdentityRequest } from '../models/create-user-from-identity-request.model';
import { Post } from '../models/post.model';

@Injectable({
  providedIn: 'root'
})
export class UsersApiService {
  private readonly http = inject(HttpClient);

  getUsers(limit = 50) {
    return this.http.get<User[]>(`${appEnv.apiBaseUrl}/users`, {
      params: { limit },
    });
  }

  getFeed(userId: string) {
    return this.http.get<Post[]>(`${appEnv.apiBaseUrl}/users/${userId}/feed`);
  }

  createFromIdentity(request: CreateUserFromIdentityRequest) {
    return this.http.post<User>(
      `${appEnv.apiBaseUrl}/users/from-identity`,
      request
    );
  }
}
