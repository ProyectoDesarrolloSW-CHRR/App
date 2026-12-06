import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-negative-icon',
  imports: [],
  template: `
    <svg 
      [attr.width]="size" 
      [attr.height]="size" 
      viewBox="0 0 24 24" 
      fill="none" 
      [attr.stroke]="color" 
      [attr.stroke-width]="strokeWidth">
      <path stroke="none" d="M0 0h24v24H0z" fill="none" />
      <path d="M5 12l14 0" />
    </svg>
  `,
  styles: ``
})
export class NegativeIcon {
  @Input() size: number = 18;
  @Input() color: string = '#000';
  @Input() strokeWidth: number = 2;
}
