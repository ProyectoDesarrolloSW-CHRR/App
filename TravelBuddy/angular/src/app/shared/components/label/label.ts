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
  @Input() forId: string = '';
  @Input() required?: boolean;
  @Input() requirement?: FieldRequirementOptions;

  get resolvedRequirement(): FieldRequirementOptions | undefined {
    if (this.requirement !== undefined) {
      return this.requirement;
    }
    if (this.required === true) {
      return FieldRequirementOptions.Mandatory;
    }
    if (this.required === false) {
      return FieldRequirementOptions.Optional;
    }
    return undefined;
  }
}
