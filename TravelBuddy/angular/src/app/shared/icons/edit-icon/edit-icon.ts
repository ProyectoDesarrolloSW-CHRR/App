import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-edit-icon',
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
  <path d="M7 7h-1a2 2 0 0 0 -2 2v9a2 2 0 0 0 2 2h9a2 2 0 0 0 2 -2v-1" />
  <path d="M20.385 6.585a2.1 2.1 0 0 0 -2.97 -2.97l-8.415 8.385v3h3l8.385 -8.415z" />
  <path d="M16 5l3 3" />
</svg>
  `,
  styles: ``
})
export class EditIcon {
  @Input() size: number = 32;
  @Input() color: string = '#000000';
  @Input() strokeWidth: number = 1;
}
