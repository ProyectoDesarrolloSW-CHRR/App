import { Component, EventEmitter, Input, Output, SimpleChanges, OnChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Appreciation, appreciationOptions } from 'src/app/proxy/travel-experiences/appreciation.enum';
import { CloseIcon } from '../../../../shared/icons/close-icon/close-icon';
import { TravelExperienceCustomService } from '../../../../shared/services/custom-travel-experience-service';
import { MAX_TRAVEL_EXPERIENCES_IMAGES, MAX_TRAVEL_EXPERIENCES_KEYWORDS } from '../../../../constants';
import { KeyWordDTO, TravelExperienceDTO } from '../../../../proxy/travel-experiences';
import { environment } from 'src/environments/environment';
import { SaveIcon } from '../../../../shared/icons/save-icon/save-icon';
import { PlusIcon } from '../../../../shared/icons/plus-icon/plus-icon';
import { CancelIcon } from '../../../../shared/icons/cancel-icon/cancel-icon';
import { Label } from '../../../../shared/components/label/label';
import { AppInput } from '../../../../shared/components/input/input';
import { Selector, SelectorOption } from '../../../../shared/components/selector/selector';
import { AddButton } from 'src/app/shared/components/add-button/add-button';
import { FieldRequirement, FieldRequirementOptions } from 'src/app/shared/directives/field-requirement/field-requirement';

@Component({
  selector: 'app-create-travel-experience-modal',
  standalone: true,
  imports: [
    FormsModule,
    CloseIcon,
    SaveIcon,
    PlusIcon,
    CancelIcon,
    Label,
    AppInput,
    Selector,
    AddButton,
    FieldRequirement
  ],
  templateUrl: './create-travel-experience-modal.html',
  styleUrl: './create-travel-experience-modal.scss'
})
export class CreateTravelExperienceModal implements OnChanges {
  readonly appreciationSelectorOptions: SelectorOption[] = appreciationOptions.map(option => ({
    label: option.key,
    value: option.value
  }));

  @Input() isOpen = false;
  @Input() destinationId = '';
  @Input() travelExperience: TravelExperienceDTO | null = null;

  @Output() close = new EventEmitter<void>();
  @Output() saved = new EventEmitter<void>();

  selectedFiles: File[] = [];
  filePreviews: string[] = [];
  existingImages: {
    id: string;
    imageUrl: string;
  }[] = [];
  comment = '';
  appreciation: Appreciation | null = null;
  keyWords: string[] = [];
  keyWordInput = '';
  isSubmitting = false;
  error = '';
  fieldRequirementOptions = FieldRequirementOptions;
  maxImages = MAX_TRAVEL_EXPERIENCES_IMAGES;
  maxKeywords = MAX_TRAVEL_EXPERIENCES_KEYWORDS;

  readonly appreciationOptions = appreciationOptions;

  get isEditMode(): boolean {
    return !!this.travelExperience;
  }

  get modalTitle(): string {
    return this.isEditMode
      ? 'Edit Travel Experience'
      : 'Create Travel Experience';
  }

  get submitButtonText(): string {
    return this.isEditMode
      ? 'Save Changes'
      : 'Create Experience';
  }

  constructor(
    private travelExperienceCustomService: TravelExperienceCustomService
  ) {}

  private loadTravelExperience(): void {
    if (!this.travelExperience) return;

    this.comment = this.travelExperience.comment ?? '';
    this.appreciation = this.travelExperience.appreciation;

    this.keyWords =
      this.travelExperience.keyWords?.map(
        (k: KeyWordDTO) => k?.word ?? ''
      ) ?? [];

    this.existingImages =
      this.travelExperience.images?.map(image => ({
        id: image.id ?? '',
        imageUrl: image.imageUrl ?? ''
      })) ?? [];

    this.selectedFiles = [];
    this.filePreviews = [];

    this.error = '';
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['travelExperience'] || changes['isOpen']) {
      if (this.isOpen && this.travelExperience) this.loadTravelExperience();
      if (this.isOpen && !this.travelExperience) this.resetForm();
    }
  }

  getImageUrl(imageUrl: string): string {
    return `${environment.apis.default.url}${imageUrl}`;
  }

  getFilePreview(file: File): string {
    return URL.createObjectURL(file);
  }

  closeModal(): void {
    if (this.isSubmitting) return;

    this.resetForm();
    this.close.emit();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const files = Array.from(input.files);
    const remainingSlots = this.maxImages - this.selectedFiles.length;

    if (remainingSlots <= 0) {
      input.value = '';
      return;
    }

    const filesToAdd = files
                        .filter(file => !this.isFileAlreadySelected(file))
                        .slice(0, remainingSlots);

    this.selectedFiles.push(...filesToAdd);

    for (const file of filesToAdd) {
      this.filePreviews.push(URL.createObjectURL(file));
    }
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
    URL.revokeObjectURL(this.filePreviews[index]);

    this.selectedFiles.splice(index, 1);
    this.filePreviews.splice(index, 1);
  }

  removeExistingImage(index: number): void {
    this.existingImages.splice(index, 1);
  }

  addKeyWord(): void {
    const keyWord = this.keyWordInput.trim();

    if (!keyWord) return;
    if (this.keyWords.length >= this.maxKeywords) return;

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

  formIsValid(): boolean {
    return this.appreciation !== null && (this.keyWords.length !== 0 || this.comment !== '')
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

    const form = {
      comment: this.comment,
      appreciation: this.appreciation,
      destinationId: this.destinationId,
      keyWords: this.keyWords,
      files: this.selectedFiles,
      existingImageIds: this.isEditMode ? this.existingImages.map(image => image.id)
                                        : []
    };

    const request$ = this.isEditMode
                      ? this.travelExperienceCustomService.update(this.travelExperience!.id ?? '',form)
                      : this.travelExperienceCustomService.create(form);

    request$.subscribe({
        next: () => {
            this.resetForm();
            this.saved.emit();
            this.close.emit();
        },
        error: (error: any) => {
            console.error('Error saving travel experience:', error);
            this.error =
                error?.error?.error?.message ??
                error?.error?.message ??
                'An error occurred while saving the travel experience.';
            this.isSubmitting = false;
        }
    });
  }

  resetForm(): void {
    this.filePreviews.forEach(url => URL.revokeObjectURL(url));

    this.comment = '';
    this.appreciation = null;
    this.keyWords = [];
    this.keyWordInput = '';
    this.selectedFiles = [];
    this.filePreviews = [];
    this.existingImages = [];
    this.error = '';
    this.isSubmitting = false;
  }
}