import { Component, inject } from '@angular/core';

import { Router, RouterOutlet } from '@angular/router';

import { Header } from './shared/header/header';

import { Navbar } from './shared/navbar/navbar';

@Component({
  selector: 'app-root',
  standalone: true,

  imports: [RouterOutlet, Header, Navbar],

  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  private readonly router = inject(Router);
  appTitle = 'ECommercePlatform';

  onSearch(searchText: string): void {
    void this.router.navigate(['/products'], {
      queryParams: searchText ? { q: searchText } : {},
    });
  }
}
