import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';

import { Home } from './home';
import { ApiService } from '../../core/services/api';
import { routes } from '../../app.routes';

describe('Home', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home],

      providers: [
        provideRouter(routes),
        {
          provide: ApiService,
          useValue: {
            getHealth: () =>
              of({
                status: 'Running',
                database: 'Connected',
              }),
          },
        },
      ],
    }).compileComponents();
  });

  it('should create the home component', () => {
    const fixture = TestBed.createComponent(Home);

    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should display the welcome message', () => {
    const fixture = TestBed.createComponent(Home);
    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Welcome to ECommercePlatform');
  });

  it('should display backend API status', () => {
    const fixture = TestBed.createComponent(Home);
    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Running');
  });

  it('should display database connection status', () => {
    const fixture = TestBed.createComponent(Home);
    fixture.detectChanges();

    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Connected');
  });
});
