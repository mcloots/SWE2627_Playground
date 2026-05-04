import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';

import { FollowsApiService } from '../../core/services/follows-api.service';
import { PostsApiService } from '../../core/services/posts-api.service';
import { UsersApiService } from '../../core/services/users-api.service';
import { Post } from '../../core/models/post.model';
import { User } from '../../core/models/user.model';
import { Follow } from '../../core/models/follow.model';

type LoadState = 'loading' | 'loaded' | 'error';
type SaveState = 'idle' | 'saving';

@Component({
  selector: 'app-home-page',
  imports: [DatePipe],
  templateUrl: './home-page.html',
})
export class HomePage {
  readonly maxPostLength = 500;
  readonly maxCommentLength = 300;
  readonly allowedTextHint = 'Letters, numbers, spaces and safe punctuation only.';

  private readonly usersApi = inject(UsersApiService);
  private readonly postsApi = inject(PostsApiService);
  private readonly followsApi = inject(FollowsApiService);

  readonly users = signal<User[]>([]);
  readonly feed = signal<Post[]>([]);
  readonly following = signal<Follow[]>([]);
  readonly selectedUserId = signal<string | null>(null);
  readonly postContent = signal('');
  readonly commentDrafts = signal<Record<string, string>>({});
  readonly loadState = signal<LoadState>('loading');
  readonly saveState = signal<SaveState>('idle');
  readonly error = signal<string | null>(null);

  readonly selectedUser = computed(() =>
    this.users().find((user) => user.id === this.selectedUserId()) ?? null
  );

  readonly peopleToFollow = computed(() =>
    this.users().filter((user) =>
      user.id !== this.selectedUserId() &&
      !this.following().some((follow) => follow.followedId === user.id)
    )
  );

  readonly canPost = computed(() =>
    this.saveState() === 'idle' &&
    this.selectedUserId() !== null &&
    this.isSafeText(this.postContent()) &&
    this.postContent().trim().length <= this.maxPostLength
  );

  readonly isLoading = computed(() => this.loadState() === 'loading');
  readonly isError = computed(() => this.loadState() === 'error');

  constructor() {
    this.loadUsers();
  }

  selectUser(userId: string): void {
    if (this.selectedUserId() === userId) {
      return;
    }

    this.selectedUserId.set(userId);
    this.loadSocialData();
  }

  createPost(): void {
    const authorId = this.selectedUserId();
    const content = this.postContent().trim();

    if (!authorId || !content || this.saveState() === 'saving') {
      return;
    }

    this.saveState.set('saving');
    this.error.set(null);

    this.postsApi.createPost({ authorId, content }).subscribe({
      next: (post) => {
        this.postContent.set('');
        this.feed.update((posts) => [post, ...posts]);
        this.saveState.set('idle');
      },
      error: () => {
        this.error.set('Post could not be created.');
        this.saveState.set('idle');
      },
    });
  }

  follow(userId: string): void {
    const followerId = this.selectedUserId();

    if (!followerId || followerId === userId) {
      return;
    }

    this.followsApi.follow({ followerId, followedId: userId }).subscribe({
      next: () => this.loadSocialData(),
      error: () => this.error.set('Follow could not be created. You might already follow this user.'),
    });
  }

  setCommentDraft(postId: string, content: string): void {
    this.commentDrafts.update((drafts) => ({ ...drafts, [postId]: content }));
  }

  unfollow(userId: string): void {
    const followerId = this.selectedUserId();

    if (!followerId) {
      return;
    }

    this.followsApi.unfollow({ followerId, followedId: userId }).subscribe({
      next: () => this.loadSocialData(),
      error: () => this.error.set('Unfollow could not be completed.'),
    });
  }

