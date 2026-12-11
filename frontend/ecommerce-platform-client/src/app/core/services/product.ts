import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  Product,
  ProductCreateRequest,
  ProductUpdateRequest,
} from '../models/product';
import { ApiService } from './api';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.api.endpoint('products'));
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(this.api.endpoint(`products/${id}`));
  }

  create(request: ProductCreateRequest): Observable<Product> {
    return this.http.post<Product>(this.api.endpoint('products'), request);
  }

  update(id: number, request: ProductUpdateRequest): Observable<Product> {
    return this.http.put<Product>(this.api.endpoint(`products/${id}`), request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(this.api.endpoint(`products/${id}`));
  }
}
