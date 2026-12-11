import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Order } from '../models/order';
import { ApiService } from './api';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  checkout(): Observable<Order> {
    return this.http.post<Order>(this.api.endpoint('orders/checkout'), null);
  }

  getMine(): Observable<Order[]> {
    return this.http.get<Order[]>(this.api.endpoint('orders'));
  }

  getMineById(orderId: number): Observable<Order> {
    return this.http.get<Order>(this.api.endpoint(`orders/${orderId}`));
  }

  cancelMine(orderId: number): Observable<Order> {
    return this.http.post<Order>(this.api.endpoint(`orders/${orderId}/cancel`), null);
  }

  getAll(): Observable<Order[]> {
    return this.http.get<Order[]>(this.api.endpoint('admin/orders'));
  }

  getById(orderId: number): Observable<Order> {
    return this.http.get<Order>(this.api.endpoint(`admin/orders/${orderId}`));
  }

  cancel(orderId: number): Observable<Order> {
    return this.http.post<Order>(this.api.endpoint(`admin/orders/${orderId}/cancel`), null);
  }
}
