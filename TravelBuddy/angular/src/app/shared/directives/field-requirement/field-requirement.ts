import { Directive, ElementRef, Input, OnChanges, Renderer2, SimpleChanges } from '@angular/core';

export enum FieldRequirementOptions {
  Mandatory = 'mandatory',
  Optional = 'optional',
  None = 'none'
}

@Directive({
  selector: '[appFieldRequirement]',
  standalone: true
})
export class FieldRequirement implements OnChanges {
  @Input('appFieldRequirement') fieldRequirement: FieldRequirementOptions = FieldRequirementOptions.Mandatory;

  private indicator?: HTMLElement;

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['fieldRequirement']) {
      this.updateIndicator();
    }
  }

  private updateIndicator(): void {
    if (this.indicator) {
      this.renderer.removeChild(
        this.element.nativeElement,
        this.indicator
      );
      this.indicator = undefined;
    }

    if (this.fieldRequirement === FieldRequirementOptions.None) {
      return;
    }

    this.indicator = this.renderer.createElement('span');

    if (this.fieldRequirement === FieldRequirementOptions.Mandatory) {
      this.renderer.setStyle(this.indicator, 'color', '#f20');

      this.renderer.appendChild(
        this.indicator,
        this.renderer.createText(' *')
      );
    } else {
      this.renderer.setStyle(this.indicator, 'color', '#6c757d');

      this.renderer.appendChild(
        this.indicator,
        this.renderer.createText(' (Optional)')
      );
    }

    this.renderer.appendChild(
      this.element.nativeElement,
      this.indicator
    );
  }
}