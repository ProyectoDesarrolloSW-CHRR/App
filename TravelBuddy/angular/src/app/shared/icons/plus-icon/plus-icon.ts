import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-plus-icon',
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
      <path d="M12 5l0 14" />
      <path d="M5 12l14 0" />
    </svg>
  `,
  styles: ``
})
export class PlusIcon {
  @Input() size: number = 24;
  @Input() stroke: string = "#000";
  @Input() strokeWidth: number = 2;
}
