import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CategoryCreateRequest } from '../../core/models/category';
import { CategoryService } from '../../core/services/category';
import { getApiErrorMessage } from '../../core/services/api-error';

@Component({
  selector: 'app-category-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './category-form.html',
  styleUrl: './category-form.css',
})
export class CategoryForm implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly categoryId = signal<number | null>(null);
  readonly loading = signal(false);
  readonly formReady = signal(false);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = new FormGroup({
    categoryName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(500)],
    }),
    isActive: new FormControl(true, { nonNullable: true }),
  });

  ngOnInit(): void {
    const routeId = this.route.snapshot.paramMap.get('id');
    if (routeId === null) {
      this.formReady.set(true);
      return;
    }

    const id = Number(routeId);
    if (!Number.isInteger(id) || id < 1) {
      this.error.set('The category ID is invalid.');
      return;
    }

    this.categoryId.set(id);
    this.loading.set(true);
    this.categoryService.getById(id).subscribe({
      next: (category) => {
        this.form.patchValue({
          categoryName: category.categoryName,
          description: category.description ?? '',
          isActive: category.isActive,
        });
        this.loading.set(false);
        this.formReady.set(true);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load the category.'));
        this.loading.set(false);
      },
    });
  }

  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || !this.formReady() || this.loading() || this.saving()) {
      return;
    }

    const value = this.form.getRawValue();
    const request: CategoryCreateRequest = {
      categoryName: value.categoryName.trim(),
      description: value.description.trim() || null,
      isActive: value.isActive,
    };

    this.saving.set(true);
    this.error.set(null);
    const id = this.categoryId();
    const operation = id === null
      ? this.categoryService.create(request)
      : this.categoryService.update(id, request);

    operation.subscribe({
      next: () => {
        void this.router.navigate(['/admin/categories'], {
          state: { success: `Category ${id === null ? 'created' : 'updated'}.` },
        });
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not save the category.'));
        this.saving.set(false);
      },
    });
  }
}
