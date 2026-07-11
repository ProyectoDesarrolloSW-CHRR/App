import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-close-icon',
  imports: [],
  template: `
    <svg 
      [attr.width]="size" 
      [attr.height]="size"
      [attr.fill]="color"
      viewBox="0 0 24 24"
      >
        <path stroke="none" d="M0 0h24v24H0z" fill="none" />
        <path d="M6.707 5.293l5.293 5.292l5.293 -5.292a1 1 0 0 1 1.414 1.414l-5.292 5.293l5.292 5.293a1 1 0 0 1 -1.414 1.414l-5.293 -5.292l-5.293 5.292a1 1 0 1 1 -1.414 -1.414l5.292 -5.293l-5.292 -5.293a1 1 0 0 1 1.414 -1.414" />
    </svg>
  `,
  styles: ``
})
export class CloseIcon {
  @Input() color: string = "#000";
  @Input() size: number = 24;
}
