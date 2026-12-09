import { Component, OnInit, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Category } from '../../core/models/category';
import { CategoryService } from '../../core/services/category';
import { getApiErrorMessage } from '../../core/services/api-error';

@Component({
  selector: 'app-category-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './category-list.html',
  styleUrl: './category-list.css',
})
export class CategoryList implements OnInit {
  private readonly categoryService = inject(CategoryService);
  private readonly router = inject(Router);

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
    this.categoryService.getAll().subscribe({
      next: (categories) => {
        this.categories.set(categories);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not load categories.'));
        this.loading.set(false);
      },
    });
  }

  delete(category: Category): void {
    if (!window.confirm(`Delete category "${category.categoryName}"?`)) {
      return;
    }

    this.deletingId.set(category.categoryId);
    this.error.set(null);
    this.success.set(null);
    this.categoryService.delete(category.categoryId).subscribe({
      next: () => {
        this.categories.update((items) =>
          items.filter((item) => item.categoryId !== category.categoryId),
        );
        this.success.set('Category deleted.');
        this.deletingId.set(null);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not delete the category.'));
        this.deletingId.set(null);
      },
    });
  }
}
