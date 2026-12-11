import { DecimalPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin } from 'rxjs';
import { Category } from '../../core/models/category';
import { Product } from '../../core/models/product';
import { CartService } from '../../core/services/cart';
import { CategoryService } from '../../core/services/category';
import { getApiErrorMessage } from '../../core/services/api-error';
import { ProductService } from '../../core/services/product';
import { AuthService } from '../../core/services/auth';

@Component({
  selector: 'app-catalog',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  template: `
    <section class="store-page">
      <header class="store-heading">
        <div>
          <p class="eyebrow">The collection</p>
          <h1>Shop products</h1>
          <p class="muted">Find something you'll love from our current catalog.</p>
        </div>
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
      <div class="catalog-filters">
        <label for="catalog-search">Search products</label>
        <input id="catalog-search" type="search" [value]="search()" (input)="setSearch($event)" placeholder="Name or description" />
        <label for="catalog-category">Category</label>
        <select id="catalog-category" [value]="categoryFilter()" (change)="setCategory($event)">
          <option value="">All categories</option>
          @for (category of categories(); track category.categoryId) {
            @if (category.isActive) {
              <option [value]="category.categoryId">{{ category.categoryName }}</option>
            }
          }
        </select>
      </div>
      @if (loading()) {
        <p class="state" role="status">Loading products…</p>
      } @else if (filteredProducts().length === 0) {
        <div class="state empty">
          <h2>No matching products</h2>
          <p>Try changing your search or category selection.</p>
        </div>
      } @else {
        <div class="product-grid">
          @for (product of filteredProducts(); track product.productId) {
            <article class="product-card">
              <a class="product-card-link" [routerLink]="['/products', product.productId]">
                <span class="product-art" aria-hidden="true">{{ product.productName.slice(0, 1).toUpperCase() }}</span>
                <span class="product-category">{{ categoryName(product.categoryId) }}</span>
                <h2>{{ product.productName }}</h2>
                <p>{{ product.description || 'A quality product, ready for your next order.' }}</p>
              </a>
              <div class="product-card-footer">
                <strong>{{ product.price | number:'1.2-2' }}</strong>
                <button
                  type="button"
                  class="button primary"
                  [disabled]="addingId() === product.productId || !auth.hasRole('Customer') && auth.isAuthenticated()"
                  (click)="addToCart(product)"
                >{{ addingId() === product.productId ? 'Adding…' : 'Add to cart' }}</button>
              </div>
            </article>
          }
        </div>
      }
    </section>
  `,
})
export class Catalog implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly categoriesApi = inject(CategoryService);
  private readonly cartApi = inject(CartService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  readonly auth = inject(AuthService);

  readonly products = signal<Product[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);
  readonly addingId = signal<number | null>(null);
  readonly search = signal('');
  readonly categoryFilter = signal('');

  ngOnInit(): void {
    this.route.queryParamMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      this.search.set(params.get('q') ?? '');
    });
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    forkJoin({
      products: this.productsApi.getAll(),
      categories: this.categoriesApi.getAll(),
    }).subscribe({
      next: ({ products, categories }) => {
        this.products.set(products.filter((product) => product.isActive));
        this.categories.set(categories);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load the product catalog.'));
        this.loading.set(false);
      },
    });
  }

  filteredProducts(): Product[] {
    const query = this.search().trim().toLocaleLowerCase();
    const categoryId = Number(this.categoryFilter());
    return this.products().filter((product) =>
      (!query || `${product.productName} ${product.description ?? ''}`.toLocaleLowerCase().includes(query))
      && (!this.categoryFilter() || product.categoryId === categoryId),
    );
  }

  categoryName(categoryId: number): string {
    return this.categories().find((category) => category.categoryId === categoryId)?.categoryName
      ?? 'Catalog';
  }

  setSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }

  setCategory(event: Event): void {
    this.categoryFilter.set((event.target as HTMLSelectElement).value);
  }

  addToCart(product: Product): void {
    if (!this.auth.hasRole('Customer')) {
      if (!this.auth.isAuthenticated()) {
        void this.router.navigate(['/login'], { queryParams: { returnUrl: '/products' } });
      } else {
        this.error.set('A customer account is required to add products to a cart.');
      }
      return;
    }

    this.addingId.set(product.productId);
    this.error.set(null);
    this.success.set(null);
    this.cartApi.addItem({ productId: product.productId, quantity: 1 }).subscribe({
      next: () => {
        this.success.set(`${product.productName} added to your cart.`);
        this.addingId.set(null);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not add this product to your cart.'));
        this.addingId.set(null);
      },
    });
  }
}
