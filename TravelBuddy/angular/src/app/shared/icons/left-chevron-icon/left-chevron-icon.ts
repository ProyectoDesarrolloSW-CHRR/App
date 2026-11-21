import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-left-chevron-icon',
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
      aria-hidden="true"
    >
      <path d="m15 18-6-6 6-6" />
    </svg>
  `,
  styles: ``
})
export class LeftChevronIcon {
  @Input() size: number = 16;
  @Input() color: string = 'currentColor';
  @Input() strokeWidth: number = 2;
}
