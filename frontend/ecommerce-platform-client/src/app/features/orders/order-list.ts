import { DecimalPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Order } from '../../core/models/order';
import { getApiErrorMessage } from '../../core/services/api-error';
import { OrderService } from '../../core/services/orders';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [DecimalPipe, DatePipe, RouterLink],
  template: `
    <section class="store-page">
      <header class="store-heading">
        <div><p class="eyebrow">Your account</p><h1>Order history</h1></div>
      </header>
      @if (error(); as message) {
        <div class="notice error" role="alert">
          <span>{{ message }}</span>
          <button type="button" class="button secondary" (click)="load()">Try again</button>
        </div>
      }
      @if (loading()) {
        <p class="state" role="status">Loading orders…</p>
      } @else if (orders().length === 0) {
        <div class="state empty">
          <h2>No orders yet</h2>
          <p>Your completed checkouts will appear here.</p>
          <a class="button primary" routerLink="/products">Start shopping</a>
        </div>
      } @else {
        <div class="order-list">
          @for (order of orders(); track order.orderId) {
            <article class="order-card">
              <div>
                <p class="eyebrow">Order #{{ order.orderId }}</p>
                <p>Placed {{ order.createdAtUtc | date:'medium' }}</p>
                <span class="status" [class.inactive]="order.status !== 'Placed'">{{ order.status }}</span>
              </div>
              <strong>{{ order.totalAmount | number:'1.2-2' }}</strong>
              <a class="button secondary" [routerLink]="['/orders', order.orderId]">View details</a>
            </article>
          }
        </div>
      }
    </section>
  `,
})
export class OrderList implements OnInit {
  private readonly ordersApi = inject(OrderService);

  readonly orders = signal<Order[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.ordersApi.getMine().subscribe({
      next: (orders) => {
        this.orders.set(orders);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load your orders.'));
        this.loading.set(false);
      },
    });
  }
}
