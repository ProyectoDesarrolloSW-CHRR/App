import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-right-chevron-icon',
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
      <path d="m9 18 6-6-6-6" />
    </svg>
  `,
  styles: ``
})
export class RightChevronIcon {
  @Input() size: number = 16;
  @Input() color: string = 'currentColor';
  @Input() strokeWidth: number = 2;
}
