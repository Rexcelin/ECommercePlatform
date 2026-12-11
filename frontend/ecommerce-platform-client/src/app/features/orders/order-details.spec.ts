import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { BehaviorSubject, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Order } from '../../core/models/order';
import { OrderService } from '../../core/services/orders';
import { OrderDetails } from './order-details';

describe('OrderDetails', () => {
  let fixture: ComponentFixture<OrderDetails>;
  let orderService: {
    getMineById: ReturnType<typeof vi.fn>;
    cancelMine: ReturnType<typeof vi.fn>;
  };
  const params = new BehaviorSubject(convertToParamMap({ id: '42' }));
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

  beforeEach(async () => {
    params.next(convertToParamMap({ id: '42' }));
    orderService = {
      getMineById: vi.fn(() => of(order)),
      cancelMine: vi.fn(() => of({
        ...order,
        status: 'Cancelled',
        cancelledAtUtc: '2026-12-10T11:00:00Z',
      })),
    };
    await TestBed.configureTestingModule({
      imports: [OrderDetails],
      providers: [
        provideRouter([]),
        { provide: ActivatedRoute, useValue: { paramMap: params.asObservable(), snapshot: { data: {} } } },
        { provide: OrderService, useValue: orderService },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(OrderDetails);
    fixture.detectChanges();
  });

  it('loads and displays the customer order details', () => {
    expect(orderService.getMineById).toHaveBeenCalledWith(42);
    const text = (fixture.nativeElement as HTMLElement).textContent;
    expect(text).toContain('Notebook');
    expect(text).toContain('Placed');
    expect(text).toContain('9.00');
  });

  it('cancels a placed order after confirmation and reflects the returned status', () => {
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(true);
    fixture.componentInstance.cancel(order);
    fixture.detectChanges();

    expect(confirm).toHaveBeenCalledOnce();
    expect(orderService.cancelMine).toHaveBeenCalledWith(42);
    expect(fixture.componentInstance.order()?.status).toBe('Cancelled');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Order cancelled.');
    confirm.mockRestore();
  });

  it('shows API cancellation errors without replacing the order', () => {
    orderService.cancelMine.mockReturnValue(throwError(() => new HttpErrorResponse({
      status: 409,
      error: { message: 'This order cannot be cancelled.' },
    })));
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(true);
    fixture.componentInstance.cancel(order);
    fixture.detectChanges();

    expect(fixture.componentInstance.order()?.status).toBe('Placed');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('This order cannot be cancelled.');
    confirm.mockRestore();
  });
});
