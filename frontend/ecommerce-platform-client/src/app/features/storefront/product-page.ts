import { DecimalPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { distinctUntilChanged, map } from 'rxjs';
import { Product } from '../../core/models/product';
import { CartService } from '../../core/services/cart';
import { getApiErrorMessage } from '../../core/services/api-error';
import { ProductService } from '../../core/services/product';
import { AuthService } from '../../core/services/auth';

@Component({
  selector: 'app-storefront-product-page',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  template: `
    <section class="store-page">
      <a class="back-link" routerLink="/products">← Back to shop</a>
      @if (loading()) {
        <p class="state" role="status">Loading product…</p>
      } @else if (error(); as message) {
        <p class="notice error" role="alert">{{ message }}</p>
      } @else if (product(); as item) {
        <article class="product-detail">
          <span class="product-art detail-art" aria-hidden="true">{{ item.productName.slice(0, 1).toUpperCase() }}</span>
          <div>
            <p class="eyebrow">Product details</p>
            <h1>{{ item.productName }}</h1>
            <p class="muted">{{ item.description || 'A quality product, ready for your next order.' }}</p>
            <p class="detail-price">{{ item.price | number:'1.2-2' }}</p>
            <p class="muted">Stock availability is checked by the server when adding to your cart.</p>
            @if (success(); as message) {
              <p class="notice success" role="status">{{ message }}</p>
            }
            <button type="button" class="button primary" [disabled]="adding()" (click)="addToCart(item)">
              {{ adding() ? 'Adding…' : 'Add to cart' }}
            </button>
          </div>
        </article>
      }
    </section>
  `,
})
export class StorefrontProductPage implements OnInit {
  private readonly productsApi = inject(ProductService);
  private readonly cartApi = inject(CartService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private readonly auth = inject(AuthService);

  readonly product = signal<Product | null>(null);
  readonly loading = signal(true);
  readonly adding = signal(false);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        map((params) => Number(params.get('id'))),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((id) => this.loadProduct(id));
  }

  private loadProduct(id: number): void {
    this.product.set(null);
    this.error.set(null);
    this.loading.set(true);
    if (!Number.isInteger(id) || id < 1) {
      this.error.set('The product ID is invalid.');
      this.loading.set(false);
      return;
    }

    this.productsApi.getById(id).subscribe({
      next: (product) => {
        if (!product.isActive) {
          this.error.set('This product is not currently available.');
        } else {
          this.product.set(product);
        }
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load the product.'));
        this.loading.set(false);
      },
    });
  }

  addToCart(product: Product): void {
    if (!this.auth.hasRole('Customer')) {
      if (!this.auth.isAuthenticated()) {
        void this.router.navigate(['/login'], { queryParams: { returnUrl: `/products/${product.productId}` } });
      } else {
        this.error.set('A customer account is required to add products to a cart.');
      }
      return;
    }

    this.adding.set(true);
    this.error.set(null);
    this.cartApi.addItem({ productId: product.productId, quantity: 1 }).subscribe({
      next: () => {
        this.success.set('Added to your cart.');
        this.adding.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not add this product to your cart.'));
        this.adding.set(false);
      },
    });
  }
}
