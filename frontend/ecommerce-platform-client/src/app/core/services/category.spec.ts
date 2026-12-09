import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { Category, CategoryCreateRequest } from '../models/category';
import { CategoryService } from './category';

describe('CategoryService', () => {
  let service: CategoryService;
  let http: HttpTestingController;

  const category: Category = {
    categoryId: 7,
    categoryName: 'Books',
    description: 'Printed books',
    isActive: true,
  };
  const request: CategoryCreateRequest = {
    categoryName: 'Books',
    description: 'Printed books',
    isActive: true,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(CategoryService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets all categories', () => {
    service.getAll().subscribe((result) => expect(result).toEqual([category]));
    http.expectOne('http://localhost:5123/api/categories').flush([category]);
  });

  it('gets a category by ID', () => {
    service.getById(7).subscribe((result) => expect(result).toEqual(category));
    http.expectOne('http://localhost:5123/api/categories/7').flush(category);
  });

  it('creates a category', () => {
    service.create(request).subscribe((result) => expect(result).toEqual(category));
    const requestMatch = http.expectOne('http://localhost:5123/api/categories');
    expect(requestMatch.request.method).toBe('POST');
    expect(requestMatch.request.body).toEqual(request);
    requestMatch.flush(category);
  });

  it('updates a category', () => {
    service.update(7, request).subscribe((result) => expect(result).toEqual(category));
    const requestMatch = http.expectOne('http://localhost:5123/api/categories/7');
    expect(requestMatch.request.method).toBe('PUT');
    expect(requestMatch.request.body).toEqual(request);
    requestMatch.flush(category);
  });

  it('deletes a category', () => {
    service.delete(7).subscribe();
    const requestMatch = http.expectOne('http://localhost:5123/api/categories/7');
    expect(requestMatch.request.method).toBe('DELETE');
    requestMatch.flush(null, { status: 204, statusText: 'No Content' });
  });

  it('surfaces HTTP errors', () => {
    let status = 0;
    service.getAll().subscribe({ error: (error: { status: number }) => (status = error.status) });
    http.expectOne('http://localhost:5123/api/categories')
      .flush({ message: 'Unavailable' }, { status: 503, statusText: 'Unavailable' });
    expect(status).toBe(503);
  });
});
