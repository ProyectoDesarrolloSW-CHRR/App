import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-exclamation-icon',
  imports: [],
  template: `
    <svg 
      [attr.width]="size" 
      [attr.height]="size" 
      viewBox="0 0 24 24" 
      fill="none" 
      [attr.stroke]="color" 
      [attr.stroke-width]="strokeWidth" 
      stroke-linecap="round" 
      stroke-linejoin="round">
      <path stroke="none" d="M0 0h24v24H0z" fill="none" />
      <path d="M12 19v.01" />
      <path d="M12 15v-10" />
    </svg>
  `,
  styles: ``
})
export class ExclamationIcon {
  @Input() size: number = 24;
  @Input() color: string = '#000';
  @Input() strokeWidth: number = 2;
}
