import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AppInput } from './input';

describe('AppInput', () => {
  let component: AppInput;
  let fixture: ComponentFixture<AppInput>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppInput],
    }).compileComponents();

    fixture = TestBed.createComponent(AppInput);
    component = fixture.componentInstance;
  });

  it('should not render password toggle for text inputs', () => {
    component.type = 'text';
    fixture.detectChanges();

    const toggle = fixture.nativeElement.querySelector('.tb-password-toggle');
    expect(toggle).toBeNull();
  });

  it('should render password toggle and toggle input type on click', () => {
    component.type = 'password';
    fixture.detectChanges();

    const input: HTMLInputElement = fixture.nativeElement.querySelector('input');
    const toggle: HTMLButtonElement = fixture.nativeElement.querySelector('.tb-password-toggle');

    expect(toggle).toBeTruthy();
    expect(toggle.type).toBe('button');
    expect(input.type).toBe('password');
    expect(toggle.getAttribute('aria-label')).toBe('Show password');
    expect(toggle.getAttribute('aria-pressed')).toBe('false');
    expect(toggle.querySelector('app-eye-off-icon')).toBeTruthy();
    expect(toggle.querySelector('app-eye-icon')).toBeNull();

    toggle.click();
    fixture.detectChanges();

    expect(input.type).toBe('text');
    expect(toggle.getAttribute('aria-label')).toBe('Hide password');
    expect(toggle.getAttribute('aria-pressed')).toBe('true');
    expect(toggle.querySelector('app-eye-icon')).toBeTruthy();
    expect(toggle.querySelector('app-eye-off-icon')).toBeNull();

    toggle.click();
    fixture.detectChanges();

    expect(input.type).toBe('password');
    expect(toggle.getAttribute('aria-label')).toBe('Show password');
    expect(toggle.getAttribute('aria-pressed')).toBe('false');
    expect(toggle.querySelector('app-eye-off-icon')).toBeTruthy();
    expect(toggle.querySelector('app-eye-icon')).toBeNull();
  });

  it('should disable password toggle when input is disabled', () => {
    component.type = 'password';
    component.disabled = true;
    fixture.detectChanges();

    const input: HTMLInputElement = fixture.nativeElement.querySelector('input');
    const toggle: HTMLButtonElement = fixture.nativeElement.querySelector('.tb-password-toggle');

    expect(toggle.disabled).toBeTrue();
    toggle.click();
    fixture.detectChanges();

    expect(input.type).toBe('password');
  });

  it('should not render password toggle when showPasswordToggle is false', () => {
    component.type = 'password';
    component.showPasswordToggle = false;
    fixture.detectChanges();

    const toggle = fixture.nativeElement.querySelector('.tb-password-toggle');
    expect(toggle).toBeNull();
  });
});
