import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GiftItem, UpsertGiftItemRequest, PriceEstimateSuggestion } from '../models/gift.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class GiftsService {
  constructor(private http: HttpClient) {}

  getGifts(friendId: number): Observable<GiftItem[]> {
    return this.http.get<GiftItem[]>(`${environment.apiUrl}/friends/${friendId}/gifts`);
  }

  addGift(friendId: number, request: UpsertGiftItemRequest): Observable<GiftItem> {
    return this.http.post<GiftItem>(`${environment.apiUrl}/friends/${friendId}/gifts`, request);
  }

  updateGift(friendId: number, giftId: number, request: UpsertGiftItemRequest): Observable<GiftItem> {
    return this.http.put<GiftItem>(`${environment.apiUrl}/friends/${friendId}/gifts/${giftId}`, request);
  }

  deleteGift(friendId: number, giftId: number): Observable<void> {
    return this.http.delete<void>(`${environment.apiUrl}/friends/${friendId}/gifts/${giftId}`);
  }

  estimatePrice(query: string): Observable<PriceEstimateSuggestion[]> {
    return this.http.get<PriceEstimateSuggestion[]>(
      `${environment.apiUrl}/gifts/price-estimate?query=${encodeURIComponent(query)}`
    );
  }
}
