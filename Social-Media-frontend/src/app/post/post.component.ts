import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Post } from '../models/post';
import { PostService } from '../services/post.service';
import { FormsModule } from '@angular/forms';
import { User } from '../models/user';
import { UserService } from '../services/user.service';

@Component({
  selector: 'app-post',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './post.component.html',
  styleUrl: './post.component.css'
})
export class PostComponent implements OnInit {
  posts: Post[] = [];
  newPost: Post = { postID: 0, userID: 0, content: '' };
  editPost: Post | null = null;
  selectedUser: User | null = null;
  
  // Content moderation
  contentError: string = '';
  isSubmitting: boolean = false;

  constructor(private postService: PostService, private userService: UserService) {}

  ngOnInit(): void {
    this.userService.selectedUser$.subscribe(user => {
      this.selectedUser = user;
      this.loadPosts();
    });
  }

  loadPosts(): void {
    if (this.selectedUser) {
      this.postService.getPosts().subscribe(posts => {
        this.posts = posts.filter(post => post.userID === this.selectedUser?.userID);
      });
    }
  }

  addPost(): void {
    if (this.selectedUser && this.newPost.content.trim()) {
      this.isSubmitting = true;
      this.contentError = '';
      
      // Check content moderation first
      this.userService.moderateContent(this.newPost.content).subscribe({
        next: (moderationResult) => {
          if (!moderationResult.isValid) {
            this.contentError = moderationResult.message;
            this.isSubmitting = false;
            return;
          }
          
          // If content is valid, create the post
          this.newPost.userID = this.selectedUser!.userID;
          this.postService.createPost(this.newPost).subscribe({
            next: (response) => {
              this.loadPosts();
              this.newPost.content = '';
              this.isSubmitting = false;
            },
            error: (err) => {
              this.contentError = err.error || 'Failed to create post';
              this.isSubmitting = false;
            }
          });
        },
        error: (err) => {
          this.contentError = 'Failed to check content';
          this.isSubmitting = false;
        }
      });
    }
  }

  updatePost(): void {
    if (this.editPost) {
      this.postService.updatePost(this.editPost).subscribe(() => {
        this.loadPosts();
        this.editPost = null;
      });
    }
  }

  deletePost(id: number): void {
    this.postService.deletePost(id).subscribe(() => this.loadPosts());
  }

  setEditPost(post: Post): void {
    this.editPost = { ...post };
  }

  clearEditPost(): void {
    this.editPost = null;
  }

}
