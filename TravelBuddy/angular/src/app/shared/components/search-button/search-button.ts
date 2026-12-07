import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SearchIcon } from 'src/app/shared/icons/search-icon/search-icon';

@Component({
  selector: 'app-search-button',
  standalone: true,
  imports: [CommonModule, SearchIcon],
  template: `
    <button 
      [type]="type" 
      class="btn-search" 
      [disabled]="disabled"
      (click)="onClick($event)"
    >
      <app-search-icon [size]="iconSize" stroke="#ffffff" [strokeWidth]="2"></app-search-icon>
      <span>{{ label }}</span>
    </button>
  `,
  styleUrl: './search-button.scss'
})
export class SearchButton {
  @Input() label: string = 'Search';
  @Input() type: 'button' | 'submit' = 'submit';
  @Input() disabled: boolean = false;
  @Input() iconSize: number = 18;

  @Output() btnClick = new EventEmitter<MouseEvent>();

  onClick(event: MouseEvent) {
    if (!this.disabled) {
      this.btnClick.emit(event);
    }
  }
}
