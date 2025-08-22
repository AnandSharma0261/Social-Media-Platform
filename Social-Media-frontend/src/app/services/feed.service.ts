import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { FeedItem } from '../models/feed';

@Injectable({
  providedIn: 'root'
})
export class FeedService {
  private apiUrl = 'http://localhost:5182/Feed';

  constructor(private http: HttpClient) {}

  getFeed(): Observable<FeedItem[]> {
    return this.http.get<FeedItem[]>(this.apiUrl);
  }
}
