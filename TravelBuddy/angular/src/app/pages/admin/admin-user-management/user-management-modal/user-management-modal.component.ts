import { Component, Output, EventEmitter, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { ProfileService } from 'src/app/proxy/profiles/profile.service';
import { finalize } from 'rxjs/operators';
import { CloseIcon } from 'src/app/shared/icons/close-icon/close-icon';
import { Label } from 'src/app/shared/components/label/label';
import { AppInput } from 'src/app/shared/components/input/input';
import { Selector, SelectorOption } from 'src/app/shared/components/selector/selector';
import { FieldRequirement, FieldRequirementOptions } from 'src/app/shared/directives/field-requirement/field-requirement';
import { CancelIcon } from 'src/app/shared/icons/cancel-icon/cancel-icon';
import { PlusIcon } from 'src/app/shared/icons/plus-icon/plus-icon';

@Component({
  selector: 'app-user-management-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CloseIcon, Label, AppInput, Selector, FieldRequirement, CancelIcon, PlusIcon],
  templateUrl: './user-management-modal.component.html',
  styleUrls: ['./user-management-modal.component.scss']
})
export class UserManagementModalComponent {
  @Input() showModal = false;
  @Output() closeModalEvent = new EventEmitter<void>();
  @Output() userCreated = new EventEmitter<void>();

  fieldRequirementOptions = FieldRequirementOptions;
  createForm: FormGroup;
  isCreating = false;
  readonly roleOptions: SelectorOption[] = [
    { label: 'User', value: 'user' },
    { label: 'Admin', value: 'admin' }
  ];

  constructor(
    private profileService: ProfileService,
    private fb: FormBuilder,
    private toasterService: ToasterService
  ) {
    this.createForm = this.fb.group({
      userName: ['', [Validators.required, Validators.minLength(3)]],
      name: ['', Validators.required],
      surname: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      role: ['user', Validators.required],
    });
  }

  closeModal(): void {
    this.closeModalEvent.emit();
  }

  onSubmitCreate(): void {
    if (this.createForm.invalid) return;
    this.isCreating = true;

    const value = this.createForm.value;
    this.profileService
      .create({
        userName: value.userName,
        name: value.name,
        surname: value.surname,
        email: value.email,
        password: value.password,
        role: value.role,
      })
      .pipe(finalize(() => (this.isCreating = false)))
      .subscribe({
        next: (created) => {
          this.toasterService.success(
            `User "${created.userName}" created successfully`
          );
          this.userCreated.emit();
          this.closeModal();
          this.createForm.reset({ role: 'user' });
        },
        error: (err) => {
          const msg =
            err?.error?.error?.message ||
            err?.error?.message ||
            'Error creating user';
          this.toasterService.error(msg);
        },
      });
  }
}
