import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Category } from '../../core/models/category';
import { Product } from '../../core/models/product';
import { CategoryService } from '../../core/services/category';
import { ProductService } from '../../core/services/product';
import { ProductList } from './product-list';

describe('ProductList', () => {
  let fixture: ComponentFixture<ProductList>;
  let categoryService: { getAll: ReturnType<typeof vi.fn> };
  let productService: { getAll: ReturnType<typeof vi.fn> };
  const categories: Category[] = [{
    categoryId: 7,
    categoryName: 'Books',
    description: null,
    isActive: true,
  }];
  const products: Product[] = [{
    productId: 15,
    productName: 'Notebook',
    description: 'Lined notebook',
    price: 4.5,
    categoryId: 7,
    isActive: true,
  }];

  beforeEach(async () => {
    categoryService = { getAll: vi.fn().mockReturnValue(of(categories)) };
    productService = { getAll: vi.fn().mockReturnValue(of(products)) };
    await TestBed.configureTestingModule({
      imports: [ProductList],
      providers: [
        provideRouter([]),
        { provide: CategoryService, useValue: categoryService },
        { provide: ProductService, useValue: productService },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(ProductList);
    fixture.detectChanges();
  });

  it('creates the component', () => {
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('loads products and categories', () => {
    expect(productService.getAll).toHaveBeenCalledOnce();
    expect(categoryService.getAll).toHaveBeenCalledOnce();
    expect(fixture.componentInstance.products()).toEqual(products);
  });

  it('displays product data and the category name', () => {
    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Notebook');
    expect(text).toContain('Lined notebook');
    expect(text).toContain('4.50');
    expect(text).toContain('Books');
  });

  it('shows an empty state when there are no products', () => {
    productService.getAll.mockReturnValue(of([]));
    fixture.componentInstance.load();
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('No products yet');
  });

  it('shows an API error', () => {
    productService.getAll.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 500 })));
    fixture.componentInstance.load();
    fixture.detectChanges();
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Request failed (500)');
  });
});
