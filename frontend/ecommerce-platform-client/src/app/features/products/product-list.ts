import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Category } from '../../core/models/category';
import { Product } from '../../core/models/product';
import { CategoryService } from '../../core/services/category';
import { getApiErrorMessage } from '../../core/services/api-error';
import { ProductService } from '../../core/services/product';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly productService = inject(ProductService);
  private readonly router = inject(Router);

  readonly products = signal<Product[]>([]);
  readonly categories = signal<Category[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);
  readonly deletingId = signal<number | null>(null);

  ngOnInit(): void {
    const message = this.router.getCurrentNavigation()?.extras.state?.['success'];
    if (typeof message === 'string') {
      this.success.set(message);
    }

    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    forkJoin({
      products: this.productService.getAll(),
      categories: this.categoryService.getAll(),
    }).subscribe({
      next: ({ products, categories }) => {
        this.products.set(products);
        this.categories.set(categories);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load products and categories.'));
        this.loading.set(false);
      },
    });
  }

  categoryName(categoryId: number): string {
    return this.categories().find((category) => category.categoryId === categoryId)?.categoryName
      ?? `Unknown category (${categoryId})`;
  }

  delete(product: Product): void {
    if (!window.confirm(`Delete product "${product.productName}"?`)) {
      return;
    }

    this.deletingId.set(product.productId);
    this.error.set(null);
    this.success.set(null);
    this.productService.delete(product.productId).subscribe({
      next: () => {
        this.products.update((items) =>
          items.filter((item) => item.productId !== product.productId),
        );
        this.success.set('Product deleted.');
        this.deletingId.set(null);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not delete the product.'));
        this.deletingId.set(null);
      },
    });
  }
}
