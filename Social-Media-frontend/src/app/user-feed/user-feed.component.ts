import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FeedService } from '../services/feed.service';
import { LikeService } from '../services/like.service';
import { CommentService } from '../services/comment.service';
import { UserService } from '../services/user.service';
import { FeedItem, Like, Comment } from '../models/feed';
import { User } from '../models/user';

@Component({
  selector: 'app-user-feed',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-feed.component.html',
  styleUrls: ['./user-feed.component.css']
})
export class UserFeedComponent implements OnInit {
  feedItems: FeedItem[] = [];
  users: User[] = [];
  selectedUser: User | null = null;
  loading = true;
  error: string | null = null;
  
  // Comment form
  newComments: { [postId: number]: string } = {};
  commentErrors: { [postId: number]: string } = {};
  submittingComment: { [postId: number]: boolean } = {};

  constructor(
    private feedService: FeedService,
    private likeService: LikeService,
    private commentService: CommentService,
    private userService: UserService
  ) {}

  ngOnInit(): void {
    this.loadUsers();
    this.loadFeed();
  }

  loadUsers(): void {
    this.userService.getUsers().subscribe({
      next: (users) => {
        this.users = users;
        if (users.length > 0) {
          this.selectedUser = users[0];
        }
      },
      error: (err) => {
        console.error('Error loading users:', err);
      }
    });
  }

  loadFeed(): void {
    this.loading = true;
    this.feedService.getFeed().subscribe({
      next: (data) => {
        this.feedItems = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load feed';
        this.loading = false;
        console.error('Error loading feed:', err);
      }
    });
  }

  likePost(postId: number): void {
    if (!this.selectedUser) return;

    const like: Like = {
      likeID: 0,
      userID: this.selectedUser.userID,
      postID: postId
    };

    this.likeService.createLike(like).subscribe({
      next: () => {
        this.loadFeed(); // Refresh feed
      },
      error: (err) => {
        console.error('Error liking post:', err);
        alert('Error liking post. You may have already liked this post.');
      }
    });
  }

  addComment(postId: number): void {
    if (!this.selectedUser || !this.newComments[postId]?.trim()) return;

    this.submittingComment[postId] = true;
    this.commentErrors[postId] = '';

    // Check content moderation
    this.userService.moderateContent(this.newComments[postId]).subscribe({
      next: (moderationResult) => {
        if (!moderationResult.isValid) {
          this.commentErrors[postId] = moderationResult.message;
          this.submittingComment[postId] = false;
          return;
        }

        const comment: Comment = {
          commentID: 0,
          userID: this.selectedUser!.userID,
          postID: postId,
          content: this.newComments[postId]
        };

        this.commentService.createComment(comment).subscribe({
          next: () => {
            this.newComments[postId] = '';
            this.loadFeed(); // Refresh feed
            this.submittingComment[postId] = false;
          },
          error: (err) => {
            this.commentErrors[postId] = 'Failed to add comment';
            this.submittingComment[postId] = false;
            console.error('Error adding comment:', err);
          }
        });
      },
      error: (err) => {
        this.commentErrors[postId] = 'Failed to check content';
        this.submittingComment[postId] = false;
        console.error('Error checking content:', err);
      }
    });
  }

  isUserPost(postUserId: number): boolean {
    return this.selectedUser?.userID === postUserId;
  }

  hasUserLiked(likes: any[]): boolean {
    return this.selectedUser ? likes.some(like => like.userID === this.selectedUser!.userID) : false;
  }

  onUserChange(event: any): void {
    const userId = parseInt(event.target.value);
    this.selectedUser = this.users.find(u => u.userID === userId) || null;
  }
}
