import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { ProfileService as AbpProfileService } from '@abp/ng.account.core/proxy';
import { ProfileService } from '../../proxy/profiles/profile.service';
import { EnvironmentService } from '@abp/ng.core';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-custom-personal-settings',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './custom-personal-settings.component.html',
  styleUrls: ['./custom-personal-settings.component.scss'],
})
export class CustomPersonalSettingsComponent implements OnInit {
  form!: FormGroup;

  currentUserId: string | null = null;

  currentUserName: string | null = null;

  isSaving = false;
  isUploadingPhoto = false;

  currentPhotoBlob: string | null = null;

  previewUrl: string | null = null;

  selectedFile: File | null = null;

  photoTimestamp = Date.now();

  get profilePhotoUrl(): string | null {
    if (this.previewUrl) return this.previewUrl;
    if (this.currentPhotoBlob && this.currentUserId) {
      const apiUrl = this.environmentService.getApiUrl('Default');
      return `${apiUrl}/api/profile/photo/${this.currentUserId}?t=${this.photoTimestamp}`;
    }
    return null;
  }

  constructor(
    private fb: FormBuilder,
    private abpProfileService: AbpProfileService,
    private profileService: ProfileService,
    private toasterService: ToasterService,
    private environmentService: EnvironmentService
  ) { }

  ngOnInit(): void {
    this.buildForm();
    this.loadProfile();
  }

  private buildForm(): void {
    this.form = this.fb.group({
      name: [''],
      surname: [''],
      email: ['', [Validators.email]],
      byMail: [false],
      byScreen: [false],
      weeklySummary: [false],
    });
  }

  private loadProfile(): void {
    this.abpProfileService.get().subscribe({
      next: (abpProfile) => {
        this.currentUserName = abpProfile.userName ?? null;

        this.form.patchValue({
          name: abpProfile.name ?? '',
          surname: abpProfile.surname ?? '',
          email: abpProfile.email ?? '',
        });

        if (this.currentUserName) {
          this.profileService
            .getProfileByUserName(this.currentUserName)
            .subscribe({
              next: (customProfile) => {
                this.currentUserId = customProfile.id;
                this.currentPhotoBlob = customProfile.profilePhoto ?? null;

                this.form.patchValue({
                  byMail: customProfile.byMail,
                  byScreen: customProfile.byScreen,
                  weeklySummary: customProfile.weeklySummary,
                });
              },
              error: () => {
              },
            });
        }
      },
      error: () => {
        this.toasterService.error('Error al cargar los datos del perfil');
      },
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    const file = input.files[0];

    const allowedTypes = ['image/png', 'image/jpeg', 'image/jpg'];
    if (!allowedTypes.includes(file.type)) {
      this.toasterService.error('Solo se permiten imágenes PNG o JPG');
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.toasterService.error('La imagen no puede superar los 5 MB');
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
  }

  onSave(): void {
    if (this.form.invalid) return;

    const value = this.form.value;
    this.isSaving = true;

    this.profileService
      .updateProfile({
        name: value.name,
        surname: value.surname,
        email: value.email,
        byMail: value.byMail,
        byScreen: value.byScreen,
        weeklySummary: value.weeklySummary,
      })
      .pipe(finalize(() => (this.isSaving = false)))
      .subscribe({
        next: (updatedProfile) => {
          this.currentUserId = updatedProfile.id;
          this.toasterService.success('Perfil actualizado correctamente');

          if (this.selectedFile) {
            this.uploadPhoto();
          }
        },
        error: (err) => {
          const msg =
            err?.error?.error?.message ||
            err?.error?.message ||
            'Error al actualizar el perfil';
          this.toasterService.error(msg);
        },
      });
  }

  private uploadPhoto(): void {
    if (!this.selectedFile) return;

    this.isUploadingPhoto = true;

    this.profileService
      .uploadProfilePhoto(this.selectedFile)
      .pipe(finalize(() => (this.isUploadingPhoto = false)))
      .subscribe({
        next: () => {
          this.toasterService.success('Foto de perfil actualizada');
          this.currentPhotoBlob = `${this.currentUserId}`;
          this.photoTimestamp = Date.now();
          this.selectedFile = null;
          this.previewUrl = null;
        },
        error: (err) => {
          const msg =
            err?.error?.error?.message ||
            err?.error?.message ||
            'Error al subir la foto de perfil';
          this.toasterService.error(msg);
        },
      });
  }
}
