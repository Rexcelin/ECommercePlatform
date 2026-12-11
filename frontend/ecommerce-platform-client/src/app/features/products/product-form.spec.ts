import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { routes } from '../../app.routes';
import { Category } from '../../core/models/category';
import { Product } from '../../core/models/product';
import { CategoryService } from '../../core/services/category';
import { ProductService } from '../../core/services/product';
import { ProductForm } from './product-form';

describe('ProductForm', () => {
  let fixture: ComponentFixture<ProductForm>;
  let categoryService: { getAll: ReturnType<typeof vi.fn> };
  let productService: { create: ReturnType<typeof vi.fn>; getById: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    const categories: Category[] = [{
      categoryId: 7,
      categoryName: 'Books',
      description: null,
      isActive: true,
    }];
    categoryService = { getAll: vi.fn().mockReturnValue(of(categories)) };
    productService = {
      create: vi.fn().mockReturnValue(of({} as Product)),
      getById: vi.fn().mockReturnValue(of({} as Product)),
    };
    await TestBed.configureTestingModule({
      imports: [ProductForm],
      providers: [
        provideRouter(routes),
        { provide: CategoryService, useValue: categoryService },
        { provide: ProductService, useValue: productService },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(ProductForm);
    fixture.detectChanges();
  });

  it('requires a product name and rejects whitespace-only input', () => {
    const control = fixture.componentInstance.form.controls.productName;
    expect(control.hasError('required')).toBe(true);
    control.setValue('   ');
    expect(control.hasError('pattern')).toBe(true);
  });

  it('requires a price greater than zero', () => {
    const control = fixture.componentInstance.form.controls.price;
    control.setValue(0);
    expect(control.hasError('min')).toBe(true);
    control.setValue(0.01);
    expect(control.valid).toBe(true);
  });

  it('rejects a price above the backend-supported maximum', () => {
    const control = fixture.componentInstance.form.controls.price;
    control.setValue(100000000000000000);
    expect(control.hasError('max')).toBe(true);
  });

  it('requires a category selection', () => {
    const control = fixture.componentInstance.form.controls.categoryId;
    expect(control.hasError('min')).toBe(true);
    control.setValue(7);
    expect(control.valid).toBe(true);
  });

  it('creates a product with its selected category', () => {
    fixture.componentInstance.form.patchValue({
      productName: '  Notebook ',
      description: '',
      price: 4.5,
      categoryId: 7,
    });
    fixture.componentInstance.save();
    expect(productService.create).toHaveBeenCalledWith({
      productName: 'Notebook',
      description: null,
      price: 4.5,
      categoryId: 7,
      isActive: true,
    });
  });
});
