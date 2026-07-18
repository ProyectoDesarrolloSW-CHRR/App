import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { ProfileService } from 'src/app/proxy/profiles/profile.service';
import { PublicProfileDTO } from 'src/app/proxy/profiles';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-admin-user-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './admin-user-management.component.html',
  styleUrls: ['./admin-user-management.component.scss'],
})
export class AdminUserManagementComponent implements OnInit {
  users: PublicProfileDTO[] = [];
  isLoading = false;
  isCreating = false;
  showModal = false;

  createForm!: FormGroup;

  constructor(
    private profileService: ProfileService,
    private fb: FormBuilder,
    private toasterService: ToasterService
  ) {}

  ngOnInit(): void {
    this.buildForm();
    this.loadUsers();
  }

  private buildForm(): void {
    this.createForm = this.fb.group({
      userName: ['', [Validators.required, Validators.minLength(3)]],
      name: ['', Validators.required],
      surname: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      role: ['user', Validators.required],
    });
  }

  loadUsers(): void {
    this.isLoading = true;
    this.profileService
      .getProfilesByUsername({
        pagingAndSorting: { skipCount: 0, maxResultCount: 100, sorting: '' },
      })
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (result) => {
          this.users = result.items ?? [];
        },
        error: (err) => {
          const msg =
            err?.error?.error?.message || 'Error loading users';
          this.toasterService.error(msg);
        },
      });
  }

  openModal(): void {
    this.createForm.reset({ role: 'user' });
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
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
          this.closeModal();
          this.loadUsers();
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
