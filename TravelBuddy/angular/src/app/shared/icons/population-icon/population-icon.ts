import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-population-icon',
  imports: [],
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
    <path d="M9 7m-4 0a4 4 0 1 0 8 0a4 4 0 1 0 -8 0" />
    <path d="M3 21v-2a4 4 0 0 1 4 -4h4a4 4 0 0 1 4 4v2" />
    <path d="M16 3.13a4 4 0 0 1 0 7.75" />
    <path d="M21 21v-2a4 4 0 0 0 -3 -3.85" />
  </svg>
  `,
  styles: ``
})
export class PopulationIcon {
  @Input() size: number = 16;
  @Input() stroke: string = '#000';
  @Input() strokeWidth: number = 1;
}
