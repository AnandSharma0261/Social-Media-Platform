import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Like } from '../models/feed';

@Injectable({
  providedIn: 'root'
})
export class LikeService {
  private apiUrl = 'http://localhost:5182/Like';

  constructor(private http: HttpClient) {}

  getLikesByPost(postId: number): Observable<Like[]> {
    return this.http.get<Like[]>(`${this.apiUrl}/post/${postId}`);
  }

  getLikesCount(postId: number): Observable<number> {
    return this.http.get<number>(`${this.apiUrl}/post/${postId}/count`);
  }

  createLike(like: Like): Observable<Like> {
    return this.http.post<Like>(this.apiUrl, like);
  }

  deleteLike(userId: number, postId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/user/${userId}/post/${postId}`);
  }
}
