import { Component, EventEmitter, Input, Output } from '@angular/core';
import { PlusIcon } from '../../icons/plus-icon/plus-icon';

@Component({
  selector: 'app-add-button',
  imports: [PlusIcon],
  template: `
    <button 
      [type]="type" 
      class="btn-add" 
      [disabled]="disabled"
      (click)="onClick($event)"
    >
      <app-plus-icon [size]="iconSize" [strokeWidth]="2" stroke="#edf2fa" />
      <span>{{ label }}</span>
    </button>
  `,
  styleUrl: './add-button.scss'
})
export class AddButton {
  @Input() type: 'submit' | 'button' = 'button';
  @Input() label: string = 'New';
  @Input() disabled: boolean = false;
  @Input() iconSize: number = 16;

  @Output() btnClick = new EventEmitter<MouseEvent>();

  onClick(event: MouseEvent) {
    if (!this.disabled) {
      this.btnClick.emit(event);
    }
  }
}
