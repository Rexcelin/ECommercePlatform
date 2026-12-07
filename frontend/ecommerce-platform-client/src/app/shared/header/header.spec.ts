import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Header } from './header';
import { vi } from 'vitest';

describe('Header Component', () => {
  let component: Header;
  let fixture: ComponentFixture<Header>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Header],
    }).compileComponents();

    fixture = TestBed.createComponent(Header);

    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the header', () => {
    expect(component).toBeTruthy();
  });

  it('should display the title', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.querySelector('h2')?.textContent).toContain('E-Commerce Store');
  });

  it('should emit search text', () => {
    const spy = vi.fn();

    component.searchClicked.subscribe(spy);

    component.searchText = 'Laptop';

    component.onSearch();

    expect(spy).toHaveBeenCalledWith('Laptop');
  });

  it('should not emit empty search text', () => {
    const spy = vi.fn();

    component.searchClicked.subscribe(spy);

    component.searchText = '   ';

    component.onSearch();

    expect(spy).not.toHaveBeenCalled();
  });
});
