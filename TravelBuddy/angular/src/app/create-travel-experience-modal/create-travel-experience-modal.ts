import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Rest, RestService } from '@abp/ng.core';

import {
  Appreciation,
  appreciationOptions
} from 'src/app/proxy/travel-experiences/appreciation.enum';

import { TravelExperienceDTO } from '../proxy/travel-experiences';
import { CloseIcon } from '../shared/icons/close-icon/close-icon';
import { TravelExperienceCustomService } from '../shared/services/custom-travel-experience-service';
import { MAX_TRAVEL_EXPERIENCES_IMAGES } from '../constants';

@Component({
  selector: 'app-create-travel-experience-modal',
  standalone: true,
  imports: [
    FormsModule,
    CloseIcon
  ],
  templateUrl: './create-travel-experience-modal.html',
  styleUrl: './create-travel-experience-modal.scss'
})
export class CreateTravelExperienceModal {

  @Input() isOpen = false;
  @Input() destinationId = '';

  @Output() close = new EventEmitter<void>();
  @Output() created = new EventEmitter<void>();

  comment = '';
  appreciation: Appreciation | null = null;
  keyWords: string[] = [];
  keyWordInput = '';
  selectedFiles: File[] = [];
  isSubmitting = false;
  error = '';
  maxImages = MAX_TRAVEL_EXPERIENCES_IMAGES;

  readonly appreciationOptions = appreciationOptions;

  constructor(
    private travelExperienceService: TravelExperienceCustomService
  ) {}

  closeModal(): void {
    if (this.isSubmitting) {
      return;
    }

    this.resetForm();

    this.close.emit();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (!input.files || input.files.length === 0) {
      return;
    }

    const files = Array.from(input.files);

    const remainingSlots =
      this.maxImages - this.selectedFiles.length;

    if (remainingSlots <= 0) {
      input.value = '';
      return;
    }

    const filesToAdd = files
                        .filter(file => !this.isFileAlreadySelected(file))
                        .slice(0, remainingSlots);

    this.selectedFiles.push(...filesToAdd);

    input.value = '';
  }

  isFileAlreadySelected(file: File): boolean {
    return this.selectedFiles.some(
      selectedFile =>
        selectedFile.name === file.name &&
        selectedFile.size === file.size &&
        selectedFile.lastModified === file.lastModified
    );
  }

  removeFile(index: number): void {
    this.selectedFiles.splice(index, 1);
  }

  addKeyWord(): void {
    const keyWord = this.keyWordInput.trim();

    if (!keyWord) {
      return;
    }

    if (!this.keyWords.includes(keyWord)) {
      this.keyWords.push(keyWord);
    }

    this.keyWordInput = '';
  }

  removeKeyWord(index: number): void {
    this.keyWords.splice(index, 1);
  }

  onKeyWordKeyDown(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      event.preventDefault();

      this.addKeyWord();
    }
  }

  createTravelExperience(): void {
    if (this.isSubmitting) return;

    this.error = '';

    if (!this.destinationId) {
      this.error = 'Destination not found.';
      return;
    }

    if (this.appreciation === null) {
      this.error = 'Please select an appreciation.';
      return;
    }

    this.isSubmitting = true;

    this.travelExperienceService
      .create({
        comment: this.comment,
        appreciation: this.appreciation,
        destinationId: this.destinationId,
        keyWords: this.keyWords,
        files: this.selectedFiles
      })
      .subscribe({
        next: () => {
          this.resetForm();
          this.created.emit();
          this.close.emit();
        },

        error: (error: any) => {
          console.error('Error creating travel experience:', error);
          this.error =
            error?.error?.error?.message ??
            error?.error?.message ??
            'An error occurred while creating the travel experience.';
          this.isSubmitting = false;
        }
      });
  }

  private resetForm(): void {
    this.comment = '';

    this.appreciation = null;

    this.keyWords = [];

    this.keyWordInput = '';

    this.selectedFiles = [];

    this.error = '';

    this.isSubmitting = false;
  }
}