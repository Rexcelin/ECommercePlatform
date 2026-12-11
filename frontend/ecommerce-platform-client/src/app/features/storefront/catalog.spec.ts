import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Category } from '../../core/models/category';
import { Product } from '../../core/models/product';
import { AuthService } from '../../core/services/auth';
import { CartService } from '../../core/services/cart';
import { CategoryService } from '../../core/services/category';
import { ProductService } from '../../core/services/product';
import { Catalog } from './catalog';

describe('Catalog', () => {
  let fixture: ComponentFixture<Catalog>;
  const categories: Category[] = [
    { categoryId: 7, categoryName: 'Books', description: null, isActive: true },
    { categoryId: 8, categoryName: 'Archived', description: null, isActive: false },
  ];
  const products: Product[] = [
    {
      productId: 15,
      productName: 'Notebook',
      description: 'Lined pages',
      price: 4.5,
      categoryId: 7,
      isActive: true,
    },
    {
      productId: 16,
      productName: 'Pen',
      description: null,
      price: 2,
      categoryId: 8,
      isActive: true,
    },
    {
      productId: 17,
      productName: 'Hidden item',
      description: null,
      price: 1,
      categoryId: 7,
      isActive: false,
    },
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Catalog],
      providers: [
        provideRouter([]),
        { provide: ProductService, useValue: { getAll: vi.fn(() => of(products)) } },
        { provide: CategoryService, useValue: { getAll: vi.fn(() => of(categories)) } },
        { provide: CartService, useValue: { addItem: vi.fn() } },
        {
          provide: AuthService,
          useValue: { hasRole: vi.fn(() => false), isAuthenticated: vi.fn(() => false) },
        },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(Catalog);
    fixture.detectChanges();
  });

  it('loads active products and filters by category and search text', () => {
    const component = fixture.componentInstance;
    expect(component.products().map((product) => product.productId)).toEqual([15, 16]);

    component.categoryFilter.set('7');
    expect(component.filteredProducts().map((product) => product.productName)).toEqual(['Notebook']);

    component.search.set('lined');
    expect(component.filteredProducts().map((product) => product.productName)).toEqual(['Notebook']);

    component.search.set('missing');
    expect(component.filteredProducts()).toEqual([]);
  });

  it('only offers active categories as filter options', () => {
    const optionLabels = Array.from(
      (fixture.nativeElement as HTMLElement).querySelectorAll('#catalog-category option'),
    ).map((option) => option.textContent?.trim());
    expect(optionLabels).toEqual(['All categories', 'Books']);
  });
});
