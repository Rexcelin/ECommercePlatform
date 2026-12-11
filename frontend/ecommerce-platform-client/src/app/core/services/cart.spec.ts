import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { CartService } from './cart';

describe('CartService', () => {
  let service: CartService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(CartService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('adds a product using the backend cart request shape', () => {
    const result = { cartId: 5, items: [], total: 0 };
    service.addItem({ productId: 21, quantity: 2 }).subscribe((cart) => expect(cart).toEqual(result));

    const request = http.expectOne('http://localhost:5123/api/cart/items');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ productId: 21, quantity: 2 });
    request.flush(result);
  });

  it('updates cart quantity using the backend endpoint and DTO', () => {
    service.updateItem(21, { quantity: 3 }).subscribe();
    const request = http.expectOne('http://localhost:5123/api/cart/items/21');
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ quantity: 3 });
    request.flush({ cartId: 5, items: [], total: 0 });
  });

  it('gets the authenticated customer cart', () => {
    const result = { cartId: null, items: [], total: 0 };
    service.getCart().subscribe((cart) => expect(cart).toEqual(result));
    const request = http.expectOne('http://localhost:5123/api/cart');
    expect(request.request.method).toBe('GET');
    request.flush(result);
  });

  it('removes a cart item using the backend item route', () => {
    const result = { cartId: 5, items: [], total: 0 };
    service.removeItem(21).subscribe((cart) => expect(cart).toEqual(result));
    const request = http.expectOne('http://localhost:5123/api/cart/items/21');
    expect(request.request.method).toBe('DELETE');
    request.flush(result);
  });
});
