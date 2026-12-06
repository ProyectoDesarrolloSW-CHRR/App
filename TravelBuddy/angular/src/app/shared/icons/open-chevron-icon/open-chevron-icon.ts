import { Component, Input } from '@angular/core';

@Component({
    selector: 'app-open-chevron-icon',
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
            [class.open]="isOpen"
            aria-hidden="true"
        >
            <path d="m6 9 6 6 6-6" />
        </svg>
    `,
    styles: `
        :host {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
            line-height: 0;
        }

        svg {
            display: block;
            transition: transform 0.2s ease;
        }

        svg.open {
            transform: rotate(180deg);
        }
    `
})
export class OpenChevronIcon {
    @Input() size: number = 16;
    @Input() color: string = 'currentColor';
    @Input() strokeWidth: number = 2;
    @Input() isOpen: boolean = false;
}