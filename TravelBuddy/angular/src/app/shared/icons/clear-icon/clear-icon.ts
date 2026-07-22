import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-clear-icon',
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
    stroke-linejoin="round" class="icon icon-tabler icons-tabler-outline icon-tabler-eraser">
      <path stroke="none" d="M0 0h24v24H0z" fill="none" />
      <path d="M19 20h-10.5l-4.21 -4.3a1 1 0 0 1 0 -1.41l10 -10a1 1 0 0 1 1.41 0l5 5a1 1 0 0 1 0 1.41l-9.2 9.3" />
      <path d="M18 13.3l-6.3 -6.3" />
    </svg>`,
  styles: ``
})
export class ClearIcon {
  @Input() size: number = 24;
  @Input() color: string = "#fff";
  @Input() strokeWidth: number = 1;
}
