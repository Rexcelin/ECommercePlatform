import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Category } from '../../core/models/category';
import { CategoryService } from '../../core/services/category';
import { CategoryList } from './category-list';

describe('CategoryList', () => {
  let fixture: ComponentFixture<CategoryList>;
  let service: { getAll: ReturnType<typeof vi.fn> };
  const categories: Category[] = [{
    categoryId: 7,
    categoryName: 'Books',
    description: 'Printed books',
    isActive: true,
  }];

  beforeEach(async () => {
    service = { getAll: vi.fn().mockReturnValue(of(categories)) };
    await TestBed.configureTestingModule({
      imports: [CategoryList],
      providers: [
        provideRouter([]),
        { provide: CategoryService, useValue: service },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(CategoryList);
    fixture.detectChanges();
  });

  it('creates the component', () => {
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('loads categories on initialization', () => {
    expect(service.getAll).toHaveBeenCalledOnce();
    expect(fixture.componentInstance.categories()).toEqual(categories);
  });

  it('displays category data', () => {
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Books');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Printed books');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Active');
  });

  it('shows an empty state when there are no categories', () => {
    service.getAll.mockReturnValue(of([]));
    fixture.componentInstance.load();
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('No categories yet');
  });

  it('shows an API error', () => {
    service.getAll.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 500 })));
    fixture.componentInstance.load();
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Request failed (500)');
  });
});
