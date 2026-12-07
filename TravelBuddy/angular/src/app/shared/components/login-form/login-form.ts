import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { catchError, EMPTY, finalize } from 'rxjs';
import { Label } from '../label/label';
import { AppInput } from '../input/input';
import { FieldRequirementOptions } from '../../directives/field-requirement/field-requirement';

@Component({
  selector: 'app-login-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, Label, AppInput],
  templateUrl: './login-form.html',
  styleUrl: './login-form.scss',
})
export class LoginForm implements OnInit {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private toasterService = inject(ToasterService);
  private route = inject(ActivatedRoute);

  form!: FormGroup;
  inProgress = false;
  errorMessage = '';
  fieldRequirementOptions = FieldRequirementOptions;

  ngOnInit(): void {
    this.buildForm();
  }

  private buildForm(): void {
    this.form = this.fb.group({
      username: ['', [Validators.required, Validators.maxLength(255)]],
      password: ['', [Validators.required, Validators.maxLength(128)]],
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.inProgress = true;
    this.errorMessage = '';

    const { username, password } = this.form.value;
    const redirectUrl = this.route.snapshot.queryParams['returnUrl'] || '/';

    this.authService
      .login({ username, password, rememberMe: false, redirectUrl })
      .pipe(
        catchError((err) => {
          const msg =
            err?.error?.error_description ||
            err?.error?.error?.message ||
            err?.error?.message ||
            'Invalid username or password.';
          this.errorMessage = msg;
          this.toasterService.error(msg);
          return EMPTY;
        }),
        finalize(() => (this.inProgress = false))
      )
      .subscribe();
  }
}
