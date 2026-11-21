import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClearIcon } from 'src/app/shared/icons/clear-icon/clear-icon';

@Component({
  selector: 'app-clear-button',
  standalone: true,
  imports: [CommonModule, ClearIcon],
  template: `
    <button 
      [type]="type" 
      class="btn-clear" 
      [disabled]="disabled"
      (click)="onClick($event)"
    >
      <app-clear-icon [size]="iconSize" color="#475569" [strokeWidth]="2"></app-clear-icon>
      <span>{{ label }}</span>
    </button>
  `,
  styleUrl: './clear-button.scss'
})
export class ClearButton {
  @Input() label: string = 'Clear';
  @Input() type: 'button' | 'submit' = 'button';
  @Input() disabled: boolean = false;
  @Input() iconSize: number = 18;

  @Output() btnClick = new EventEmitter<MouseEvent>();

  onClick(event: MouseEvent) {
    if (!this.disabled) {
      this.btnClick.emit(event);
    }
  }
}
