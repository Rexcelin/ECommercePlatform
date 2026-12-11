import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Cart } from '../../core/models/cart';
import { Order } from '../../core/models/order';
import { CartService } from '../../core/services/cart';
import { OrderService } from '../../core/services/orders';
import { CartPage } from './cart-page';

describe('CartPage', () => {
  let fixture: ComponentFixture<CartPage>;
  let cartService: {
    getCart: ReturnType<typeof vi.fn>;
    updateItem: ReturnType<typeof vi.fn>;
    removeItem: ReturnType<typeof vi.fn>;
  };
  let orderService: { checkout: ReturnType<typeof vi.fn> };

  const cart: Cart = {
    cartId: 5,
    items: [{
      productId: 21,
      productName: 'Notebook',
      quantity: 1,
      unitPrice: 4.5,
      lineTotal: 4.5,
      availableStock: 3,
      isAvailable: true,
    }],
    total: 4.5,
  };
  const order: Order = {
    orderId: 42,
    userId: 3,
    status: 'Placed',
    createdAtUtc: '2026-12-10T10:00:00Z',
    cancelledAtUtc: null,
    items: [],
    totalAmount: 4.5,
  };

  beforeEach(async () => {
    cartService = {
      getCart: vi.fn(() => of(cart)),
      updateItem: vi.fn(() => of(cart)),
      removeItem: vi.fn(() => of({ cartId: 5, items: [], total: 0 } satisfies Cart)),
    };
    orderService = { checkout: vi.fn(() => of(order)) };
    await TestBed.configureTestingModule({
      imports: [CartPage],
      providers: [
        provideRouter([]),
        { provide: CartService, useValue: cartService },
        { provide: OrderService, useValue: orderService },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(CartPage);
    fixture.detectChanges();
  });

  it('shows an empty state for an empty backend cart', () => {
    cartService.getCart.mockReturnValue(of({ cartId: null, items: [], total: 0 }));
    fixture.componentInstance.load();
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Your cart is empty');
  });

  it('validates quantities against available stock before updating', () => {
    const input = (fixture.nativeElement as HTMLElement).querySelector('input') as HTMLInputElement;
    input.value = '4';
    input.dispatchEvent(new Event('change'));
    fixture.detectChanges();

    expect(cartService.updateItem).not.toHaveBeenCalled();
    expect(input.value).toBe('1');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Enter a quantity from 1 to 3.');
  });

  it('updates valid quantities using the cart service', () => {
    const updated: Cart = {
      ...cart,
      items: [{ ...cart.items[0], quantity: 2, lineTotal: 9 }],
      total: 9,
    };
    cartService.updateItem.mockReturnValue(of(updated));
    const input = (fixture.nativeElement as HTMLElement).querySelector('input') as HTMLInputElement;
    input.value = '2';
    input.dispatchEvent(new Event('change'));
    fixture.detectChanges();

    expect(cartService.updateItem).toHaveBeenCalledWith(21, { quantity: 2 });
    expect(fixture.componentInstance.cart().total).toBe(9);
  });

  it('restores the previous quantity and displays server errors', () => {
    cartService.updateItem.mockReturnValue(throwError(() => new HttpErrorResponse({
      status: 409,
      error: { message: 'The requested quantity exceeds available stock.' },
    })));
    const input = (fixture.nativeElement as HTMLElement).querySelector('input') as HTMLInputElement;
    input.value = '2';
    input.dispatchEvent(new Event('change'));
    fixture.detectChanges();

    expect(input.value).toBe('1');
    expect((fixture.nativeElement as HTMLElement).textContent)
      .toContain('The requested quantity exceeds available stock.');
  });

  it('removes an item and shows the empty cart state', () => {
    fixture.componentInstance.remove(21);
    fixture.detectChanges();

    expect(cartService.removeItem).toHaveBeenCalledWith(21);
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Your cart is empty');
  });

  it('confirms checkout and opens the returned order', () => {
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(true);
    const router = TestBed.inject(Router);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture.componentInstance.checkout();

    expect(confirm).toHaveBeenCalledOnce();
    expect(orderService.checkout).toHaveBeenCalledOnce();
    expect(navigate).toHaveBeenCalledWith(['/orders', 42]);
    confirm.mockRestore();
  });
});
