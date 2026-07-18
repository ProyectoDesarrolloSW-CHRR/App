import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-profile-icon',
  imports: [],
  template: `
    <svg
        [attr.width]="size"
        [attr.height]="size" 
        viewBox="0 0 24 24" 
        [attr.fill]="color">
      <path stroke="none" d="M0 0h24v24H0z" fill="none" />
      <path d="M12 2a5 5 0 1 1 -5 5l.005 -.217a5 5 0 0 1 4.995 -4.783z" />
      <path d="M14 14a5 5 0 0 1 5 5v1a2 2 0 0 1 -2 2h-10a2 2 0 0 1 -2 -2v-1a5 5 0 0 1 5 -5h4z" />
    </svg>
  `,
  styles: ``
})
export class ProfileIcon {
  @Input() size: number = 24;
  @Input() strokeWidth: number = 2;
  @Input() color: string = "#fff"
}
