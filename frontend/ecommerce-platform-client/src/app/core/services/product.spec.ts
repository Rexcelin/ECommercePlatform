import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { Product, ProductCreateRequest } from '../models/product';
import { ProductService } from './product';

describe('ProductService', () => {
  let service: ProductService;
  let http: HttpTestingController;

  const product: Product = {
    productId: 15,
    productName: 'Notebook',
    description: 'Lined notebook',
    price: 4.5,
    categoryId: 7,
    isActive: true,
  };
  const request: ProductCreateRequest = {
    productName: 'Notebook',
    description: 'Lined notebook',
    price: 4.5,
    categoryId: 7,
    isActive: true,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(ProductService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('gets all products', () => {
    service.getAll().subscribe((result) => expect(result).toEqual([product]));
    http.expectOne('http://localhost:5123/api/products').flush([product]);
  });

  it('gets a product by ID', () => {
    service.getById(15).subscribe((result) => expect(result).toEqual(product));
    http.expectOne('http://localhost:5123/api/products/15').flush(product);
  });

  it('creates a product', () => {
    service.create(request).subscribe((result) => expect(result).toEqual(product));
    const requestMatch = http.expectOne('http://localhost:5123/api/products');
    expect(requestMatch.request.method).toBe('POST');
    expect(requestMatch.request.body).toEqual(request);
    requestMatch.flush(product);
  });

  it('updates a product', () => {
    service.update(15, request).subscribe((result) => expect(result).toEqual(product));
    const requestMatch = http.expectOne('http://localhost:5123/api/products/15');
    expect(requestMatch.request.method).toBe('PUT');
    expect(requestMatch.request.body).toEqual(request);
    requestMatch.flush(product);
  });

  it('deletes a product', () => {
    service.delete(15).subscribe();
    const requestMatch = http.expectOne('http://localhost:5123/api/products/15');
    expect(requestMatch.request.method).toBe('DELETE');
    requestMatch.flush(null, { status: 204, statusText: 'No Content' });
  });

  it('surfaces HTTP errors', () => {
    let status = 0;
    service.getAll().subscribe({ error: (error: { status: number }) => (status = error.status) });
    http.expectOne('http://localhost:5123/api/products')
      .flush({ message: 'Unavailable' }, { status: 503, statusText: 'Unavailable' });
    expect(status).toBe(503);
  });
});
