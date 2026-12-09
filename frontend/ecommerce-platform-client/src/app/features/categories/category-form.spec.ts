import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { routes } from '../../app.routes';
import { Category } from '../../core/models/category';
import { CategoryService } from '../../core/services/category';
import { CategoryForm } from './category-form';

describe('CategoryForm', () => {
  let fixture: ComponentFixture<CategoryForm>;
  let service: { create: ReturnType<typeof vi.fn>; getById: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    service = {
      create: vi.fn().mockReturnValue(of({} as Category)),
      getById: vi.fn().mockReturnValue(of({} as Category)),
    };
    await TestBed.configureTestingModule({
      imports: [CategoryForm],
      providers: [
        provideRouter(routes),
        { provide: CategoryService, useValue: service },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(CategoryForm);
    fixture.detectChanges();
  });

  it('creates the form', () => {
    expect(fixture.componentInstance.form).toBeTruthy();
  });

  it('requires a category name and rejects whitespace-only input', () => {
    const control = fixture.componentInstance.form.controls.categoryName;
    expect(control.hasError('required')).toBe(true);
    control.setValue('   ');
    expect(control.hasError('pattern')).toBe(true);
  });

  it('creates a category with trimmed values', () => {
    fixture.componentInstance.form.patchValue({
      categoryName: '  Books  ',
      description: ' Notes ',
    });
    fixture.componentInstance.save();
    expect(service.create).toHaveBeenCalledWith({
      categoryName: 'Books',
      description: 'Notes',
      isActive: true,
    });
  });

  it('does not submit an invalid form', () => {
    fixture.componentInstance.save();
    expect(service.create).not.toHaveBeenCalled();
  });
});
