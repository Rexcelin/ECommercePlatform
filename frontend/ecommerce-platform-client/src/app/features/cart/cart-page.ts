import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Cart } from '../../core/models/cart';
import { CartService } from '../../core/services/cart';
import { getApiErrorMessage } from '../../core/services/api-error';
import { OrderService } from '../../core/services/orders';

@Component({
  selector: 'app-cart-page',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  template: `
    <section class="store-page">
      <header class="store-heading">
        <div>
          <p class="eyebrow">Your selection</p>
          <h1>Shopping cart</h1>
        </div>
      </header>
      @if (error(); as message) {
        <div class="notice error" role="alert">
          <span>{{ message }}</span>
          <button type="button" class="button secondary" (click)="load()">Try again</button>
        </div>
      }
      @if (loading()) {
        <p class="state" role="status">Loading your cart…</p>
      } @else if (cart().items.length === 0) {
        <div class="state empty">
          <h2>Your cart is empty</h2>
          <p>Browse the catalog and add something you like.</p>
          <a class="button primary" routerLink="/products">Browse products</a>
        </div>
      } @else {
        <div class="cart-layout">
          <div class="cart-items">
            @for (item of cart().items; track item.productId) {
              <article class="cart-row">
                <div>
                  <a [routerLink]="['/products', item.productId]"><h2>{{ item.productName }}</h2></a>
                  <p>{{ item.unitPrice | number:'1.2-2' }} each · {{ item.lineTotal | number:'1.2-2' }} total</p>
                  <p class="stock-note" [class.error-text]="!item.isAvailable">
                    {{ item.isAvailable ? item.availableStock + ' available' : 'Availability changed. Adjust quantity to continue.' }}
                  </p>
                </div>
                <label class="quantity-control">
                  Quantity
                  <input
                    type="number"
                    min="1"
                    [max]="item.availableStock"
                    [value]="item.quantity"
                    [disabled]="busyProduct() !== null"
                    (change)="updateQuantity(item.productId, $event)"
                  />
                </label>
                <button class="button danger" type="button" [disabled]="busyProduct() !== null" (click)="remove(item.productId)">
                  {{ busyProduct() === item.productId ? 'Updating…' : 'Remove' }}
                </button>
              </article>
            }
          </div>
          <aside class="cart-summary">
            <h2>Order summary</h2>
            <p><span>Subtotal</span><strong>{{ cart().total | number:'1.2-2' }}</strong></p>
            <p class="muted">Shipping and taxes, if applicable, are calculated by your store.</p>
            <button
              type="button"
              class="button primary"
              [disabled]="checkingOut() || busyProduct() !== null || !canCheckout()"
              (click)="checkout()"
            >
              {{ checkingOut() ? 'Placing order…' : 'Place order' }}
            </button>
            @if (!canCheckout()) {
              <p class="field-error">Resolve unavailable items before placing your order.</p>
            }
          </aside>
        </div>
      }
    </section>
  `,
})
export class CartPage implements OnInit {
  private readonly cartApi = inject(CartService);
  private readonly ordersApi = inject(OrderService);
  private readonly router = inject(Router);

  readonly cart = signal<Cart>({ cartId: null, items: [], total: 0 });
  readonly loading = signal(true);
  readonly busyProduct = signal<number | null>(null);
  readonly checkingOut = signal(false);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  canCheckout(): boolean {
    return this.cart().items.length > 0 && this.cart().items.every((item) => item.isAvailable);
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.cartApi.getCart().subscribe({
      next: (cart) => {
        this.cart.set(cart);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load your cart.'));
        this.loading.set(false);
      },
    });
  }

  updateQuantity(productId: number, event: Event): void {
    const quantity = Number((event.target as HTMLInputElement).value);
    const item = this.cart().items.find((candidate) => candidate.productId === productId);
    if (!item || !Number.isInteger(quantity) || quantity < 1 || quantity > item.availableStock) {
      this.error.set(`Enter a quantity from 1 to ${item?.availableStock ?? 0}.`);
      (event.target as HTMLInputElement).value = String(item?.quantity ?? 1);
      return;
    }

    this.busyProduct.set(productId);
    this.error.set(null);
    this.cartApi.updateItem(productId, { quantity }).subscribe({
      next: (cart) => {
        this.cart.set(cart);
        this.busyProduct.set(null);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not update the cart item.'));
        (event.target as HTMLInputElement).value = String(item.quantity);
        this.busyProduct.set(null);
      },
    });
  }

  remove(productId: number): void {
    this.busyProduct.set(productId);
    this.error.set(null);
    this.cartApi.removeItem(productId).subscribe({
      next: (cart) => {
        this.cart.set(cart);
        this.busyProduct.set(null);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not remove the cart item.'));
        this.busyProduct.set(null);
      },
    });
  }

  checkout(): void {
    if (!this.canCheckout() || this.checkingOut() || this.busyProduct() !== null) {
      return;
    }
    if (!window.confirm('Place this order now?')) {
      return;
    }

    this.checkingOut.set(true);
    this.error.set(null);
    this.ordersApi.checkout().subscribe({
      next: (order) => {
        void this.router.navigate(['/orders', order.orderId]);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not place your order.'));
        this.checkingOut.set(false);
      },
    });
  }
}
