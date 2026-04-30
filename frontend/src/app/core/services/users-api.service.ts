import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

import { appEnv } from '../config/app-env';
import { User } from '../models/user.model';
import { CreateUserFromIdentityRequest } from '../../features/users/create-user-from-identity/create-user-from-identity-request.model';

@Injectable({
  providedIn: 'root'
})
export class UsersApiService {
  private readonly http = inject(HttpClient);

  createFromIdentity(request: CreateUserFromIdentityRequest) {
    return this.http.post<User>(
      `${appEnv.apiBaseUrl}/users/from-identity`,
      request
    );
  }
}