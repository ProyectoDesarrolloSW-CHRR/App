import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { AuthService } from '@abp/ng.core';
import { ProfileService } from '../../../proxy/profiles/profile.service';
import { finalize } from 'rxjs/operators';
import { DeleteIcon } from 'src/app/shared/icons/delete-icon/delete-icon';
import { AppInput } from 'src/app/shared/components/input/input';

@Component({
  selector: 'app-custom-delete-account',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, DeleteIcon, AppInput],
  templateUrl: './custom-delete-account.component.html',
  styleUrls: ['./custom-delete-account.component.scss'],
})
export class CustomDeleteAccountComponent {
  form!: FormGroup;
  isDeleting = false;
  showConfirmDialog = false;

  constructor(
    private fb: FormBuilder,
    private profileService: ProfileService,
    private toasterService: ToasterService,
    private authService: AuthService
  ) {
    this.buildForm();
  }

  private buildForm(): void {
    this.form = this.fb.group({
      confirmText: ['', [Validators.required, Validators.pattern(/^DELETE$/)]],
    });
  }

  openConfirmDialog(): void {
    this.form.reset();
    this.showConfirmDialog = true;
  }

  closeConfirmDialog(): void {
    this.showConfirmDialog = false;
    this.form.reset();
  }

  onDeleteAccount(): void {
    if (this.form.invalid) return;

    this.isDeleting = true;

    this.profileService
      .deleteAccount()
      .pipe(finalize(() => (this.isDeleting = false)))
      .subscribe({
        next: () => {
          this.toasterService.success('Your account has been deleted successfully.');
          this.showConfirmDialog = false;
          this.authService.logout();
        },
        error: (err) => {
          const msg =
            err?.error?.error?.message ||
            err?.error?.message ||
            'Error deleting account. Please try again.';
          this.toasterService.error(msg);
        },
      });
  }
}
