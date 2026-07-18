import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-nav-menu-icon',
  imports: [],
  template: `
    <svg
        [attr.width]="size"
        [attr.height]="size"
        viewBox="0 0 30 30"
        [attr.fill]="color">
        <path
            d="M3 7a1 1 0 1 0 0 2h24a1 1 0 1 0 0-2zm0 7a1 1 0 1 0 0 2h24a1 1 0 1 0 0-2zm0 7a1 1 0 1 0 0 2h24a1 1 0 1 0 0-2z" />
    </svg>
  `,
  styles: ``
})
export class NavMenuIcon {
  @Input() size: number = 16;
  @Input() color: string = "#000"
}
