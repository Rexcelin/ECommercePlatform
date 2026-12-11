import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { CategoryService } from '../../core/services/category';
import { getApiErrorMessage } from '../../core/services/api-error';
import { OrderService } from '../../core/services/orders';
import { ProductService } from '../../core/services/product';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section class="store-page">
      <header class="store-heading">
        <div><p class="eyebrow">Administration</p><h1>Dashboard</h1><p class="muted">Manage the catalog and review customer orders.</p></div>
      </header>
      @if (error(); as message) {
        <div class="notice error" role="alert">
          <span>{{ message }}</span>
          <button type="button" class="button secondary" (click)="load()">Try again</button>
        </div>
      }
      @if (loading()) {
        <p class="state" role="status">Loading dashboard…</p>
      } @else if (counts(); as summary) {
        <div class="dashboard-grid">
          <a class="dashboard-card" routerLink="/admin/products"><span>Products</span><strong>{{ summary.products }}</strong><small>Manage the catalog</small></a>
          <a class="dashboard-card" routerLink="/admin/categories"><span>Categories</span><strong>{{ summary.categories }}</strong><small>Organize products</small></a>
          <a class="dashboard-card" routerLink="/admin/orders"><span>Orders</span><strong>{{ summary.orders }}</strong><small>Review and manage orders</small></a>
        </div>
        <div class="admin-shortcuts">
          <a class="button primary" routerLink="/admin/products/add">Add product</a>
          <a class="button secondary" routerLink="/admin/categories/add">Add category</a>
          <a class="button secondary" routerLink="/admin/orders">View orders</a>
        </div>
      }
    </section>
  `,
})
export class AdminDashboard implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly categoriesApi = inject(CategoryService);
  private readonly ordersApi = inject(OrderService);

  readonly counts = signal<{ products: number; categories: number; orders: number } | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    forkJoin({
      products: this.productsApi.getAll(),
      categories: this.categoriesApi.getAll(),
      orders: this.ordersApi.getAll(),
    }).subscribe({
      next: ({ products, categories, orders }) => {
        this.counts.set({
          products: products.length,
          categories: categories.length,
          orders: orders.length,
        });
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load dashboard data.'));
        this.loading.set(false);
      },
    });
  }
}
