import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { distinctUntilChanged, map } from 'rxjs';
import { Order } from '../../core/models/order';
import { getApiErrorMessage } from '../../core/services/api-error';
import { OrderService } from '../../core/services/orders';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [DatePipe, DecimalPipe, RouterLink],
  template: `
    <section class="store-page">
      <a class="back-link" [routerLink]="isAdmin ? '/admin/orders' : '/orders'">← Back to orders</a>
      @if (loading()) {
        <p class="state" role="status">Loading order…</p>
      } @else if (error(); as message) {
        <p class="notice error" role="alert">{{ message }}</p>
      } @else if (order(); as current) {
        <header class="store-heading order-heading">
          <div>
            <p class="eyebrow">Order #{{ current.orderId }}</p>
            <h1>Order details</h1>
            <p class="muted">Placed {{ current.createdAtUtc | date:'medium' }}</p>
          </div>
          <span class="status" [class.inactive]="current.status !== 'Placed'">{{ current.status }}</span>
        </header>
        @if (success(); as message) {
          <p class="notice success" role="status">{{ message }}</p>
        }
        <div class="table-wrap">
          <table>
            <thead><tr><th>Product</th><th>Quantity</th><th>Unit price</th><th>Line total</th></tr></thead>
            <tbody>
              @for (item of current.items; track item.productId) {
                <tr>
                  <td>{{ item.productName }}</td>
                  <td>{{ item.quantity }}</td>
                  <td>{{ item.unitPrice | number:'1.2-2' }}</td>
                  <td>{{ item.lineTotal | number:'1.2-2' }}</td>
                </tr>
              }
            </tbody>
            <tfoot><tr><th colspan="3">Total</th><th>{{ current.totalAmount | number:'1.2-2' }}</th></tr></tfoot>
          </table>
        </div>
        @if (current.cancelledAtUtc) {
          <p class="muted">Cancelled {{ current.cancelledAtUtc | date:'medium' }}</p>
        }
        @if (current.status === 'Placed') {
          <button type="button" class="button danger cancel-order" [disabled]="cancelling()" (click)="cancel(current)">
            {{ cancelling() ? 'Cancelling…' : 'Cancel order' }}
          </button>
        }
      }
    </section>
  `,
})
export class OrderDetails implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly ordersApi = inject(OrderService);
  private readonly destroyRef = inject(DestroyRef);

  readonly isAdmin = this.route.snapshot.data['admin'] === true;
  readonly order = signal<Order | null>(null);
  readonly loading = signal(true);
  readonly cancelling = signal(false);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        map((params) => Number(params.get('id'))),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((id) => this.loadOrder(id));
  }

  private loadOrder(id: number): void {
    this.order.set(null);
    this.error.set(null);
    this.success.set(null);
    this.loading.set(true);
    if (!Number.isInteger(id) || id < 1) {
      this.error.set('The order ID is invalid.');
      this.loading.set(false);
      return;
    }

    const request = this.isAdmin ? this.ordersApi.getById(id) : this.ordersApi.getMineById(id);
    request.subscribe({
      next: (order) => {
        this.order.set(order);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load this order.'));
        this.loading.set(false);
      },
    });
  }

  cancel(order: Order): void {
    if (!window.confirm(`Cancel order #${order.orderId}?`)) {
      return;
    }

    this.cancelling.set(true);
    this.error.set(null);
    const request = this.isAdmin
      ? this.ordersApi.cancel(order.orderId)
      : this.ordersApi.cancelMine(order.orderId);
    request.subscribe({
      next: (updated) => {
        this.order.set(updated);
        this.success.set('Order cancelled.');
        this.cancelling.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not cancel this order.'));
        this.cancelling.set(false);
      },
    });
  }
}
