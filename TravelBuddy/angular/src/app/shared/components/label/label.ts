import { Component, Input } from '@angular/core';
import { FieldRequirement, FieldRequirementOptions } from 'src/app/shared/directives/field-requirement/field-requirement';

@Component({
  selector: 'app-label',
  standalone: true,
  imports: [FieldRequirement],
  templateUrl: './label.html',
  styleUrl: './label.scss'
})
export class Label {
  @Input() for = '';
  @Input() requirement: FieldRequirementOptions | 'mandatory' | 'optional' | 'none' = FieldRequirementOptions.None;

  get fieldRequirement(): FieldRequirementOptions {
    return this.requirement as FieldRequirementOptions;
  }
}

