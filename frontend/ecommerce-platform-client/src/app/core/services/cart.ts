import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AddCartItemRequest, Cart, UpdateCartItemRequest } from '../models/cart';
import { ApiService } from './api';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.api.endpoint('cart'));
  }

  addItem(request: AddCartItemRequest): Observable<Cart> {
    return this.http.post<Cart>(this.api.endpoint('cart/items'), request);
  }

  updateItem(productId: number, request: UpdateCartItemRequest): Observable<Cart> {
    return this.http.put<Cart>(this.api.endpoint(`cart/items/${productId}`), request);
  }

  removeItem(productId: number): Observable<Cart> {
    return this.http.delete<Cart>(this.api.endpoint(`cart/items/${productId}`));
  }
}
