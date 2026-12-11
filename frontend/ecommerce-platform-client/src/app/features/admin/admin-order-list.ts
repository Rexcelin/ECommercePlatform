import { DecimalPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Order } from '../../core/models/order';
import { getApiErrorMessage } from '../../core/services/api-error';
import { OrderService } from '../../core/services/orders';

@Component({
  selector: 'app-admin-order-list',
  standalone: true,
  imports: [DecimalPipe, DatePipe, RouterLink],
  template: `
    <section class="store-page">
      <header class="store-heading">
        <div><p class="eyebrow">Administration</p><h1>Orders</h1><p class="muted">Review customer orders and their current status.</p></div>
      </header>
      @if (error(); as message) {
        <div class="notice error" role="alert">
          <span>{{ message }}</span>
          <button type="button" class="button secondary" (click)="load()">Try again</button>
        </div>
      }
      @if (success(); as message) {
        <p class="notice success" role="status">{{ message }}</p>
      }
      @if (loading()) {
        <p class="state" role="status">Loading orders…</p>
      } @else if (orders().length === 0) {
        <div class="state empty"><h2>No orders found</h2><p>Customer orders will appear here after checkout.</p></div>
      } @else {
        <div class="table-wrap">
          <table>
            <thead><tr><th>Order</th><th>Customer ID</th><th>Date</th><th>Status</th><th>Total</th><th></th></tr></thead>
            <tbody>
              @for (order of orders(); track order.orderId) {
                <tr>
                  <td>#{{ order.orderId }}</td>
                  <td>{{ order.userId }}</td>
                  <td>{{ order.createdAtUtc | date:'medium' }}</td>
                  <td><span class="status" [class.inactive]="order.status !== 'Placed'">{{ order.status }}</span></td>
                  <td>{{ order.totalAmount | number:'1.2-2' }}</td>
                  <td class="actions">
                    <a class="button secondary" [routerLink]="['/admin/orders', order.orderId]">Details</a>
                    @if (order.status === 'Placed') {
                      <button class="button danger" type="button" [disabled]="cancellingId() !== null" (click)="cancel(order)">
                        {{ cancellingId() === order.orderId ? 'Cancelling…' : 'Cancel' }}
                      </button>
                    }
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    </section>
  `,
})
export class AdminOrderList implements OnInit {
  private readonly ordersApi = inject(OrderService);

  readonly orders = signal<Order[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);
  readonly cancellingId = signal<number | null>(null);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.ordersApi.getAll().subscribe({
      next: (orders) => {
        this.orders.set(orders);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load orders.'));
        this.loading.set(false);
      },
    });
  }

  cancel(order: Order): void {
    if (!window.confirm(`Cancel order #${order.orderId}?`)) {
      return;
    }

    this.cancellingId.set(order.orderId);
    this.error.set(null);
    this.success.set(null);
    this.ordersApi.cancel(order.orderId).subscribe({
      next: (updated) => {
        this.orders.update((orders) => orders.map((item) =>
          item.orderId === updated.orderId ? updated : item,
        ));
        this.success.set(`Order #${updated.orderId} cancelled.`);
        this.cancellingId.set(null);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not cancel this order.'));
        this.cancellingId.set(null);
      },
    });
  }
}
