import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Category } from '../../core/models/category';
import { ProductCreateRequest } from '../../core/models/product';
import { CategoryService } from '../../core/services/category';
import { getApiErrorMessage } from '../../core/services/api-error';
import { ProductService } from '../../core/services/product';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css',
})
export class ProductForm implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly productService = inject(ProductService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly categories = signal<Category[]>([]);
  readonly categoryLoading = signal(true);
  readonly categoryError = signal<string | null>(null);
  readonly productId = signal<number | null>(null);
  readonly loading = signal(false);
  readonly formReady = signal(false);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = new FormGroup({
    productName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(150)],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(500)],
    }),
    price: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0.01), Validators.max(9999999999999999.99)],
    }),
    categoryId: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1)],
    }),
    isActive: new FormControl(true, { nonNullable: true }),
  });

  ngOnInit(): void {
    this.loadCategories();

    const routeId = this.route.snapshot.paramMap.get('id');
    if (routeId === null) {
      this.formReady.set(true);
      return;
    }

    const id = Number(routeId);
    if (!Number.isInteger(id) || id < 1) {
      this.error.set('The product ID is invalid.');
      return;
    }

    this.productId.set(id);
    this.loading.set(true);
    this.productService.getById(id).subscribe({
      next: (product) => {
        this.form.patchValue({
          productName: product.productName,
          description: product.description ?? '',
          price: product.price,
          categoryId: product.categoryId,
          isActive: product.isActive,
        });
        this.loading.set(false);
        this.formReady.set(true);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load the product.'));
        this.loading.set(false);
      },
    });
  }

  loadCategories(): void {
    this.categoryLoading.set(true);
    this.categoryError.set(null);
    this.categoryService.getAll().subscribe({
      next: (categories) => {
        this.categories.set(categories);
        this.categoryLoading.set(false);
      },
      error: (error: unknown) => {
        this.categoryError.set(getApiErrorMessage(error, 'Could not load categories.'));
        this.categoryLoading.set(false);
      },
    });
  }

  save(): void {
    this.form.markAllAsTouched();
    if (
      this.form.invalid
      || !this.formReady()
      || this.loading()
      || this.categoryLoading()
      || this.categoryError() !== null
      || this.saving()
    ) {
      return;
    }

    const value = this.form.getRawValue();
    const request: ProductCreateRequest = {
      productName: value.productName.trim(),
      description: value.description.trim() || null,
      price: value.price,
      categoryId: value.categoryId,
      isActive: value.isActive,
    };

    this.saving.set(true);
    this.error.set(null);
    const id = this.productId();
    const operation = id === null
      ? this.productService.create(request)
      : this.productService.update(id, request);

    operation.subscribe({
      next: () => {
        void this.router.navigate(['/admin/products'], {
          state: { success: `Product ${id === null ? 'created' : 'updated'}.` },
        });
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not save the product.'));
        this.saving.set(false);
      },
    });
  }
}
