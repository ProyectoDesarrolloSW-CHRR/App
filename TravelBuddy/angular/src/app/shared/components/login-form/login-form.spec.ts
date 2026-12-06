import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { of, throwError } from 'rxjs';
import { LoginForm } from './login-form';

describe('LoginForm', () => {
  let component: LoginForm;
  let fixture: ComponentFixture<LoginForm>;
  let authServiceSpy: jasmine.SpyObj<AuthService>;
  let toasterServiceSpy: jasmine.SpyObj<ToasterService>;

  beforeEach(async () => {
    authServiceSpy = jasmine.createSpyObj<AuthService>('AuthService', ['login']);
    toasterServiceSpy = jasmine.createSpyObj<ToasterService>('ToasterService', ['error']);

    await TestBed.configureTestingModule({
      imports: [LoginForm],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: authServiceSpy },
        { provide: ToasterService, useValue: toasterServiceSpy },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(LoginForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should not render any register link or button', () => {
    const nativeEl: HTMLElement = fixture.nativeElement;
    expect(nativeEl.textContent?.toLowerCase()).not.toContain('register');
    expect(nativeEl.querySelector('a[href*="register"]')).toBeNull();
  });

  it('should call authService.login with username and password when valid', () => {
    authServiceSpy.login.and.returnValue(of(null as any));

    component.form.setValue({ username: 'admin', password: 'secret' });
    component.onSubmit();

    expect(authServiceSpy.login).toHaveBeenCalledWith({
      username: 'admin',
      password: 'secret',
      rememberMe: false,
      redirectUrl: '/',
    });
  });

  it('should display error message when login fails', () => {
    authServiceSpy.login.and.returnValue(
      throwError(() => ({ error: { error_description: 'Invalid credentials' } }))
    );

    component.form.setValue({ username: 'admin', password: 'wrong' });
    component.onSubmit();

    expect(component.errorMessage).toBe('Invalid credentials');
    expect(toasterServiceSpy.error).toHaveBeenCalledWith('Invalid credentials');
    expect(component.inProgress).toBeFalse();
  });
});
