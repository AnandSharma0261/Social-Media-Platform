import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UserService } from '../services/user.service';
import { PostService } from '../services/post.service';
import { UserEngagement } from '../models/user-engagement';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  totalUsers = 0;
  totalPosts = 0;
  totalComments = 0;
  totalLikes = 0;
  topUsers: UserEngagement[] = [];

  constructor(
    private userService: UserService,
    private postService: PostService
  ) {}

  ngOnInit(): void {
    this.loadStats();
    this.loadTopUsers();
  }

  loadStats(): void {
    // Load users count
    this.userService.getUsers().subscribe({
      next: (users) => {
        this.totalUsers = users.length;
      },
      error: (err) => {
        console.error('Error loading users:', err);
      }
    });

    // Load posts count
    this.postService.getPosts().subscribe({
      next: (posts) => {
        this.totalPosts = posts.length;
      },
      error: (err) => {
        console.error('Error loading posts:', err);
      }
    });

    // For now, set dummy values for comments and likes
    // In a real app, you'd have separate endpoints for these
    this.totalComments = 25;
    this.totalLikes = 48;
  }

  loadTopUsers(): void {
    this.userService.getUserEngagementScores().subscribe({
      next: (engagements) => {
        this.topUsers = engagements.slice(0, 3); // Top 3 users
      },
      error: (err) => {
        console.error('Error loading engagement scores:', err);
      }
    });
  }
}
