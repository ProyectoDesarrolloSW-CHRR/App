import { Component, EventEmitter, Input, Output, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CalificationDTO } from 'src/app/proxy/califications';
import { CalificationService } from 'src/app/proxy/destinations';
import { StarRatingComponent } from 'src/app/shared/components/star-rating/star-rating';
import { FieldRequirement, FieldRequirementOptions } from 'src/app/shared/directives/field-requirement/field-requirement';
import { CancelIcon } from 'src/app/shared/icons/cancel-icon/cancel-icon';
import { CloseIcon } from 'src/app/shared/icons/close-icon/close-icon';
import { PlusIcon } from 'src/app/shared/icons/plus-icon/plus-icon';
import { SaveIcon } from 'src/app/shared/icons/save-icon/save-icon';
import { Label } from 'src/app/shared/components/label/label';

@Component({
  selector: 'app-create-calification-modal',
  imports: [
    FormsModule,
    StarRatingComponent,
    SaveIcon,
    PlusIcon,
    CancelIcon,
    CloseIcon,
    FieldRequirement,
    Label
  ],
  templateUrl: './create-calification-modal.html',
  styleUrl: './create-calification-modal.scss'
})
export class CreateCalificationModal implements OnChanges {
  @Input() isOpen = false;
  @Input() destinationId = '';
  @Input() calification: CalificationDTO | null = null;

  @Output() close = new EventEmitter<void>();
  @Output() ratingChange = new EventEmitter<number>();
  @Output() saved = new EventEmitter<void>();

  comment: string = '';
  selectedRating: number = 0;
  isSubmitting = false;
  error = '';
  fieldRequirementOptions = FieldRequirementOptions;

  get isEditMode(): boolean {
    return !!this.calification;
  }

  get modalTitle(): string {
    return this.isEditMode
      ? 'Edit Calification'
      : 'Create Calification';
  }

  get submitButtonText(): string {
    return this.isEditMode
      ? 'Save Changes'
      : 'Create Calification';
  }

  constructor(
    private calificationService: CalificationService
  ) {}

  private loadCalification(): void {
    if (!this.calification) return;

    this.comment = this.calification.comment ?? '';
    this.selectedRating = this.calification.rating;

    this.error = '';
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['travelExperience'] || changes['isOpen']) {
      if (this.isOpen && this.calification) this.loadCalification();
      if (this.isOpen && !this.calification) this.resetForm();
    }
  }

  onRatingSelected(rating: number) {
    this.selectedRating = rating;
    this.ratingChange.emit(rating);
  }

  closeModal(): void {
    if (this.isSubmitting) return;

    this.resetForm();
    this.close.emit();
  }

  formIsValid(): boolean {
    return this.selectedRating > 0 || this.selectedRating === null
  }

  createCalification(): void {
    if (this.isSubmitting) return;

    this.error = '';

    if (!this.destinationId) {
      this.error = 'Destination not found.';
      return;
    }

    if (this.selectedRating === 0 || this.selectedRating === null) {
      this.error = 'Please select a rating';
      return;
    }

    this.isSubmitting = true;

    const form = {
      destinationId: this.destinationId,
      comment: this.comment,
      rating: this.selectedRating
    };

    const request$ = this.isEditMode
                      ? this.calificationService.update(this.calification?.id ?? '', form)
                      : this.calificationService.create(form);

    request$.subscribe({
        next: () => {
            this.resetForm();
            this.saved.emit();
            this.close.emit();
        },
        error: (error: any) => {
            console.error('Error saving calification:', error);
            this.error =
                error?.error?.error?.message ??
                error?.error?.message ??
                'An error occurred while saving calification.';
            this.isSubmitting = false;
        }
    });
  }

  resetForm(): void {
    this.selectedRating = 0;
    this.comment = '';
    this.error = '';
    this.isSubmitting = false;
  }
}
