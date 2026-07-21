import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-logout-icon',
  imports: [],
  template: `
    <svg 
    [attr.width]="size" 
    [attr.height]="size" 
    viewBox="0 0 24 24" 
    fill="none" 
    [attr.stroke]="stroke" 
    [attr.stroke-width]="strokeWidth"
    stroke-linecap="round" 
    stroke-linejoin="round">
      <path stroke="none" d="M0 0h24v24H0z" fill="none" />
      <path d="M14 8v-2a2 2 0 0 0 -2 -2h-7a2 2 0 0 0 -2 2v12a2 2 0 0 0 2 2h7a2 2 0 0 0 2 -2v-2" />
      <path d="M9 12h12l-3 -3" />
      <path d="M18 15l3 -3" />
    </svg>
  `,
  styles: ``
})
export class LogoutIcon {
  @Input() size: number = 24;
  @Input() strokeWidth: number = 2;
  @Input() stroke: string = "#000"
}
