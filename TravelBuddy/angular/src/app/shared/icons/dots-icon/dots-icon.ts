import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-dots-icon',
  imports: [],
  template: `
    <svg 
      [attr.width]="size" 
      [attr.height]="size" 
      viewBox="0 0 24 24" 
      [attr.fill]="color" 
    >
      <path stroke="none" d="M0 0h24v24H0z" fill="none" />
      <path d="M7 12a2 2 0 1 1 -4 0q 0 -.053 .005 -.102a1.996 1.996 0 0 1 1.995 -1.898a2 2 0 0 1 2 2" />
      <path d="M14 12a2 2 0 1 1 -4 0q 0 -.053 .005 -.102a1.996 1.996 0 0 1 1.995 -1.898a2 2 0 0 1 2 2" />
      <path d="M21 12a2 2 0 1 1 -4 0q 0 -.053 .005 -.102a1.996 1.996 0 0 1 1.995 -1.898a2 2 0 0 1 2 2" />
    </svg>
  `,
  styles: ``
})
export class DotsIcon {
  @Input() size: number = 24;
  @Input() color: string = "'#000'"
}
