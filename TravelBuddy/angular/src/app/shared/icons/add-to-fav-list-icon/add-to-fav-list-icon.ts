import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-add-to-fav-list-icon',
  imports: [],
  template: `
    <svg
      xmlns="http://www.w3.org/2000/svg"
      [attr.width]="size"
      [attr.height]="size"
      viewBox="0 0 24 24"
      [attr.stroke]="color"
      [attr.stroke-width]="strokeWidth"
      [attr.fill]="fill"
    >
      <path d="M14 2a5 5 0 0 1 5 5v14a1 1 0 0 1 -1.555 .832l-5.445 -3.63l-5.444 3.63a1 1 0 0 1 -1.55 -.72l-.006 -.112v-14a5 5 0 0 1 5 -5h4z" />
    </svg>
  `,
  styles: ``
})
export class AddToFavListIcon {
  @Input() size: number = 16
  @Input() color: string = '#000'
  @Input() strokeWidth: number = 1
  @Input() fill: string = '#fff'
}
