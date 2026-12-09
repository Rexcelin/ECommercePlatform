import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Category } from '../../core/models/category';
import { Product } from '../../core/models/product';
import { CategoryService } from '../../core/services/category';
import { getApiErrorMessage } from '../../core/services/api-error';
import { ProductService } from '../../core/services/product';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [DecimalPipe, RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css',
})
export class ProductDetails implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly productService = inject(ProductService);
  private readonly route = inject(ActivatedRoute);

  readonly product = signal<Product | null>(null);
  readonly categories = signal<Category[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!Number.isInteger(id) || id < 1) {
      this.error.set('The product ID is invalid.');
      this.loading.set(false);
      return;
    }

    forkJoin({
      product: this.productService.getById(id),
      categories: this.categoryService.getAll(),
    }).subscribe({
      next: ({ product, categories }) => {
        this.product.set(product);
        this.categories.set(categories);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load the product.'));
        this.loading.set(false);
      },
    });
  }

  categoryName(categoryId: number): string {
    return this.categories().find((category) => category.categoryId === categoryId)?.categoryName
      ?? `Unknown category (${categoryId})`;
  }
}
