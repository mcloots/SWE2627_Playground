import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

import { appEnv } from '../config/app-env';
import { AddCommentRequest } from '../models/add-comment-request.model';
import { CreatePostRequest } from '../models/create-post-request.model';
import { Comment, Post } from '../models/post.model';

@Injectable({
  providedIn: 'root',
})
export class PostsApiService {
  private readonly http = inject(HttpClient);

  getPosts() {
    return this.http.get<Post[]>(`${appEnv.apiBaseUrl}/posts`);
  }

  createPost(request: CreatePostRequest) {
    return this.http.post<Post>(`${appEnv.apiBaseUrl}/posts`, request);
  }

  togglePostLike(postId: string, userId: string) {
    return this.http.post<{ liked: boolean }>(`${appEnv.apiBaseUrl}/posts/${postId}/likes`, { userId });
  }

  addComment(postId: string, request: AddCommentRequest) {
    return this.http.post<Comment>(`${appEnv.apiBaseUrl}/posts/${postId}/comments`, request);
  }

  toggleCommentLike(commentId: string, userId: string) {
    return this.http.post<{ liked: boolean }>(`${appEnv.apiBaseUrl}/posts/comments/${commentId}/likes`, { userId });
  }
}
