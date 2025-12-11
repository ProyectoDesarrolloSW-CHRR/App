import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-search-icon',
  standalone: true,
  template: `
    <svg
      xmlns="http://www.w3.org/2000/svg"
      [attr.width]="size"
      [attr.height]="size"
      viewBox="0 0 24 24"
      fill="none"
      [attr.stroke]="stroke"
      [attr.stroke-width]="strokeWidth"
      stroke-linecap="round"
      stroke-linejoin="round"
    >
      <path d="M10 10m-7 0a7 7 0 1 0 14 0a7 7 0 1 0 -14 0" />
      <path d="M21 21l-6 -6" />
    </svg>
  `,
  styles: ``
})
export class SearchIcon {
  @Input() size: number = 16;
  @Input() stroke: string = '#000';
  @Input() strokeWidth: number = 1;
}