  togglePostLike(post: Post): void {
    const userId = this.selectedUserId();

    if (!userId || this.isOwnPost(post)) {
      return;
    }

    this.feed.update((posts) =>
      posts.map((item) =>
        item.id === post.id
          ? {
              ...item,
              likedByCurrentUser: !item.likedByCurrentUser,
              likeCount: item.likeCount + (item.likedByCurrentUser ? -1 : 1),
            }
          : item
      )
    );

    this.postsApi.togglePostLike(post.id, userId).subscribe({
      error: () => this.loadFeed(),
    });
  }

  addComment(postId: string): void {
    const authorId = this.selectedUserId();
    const content = (this.commentDrafts()[postId] ?? '').trim();

    if (!authorId || !this.canComment(postId)) {
      return;
    }

    this.postsApi.addComment(postId, { authorId, content }).subscribe({
      next: (comment) => {
        this.commentDrafts.update((drafts) => ({ ...drafts, [postId]: '' }));
        this.feed.update((posts) =>
          posts.map((post) =>
            post.id === postId
              ? { ...post, comments: [...post.comments, comment] }
              : post
          )
        );
      },
      error: () => this.error.set('Comment could not be created.'),
    });
  }

  toggleCommentLike(postId: string, commentId: string): void {
    const userId = this.selectedUserId();

    const comment = this.feed()
      .find((post) => post.id === postId)
      ?.comments.find((item) => item.id === commentId);

    if (!userId || !comment || this.isOwnComment(comment)) {
      return;
    }

    this.feed.update((posts) =>
      posts.map((post) =>
        post.id === postId
          ? {
              ...post,
              comments: post.comments.map((comment) =>
                comment.id === commentId
                  ? {
                      ...comment,
                      likedByCurrentUser: !comment.likedByCurrentUser,
                      likeCount: comment.likeCount + (comment.likedByCurrentUser ? -1 : 1),
                    }
                  : comment
              ),
            }
          : post
      )
    );

    this.postsApi.toggleCommentLike(commentId, userId).subscribe({
      error: () => this.loadFeed(),
    });
  }

  trackById(_: number, item: { id: string }): string {
    return item.id;
  }

  isOwnPost(post: Post): boolean {
    return post.authorId === this.selectedUserId();
  }

  isOwnComment(comment: { authorId: string }): boolean {
    return comment.authorId === this.selectedUserId();
  }

  canComment(postId: string): boolean {
    const content = this.commentDrafts()[postId] ?? '';

    return this.isSafeText(content) && content.trim().length <= this.maxCommentLength;
  }

  private isSafeText(value: string): boolean {
    const content = value.trim();

    return content.length > 0 && /^[\p{L}\p{N}\s.,!?;:'"()@+\-_/]+$/u.test(content);
  }

  private loadUsers(): void {
    this.loadState.set('loading');
    this.error.set(null);

    this.usersApi.getUsers(20).subscribe({
      next: (users) => {
        this.users.set(users);
        this.selectedUserId.set(users[0]?.id ?? null);
        this.loadSocialData();
      },
      error: () => {
        this.loadState.set('error');
        this.error.set('Users could not be loaded.');
      },
    });
  }

  private loadFeed(): void {
    const userId = this.selectedUserId();

    if (!userId) {
      this.feed.set([]);
      this.loadState.set('loaded');
      return;
    }

    this.loadState.set('loading');
    this.error.set(null);

    this.usersApi.getFeed(userId).subscribe({
      next: (posts) => {
        this.feed.set(posts);
        this.loadState.set('loaded');
      },
      error: () => {
        this.feed.set([]);
        this.loadState.set('error');
        this.error.set('Feed could not be loaded.');
      },
    });
  }

  private loadFollowing(): void {
    const userId = this.selectedUserId();

    if (!userId) {
      this.following.set([]);
      return;
    }

    this.followsApi.getFollowing(userId).subscribe({
      next: (following) => this.following.set(following),
      error: () => this.error.set('Following list could not be loaded.'),
    });
  }

  private loadSocialData(): void {
    this.loadFollowing();
    this.loadFeed();
  }
}
