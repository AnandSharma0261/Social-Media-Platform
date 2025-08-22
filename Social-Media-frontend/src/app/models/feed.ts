export interface Like {
  likeID: number;
  userID: number;
  postID: number;
}

export interface Comment {
  commentID: number;
  userID: number;
  postID: number;
  content: string;
}

export interface FeedItem {
  postID: number;
  userID: number;
  userName: string;
  content: string;
  createdAt: Date;
  likesCount: number;
  commentsCount: number;
  comments: FeedComment[];
  likes: FeedLike[];
}

export interface FeedComment {
  commentID: number;
  userID: number;
  userName: string;
  content: string;
  createdAt: Date;
}

export interface FeedLike {
  likeID: number;
  userID: number;
  userName: string;
}
