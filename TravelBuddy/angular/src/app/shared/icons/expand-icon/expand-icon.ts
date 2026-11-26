import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-expand-icon',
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
      <path d="M16 4l4 0l0 4" />
      <path d="M14 10l6 -6" />
      <path d="M8 20l-4 0l0 -4" />
      <path d="M4 20l6 -6" />
    </svg>
  `,
  styles: []
})
export class ExpandIcon {
  @Input() size: number = 18;
  @Input() color: string = '#000';
  @Input() strokeWidth: number = 2;
}
