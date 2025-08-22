import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { User } from '../models/user';
import { UserService } from '../services/user.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-select-user',
  standalone: true,
  imports: [
    MatFormFieldModule, 
    MatSelectModule, 
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatTooltipModule,
    FormsModule,
    CommonModule
  ],
  templateUrl: './select-user.component.html',
  styleUrl: './select-user.component.css'
})
export class SelectUserComponent implements OnInit {
  users: User[] = [];
  selectedUser: User | null = null;
  newUserName: string = '';
  
  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getUsers().subscribe(users => {
      this.users = users;
      if (this.users.length > 0 && !this.selectedUser) {
        this.onSelectUser(this.users[0]);
      }
    });
  }

  createUser(): void {
    if (this.newUserName && this.newUserName.trim() !== '') {
      const newUser: User = {
        userID: 0, // Will be assigned by backend
        userName: this.newUserName.trim()
      };

      this.userService.createUser(newUser).subscribe({
        next: (createdUser) => {
          this.users.push(createdUser);
          this.onSelectUser(createdUser);
          this.newUserName = ''; // Clear input
          console.log('User created successfully:', createdUser);
        },
        error: (error) => {
          console.error('Error creating user:', error);
        }
      });
    }
  }

  onSelectUser(user: User): void {
    this.selectedUser = user;
    this.userService.setSelectedUser(user);
  }
}
