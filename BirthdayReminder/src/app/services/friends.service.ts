import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Friend, UpsertFriendRequest } from '../models/friend.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class FriendsService {
  private readonly baseUrl = `${environment.apiUrl}/friends`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Friend[]> {
    return this.http.get<Friend[]>(this.baseUrl);
  }

  getById(id: number): Observable<Friend> {
    return this.http.get<Friend>(`${this.baseUrl}/${id}`);
  }

  create(request: UpsertFriendRequest): Observable<Friend> {
    return this.http.post<Friend>(this.baseUrl, request);
  }

  update(id: number, request: UpsertFriendRequest): Observable<Friend> {
    return this.http.put<Friend>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
