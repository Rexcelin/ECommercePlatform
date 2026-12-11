import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api';
import {
  Category,
  CategoryCreateRequest,
  CategoryUpdateRequest,
} from '../models/category';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly api = inject(ApiService);
  private readonly http = inject(HttpClient);

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(this.api.endpoint('categories'));
  }

  getById(id: number): Observable<Category> {
    return this.http.get<Category>(this.api.endpoint(`categories/${id}`));
  }

  create(request: CategoryCreateRequest): Observable<Category> {
    return this.http.post<Category>(this.api.endpoint('categories'), request);
  }

  update(id: number, request: CategoryUpdateRequest): Observable<Category> {
    return this.http.put<Category>(this.api.endpoint(`categories/${id}`), request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(this.api.endpoint(`categories/${id}`));
  }
}
