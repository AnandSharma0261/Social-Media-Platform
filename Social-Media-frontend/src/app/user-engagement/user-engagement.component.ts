import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserService } from '../services/user.service';
import { UserEngagement } from '../models/user-engagement';

@Component({
  selector: 'app-user-engagement',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './user-engagement.component.html',
  styleUrls: ['./user-engagement.component.css']
})
export class UserEngagementComponent implements OnInit {
  userEngagements: UserEngagement[] = [];
  loading = true;
  error: string | null = null;

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadUserEngagements();
  }

  loadUserEngagements(): void {
    this.loading = true;
    this.userService.getUserEngagementScores().subscribe({
      next: (data) => {
        this.userEngagements = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load user engagement scores';
        this.loading = false;
        console.error('Error loading engagements:', err);
      }
    });
  }
}
