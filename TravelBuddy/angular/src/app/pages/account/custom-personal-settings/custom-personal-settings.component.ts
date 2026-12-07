import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { ProfileService as ProfileController } from '../../../proxy/controllers/profile.service';
import { ProfileService } from '../../../proxy/profiles/profile.service';
import { AuthService, ConfigStateService, EnvironmentService } from '@abp/ng.core';
import { finalize } from 'rxjs/operators';
import { PublicProfileDTO } from 'src/app/proxy/profiles';
import { BellIcon } from 'src/app/shared/icons/bell-icon/bell-icon';
import { CameraIcon } from 'src/app/shared/icons/camera-icon/camera-icon';
import { CloseIcon } from 'src/app/shared/icons/close-icon/close-icon';
import { SaveIcon } from 'src/app/shared/icons/save-icon/save-icon';
import { FieldRequirement, FieldRequirementOptions } from 'src/app/shared/directives/field-requirement/field-requirement';
import { Switch } from 'src/app/shared/components/switch/switch';
import { Label } from 'src/app/shared/components/label/label';
import { AppInput } from 'src/app/shared/components/input/input';


@Component({
  selector: 'app-custom-personal-settings',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, BellIcon, CameraIcon, CloseIcon, SaveIcon, FieldRequirement, Switch, Label, AppInput],
  templateUrl: './custom-personal-settings.component.html',
  styleUrls: ['./custom-personal-settings.component.scss'],
})
export class CustomPersonalSettingsComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  form!: FormGroup;
  user: any;
  isSaving = false;
  isUploadingPhoto = false;
  currentPhotoBlob: string | null = null;
  previewUrl: string | null = null;
  selectedFile: File | null = null;
  photoTimestamp = Date.now();
  enableNotificationsValue: boolean = false;
  byMailValue: boolean = false;
  fieldRequirementOptions = FieldRequirementOptions;

  getProfilePhotoUrl(): string | null {
    if (this.previewUrl) return this.previewUrl;
    if (this.currentPhotoBlob && this.user.id) {
      const apiUrl = this.environmentService.getApiUrl('Default');
      return `${apiUrl}/api/profile/photo/${this.user.id}?t=${this.photoTimestamp}`;
    }
    return 'assets/images/default-avatar.png';
  }

  constructor(
    private fb: FormBuilder,
    private profileController: ProfileController,
    private config: ConfigStateService,
    private authService: AuthService,
    private profileService: ProfileService,
    private toasterService: ToasterService,
    private environmentService: EnvironmentService
  ) { }

  ngOnInit(): void {
    this.user = this.config.getOne('currentUser');
    if (!this.user) this.authService.navigateToLogin();
    this.buildForm();
  }

  private buildForm(): void {
    const user = this.user;

    this.form = this.fb.group({
      name: [user.name ?? '', Validators.required],
      surname: [user.surName ?? '', Validators.required],
      email: [user.email ?? '', [Validators.required, Validators.email]],
      notificationsEnabled: [false],
      byMail: [false],
      byScreen: [false],
      weeklySummary: [false],
    });

    this.profileService
      .getProfile(this.user?.id ?? '')
      .subscribe({
        next: (requestForUser: PublicProfileDTO) => {
          this.currentPhotoBlob = requestForUser.profilePhoto ?? null;
          this.form.patchValue({
            notificationsEnabled: requestForUser.notificationsEnabled,
            byMail: requestForUser.byMail,
            byScreen: requestForUser.byScreen,
            weeklySummary: requestForUser.weeklySummary,
          });

          this.byMailValue = requestForUser.byMail;
          this.enableNotificationsValue = requestForUser.notificationsEnabled;
        },
        error: (_err) => {
        },
      });
  }

  changeNotificationsEnabled(): void {
    this.enableNotificationsValue =
      this.form.get('notificationsEnabled')?.value ?? false;
  }

  changeByMail(): void {
    this.byMailValue =
      this.form.get('byMail')?.value ?? false;
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    const file = input.files[0];

    const allowedTypes = ['image/png', 'image/jpeg', 'image/jpg'];
    if (!allowedTypes.includes(file.type)) {
      this.toasterService.error('Only JPG or PNG images are supported');
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.toasterService.error('Image cannot exceed 5 MB');
      input.value = '';
      return;
    }

    this.selectedFile = file;

    const reader = new FileReader();
    reader.onload = (e) => {
      this.previewUrl = e.target?.result as string;
    };
    reader.readAsDataURL(file);
  }

  clearSelectedFile(): void {
    this.selectedFile = null;
    this.previewUrl = null;
    if (this.fileInput?.nativeElement) {
      this.fileInput.nativeElement.value = '';
    }
  }

  onSave(): void {
    if (this.form.invalid) return;

    const value = this.form.value;
    this.isSaving = true;

    this.profileService
      .update({
        name: value.name,
        surname: value.surname,
        email: value.email,
        notificationsEnabled: value.notificationsEnabled,
        byMail: value.byMail,
        byScreen: value.byScreen,
        weeklySummary: value.weeklySummary,
      })
      .pipe(finalize(() => (this.isSaving = false)))
      .subscribe({
        next: () => {
          this.toasterService.success('Profile updated successfully');

          if (this.selectedFile) {
            this.uploadPhoto();
          }
        },
        error: (err) => {
          const msg =
            err?.error?.error?.message ||
            err?.error?.message ||
            'Error updating profile';
          this.toasterService.error(msg);
        },
      });
  }

  private uploadPhoto(): void {
    if (!this.selectedFile) return;

    this.isUploadingPhoto = true;

    const formData = new FormData();
    formData.append('file', this.selectedFile);

    this.profileController
      .uploadPhotoByFile(formData as any)
      .pipe(finalize(() => (this.isUploadingPhoto = false)))
      .subscribe({
        next: () => {
          this.toasterService.success('Profile photo updated successfully');
          this.photoTimestamp = Date.now();
          this.currentPhotoBlob = 'uploaded';
          this.clearSelectedFile();
        },
        error: (err) => {
          const msg =
            err?.message ||
            'Error uploading profile photo';
          this.toasterService.error(msg);
        },
      });
  }
}
