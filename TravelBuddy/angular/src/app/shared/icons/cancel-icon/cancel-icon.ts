import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-cancel-icon',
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
    stroke-linejoin="round"
  >
    <path stroke="none" d="M0 0h24v24H0z" fill="none" />
    <path d="M3 12a9 9 0 1 0 18 0a9 9 0 1 0 -18 0" />
    <path d="M18.364 5.636l-12.728 12.728" />
  </svg>
  `,
  styles: ``
})
export class CancelIcon {
  @Input() size: number = 24;
  @Input() color: string = "#000";
  @Input() strokeWidth: number = 2;
}
