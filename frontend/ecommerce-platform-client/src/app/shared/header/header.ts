import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';

import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header implements OnInit {
  @Input() title = 'E-Commerce Store';

  @Output() searchClicked = new EventEmitter<string>();

  searchText = '';

  ngOnInit(): void {
    console.log('Header initialized');
  }

  onSearch(): void {
    const value = this.searchText.trim();

    if (value) {
      this.searchClicked.emit(value);
    }
  }
}
