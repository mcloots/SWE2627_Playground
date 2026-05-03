export interface Post {
  id: string;
  authorId: string;
  authorUserName: string;
  authorDisplayName: string;
  content: string;
  createdAt: string;
  likeCount: number;
  likedByCurrentUser: boolean;
  comments: Comment[];
}

export interface Comment {
  id: string;
  postId: string;
  authorId: string;
  authorUserName: string;
  authorDisplayName: string;
  content: string;
  createdAt: string;
  likeCount: number;
  likedByCurrentUser: boolean;
}
