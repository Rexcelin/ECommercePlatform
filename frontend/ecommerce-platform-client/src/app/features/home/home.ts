
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/services/api';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  private apiService = inject(ApiService);

  welcomeMessage = 'Welcome to ECommercePlatform';

  description = 'Discover quality products at affordable prices.';

  features = ['Quality Products', 'Secure Shopping', 'Easy Ordering'];

  apiStatus = signal('Checking...');
  databaseStatus = signal('Checking...');

  ngOnInit(): void {
    this.apiService.getHealth().subscribe({
      next: (response) => {
        this.apiStatus.set(response.status);
        this.databaseStatus.set(response.database);
      },
      error: (error) => {
        console.error('Health API request failed:', error);

        this.apiStatus.set('Unavailable');
        this.databaseStatus.set('Not Connected');
      },
    });
  }
}
