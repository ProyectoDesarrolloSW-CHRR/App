import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-right-arrow-icon',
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
        <path d="M5 12h14" />
        <path d="m12 5 7 7-7 7" />
    </svg>
  `,
  styles: ``
})
export class RightArrowIcon {
  @Input() size: number = 16;
  @Input() color: string = '';
  @Input() strokeWidth: number = 2;
}
