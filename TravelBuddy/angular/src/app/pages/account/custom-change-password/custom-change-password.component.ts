import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { ProfileService } from '../../../proxy/profiles/profile.service';
import { finalize } from 'rxjs/operators';
import { SaveIcon } from 'src/app/shared/icons/save-icon/save-icon';
import { FieldRequirementOptions } from 'src/app/shared/directives/field-requirement/field-requirement';
import { Label } from 'src/app/shared/components/label/label';
import { AppInput } from 'src/app/shared/components/input/input';

export const passwordMatchValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const newPassword = control.get('newPassword');
  const confirmNewPassword = control.get('confirmNewPassword');

  return newPassword &&
    confirmNewPassword &&
    newPassword.value !== confirmNewPassword.value
    ? { passwordMismatch: true }
    : null;
};
@Component({
  selector: 'app-custom-change-password',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    SaveIcon,
    Label,
    AppInput
  ],
  templateUrl: './custom-change-password.component.html',
  styleUrls: ['./custom-change-password.component.scss'],
})
export class CustomChangePasswordComponent implements OnInit {
  form!: FormGroup;
  isSaving = false;
  fieldRequirementOptions = FieldRequirementOptions;

  constructor(
    private fb: FormBuilder,
    private profileService: ProfileService,
    private toasterService: ToasterService
  ) {}

  ngOnInit(): void {
    this.buildForm();
  }

  private buildForm(): void {
    this.form = this.fb.group(
      {
        currentPassword: ['', [Validators.required]],
        newPassword: ['', [Validators.required, Validators.minLength(6)]],
        confirmNewPassword: ['', [Validators.required]],
      },
      { validators: passwordMatchValidator }
    );
  }

  onSave(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.value;
    this.isSaving = true;

    this.profileService
      .changePassword({
        currentPassword: value.currentPassword,
        newPassword: value.newPassword,
        confirmNewPassword: value.confirmNewPassword,
      })
      .pipe(finalize(() => (this.isSaving = false)))
      .subscribe({
        next: () => {
          this.toasterService.success('Password changed successfully');
          this.form.reset();
        },
        error: (err) => {
          const msg =
            err?.error?.error?.message ||
            err?.error?.message ||
            'Error changing password';
          this.toasterService.error(msg);
        },
      });
  }
}