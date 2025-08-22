export interface UserEngagement {
  userID: number;
  userName: string;
  postsCount: number;
  likesCount: number;
  commentsCount: number;
  engagementScore: number;
}

export interface ContentModerationResult {
  isValid: boolean;
  message: string;
  bannedWordsFound: string[];
}
