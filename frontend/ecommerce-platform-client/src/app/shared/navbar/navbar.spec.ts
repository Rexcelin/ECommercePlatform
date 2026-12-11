import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { Navbar } from './navbar';

describe('Navbar Component', () => {
  let component: Navbar;
  let fixture: ComponentFixture<Navbar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Navbar],

      providers: [provideRouter([]), provideHttpClient()],
    }).compileComponents();

    fixture = TestBed.createComponent(Navbar);

    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create navbar', () => {
    expect(component).toBeTruthy();
  });

  it('should display navigation links', () => {
    const element: HTMLElement = fixture.nativeElement;

    const links = element.querySelectorAll('a');

    expect(links.length).toBe(4);
    expect(element.querySelector('a[routerLink="/products"]')).toBeTruthy();
    expect(element.querySelector('a[routerLink="/login"]')).toBeTruthy();
  });
});
