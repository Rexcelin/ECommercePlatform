import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { BehaviorSubject, of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Product } from '../../core/models/product';
import { AuthService } from '../../core/services/auth';
import { CartService } from '../../core/services/cart';
import { ProductService } from '../../core/services/product';
import { StorefrontProductPage } from './product-page';

describe('StorefrontProductPage', () => {
  let fixture: ComponentFixture<StorefrontProductPage>;
  const params = new BehaviorSubject(convertToParamMap({ id: '15' }));
  const getById = vi.fn((productId: number) => of({
    productId,
    productName: productId === 15 ? 'Notebook' : 'Pen',
    description: null,
    price: 4.5,
    categoryId: 7,
    isActive: true,
  } satisfies Product));

  beforeEach(async () => {
    getById.mockClear();
    params.next(convertToParamMap({ id: '15' }));
    await TestBed.configureTestingModule({
      imports: [StorefrontProductPage],
      providers: [
        provideRouter([]),
        { provide: ActivatedRoute, useValue: { paramMap: params.asObservable() } },
        { provide: ProductService, useValue: { getById } },
        { provide: CartService, useValue: { addItem: vi.fn() } },
        {
          provide: AuthService,
          useValue: { hasRole: vi.fn(() => false), isAuthenticated: vi.fn(() => false) },
        },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(StorefrontProductPage);
    fixture.detectChanges();
  });

  it('reloads details when the route product ID changes', () => {
    expect(getById).toHaveBeenNthCalledWith(1, 15);
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Notebook');

    params.next(convertToParamMap({ id: '16' }));
    fixture.detectChanges();

    expect(getById).toHaveBeenNthCalledWith(2, 16);
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Pen');
  });
});
