import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { Order } from '../models/order';
import { OrderService } from './orders';

describe('OrderService', () => {
  let service: OrderService;
  let http: HttpTestingController;

  const order: Order = {
    orderId: 42,
    userId: 3,
    status: 'Placed',
    createdAtUtc: '2026-12-10T10:00:00Z',
    cancelledAtUtc: null,
    items: [{
      productId: 21,
      productName: 'Notebook',
      quantity: 2,
      unitPrice: 4.5,
      lineTotal: 9,
    }],
    totalAmount: 9,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(OrderService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('checks out the current customer cart', () => {
    service.checkout().subscribe((result) => expect(result).toEqual(order));
    const request = http.expectOne('http://localhost:5123/api/orders/checkout');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toBeNull();
    request.flush(order, { status: 201, statusText: 'Created' });
  });

  it('loads the signed-in customer order history', () => {
    service.getMine().subscribe((result) => expect(result).toEqual([order]));
    const request = http.expectOne('http://localhost:5123/api/orders');
    expect(request.request.method).toBe('GET');
    request.flush([order]);
  });

  it('loads one customer order by ID', () => {
    service.getMineById(42).subscribe((result) => expect(result).toEqual(order));
    const request = http.expectOne('http://localhost:5123/api/orders/42');
    expect(request.request.method).toBe('GET');
    request.flush(order);
  });

  it('cancels a customer order through the implemented cancellation route', () => {
    const cancelled = { ...order, status: 'Cancelled', cancelledAtUtc: '2026-12-10T11:00:00Z' };
    service.cancelMine(42).subscribe((result) => expect(result).toEqual(cancelled));
    const request = http.expectOne('http://localhost:5123/api/orders/42/cancel');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toBeNull();
    request.flush(cancelled);
  });

  it('lists all orders for an authenticated admin', () => {
    service.getAll().subscribe((result) => expect(result).toEqual([order]));
    const request = http.expectOne('http://localhost:5123/api/admin/orders');
    expect(request.request.method).toBe('GET');
    request.flush([order]);
  });

  it('gets and cancels an order through the admin endpoints', () => {
    service.getById(42).subscribe((result) => expect(result).toEqual(order));
    const getRequest = http.expectOne('http://localhost:5123/api/admin/orders/42');
    expect(getRequest.request.method).toBe('GET');
    getRequest.flush(order);

    const cancelled = { ...order, status: 'Cancelled', cancelledAtUtc: '2026-12-10T11:00:00Z' };
    service.cancel(42).subscribe((result) => expect(result).toEqual(cancelled));
    const cancelRequest = http.expectOne('http://localhost:5123/api/admin/orders/42/cancel');
    expect(cancelRequest.request.method).toBe('POST');
    expect(cancelRequest.request.body).toBeNull();
    cancelRequest.flush(cancelled);
  });
});
