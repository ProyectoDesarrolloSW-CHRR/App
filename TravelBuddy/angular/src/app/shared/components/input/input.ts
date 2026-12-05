import { Component, EventEmitter, forwardRef, Input, Output } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { EyeIcon } from 'src/app/shared/icons/eye-icon/eye-icon';
import { EyeOffIcon } from 'src/app/shared/icons/eye-off-icon/eye-off-icon';

@Component({
  selector: 'app-input',
  standalone: true,
  imports: [EyeIcon, EyeOffIcon],
  templateUrl: './input.html',
  styleUrl: './input.scss',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => AppInput),
      multi: true
    }
  ]
})
export class AppInput implements ControlValueAccessor {
  @Input() id = '';
  @Input() name = '';
  @Input() type = 'text';
  @Input() placeholder = '';
  @Input() autocomplete = '';
  @Input() accept = '';
  @Input() multiple = false;
  @Input() required = false;
  @Input() disabled = false;
  @Input() showPasswordToggle = true;
  @Input() value: string | number | null = '';

  @Output() focus = new EventEmitter<FocusEvent>();
  @Output() blur = new EventEmitter<FocusEvent>();

  controlDisabled = false;
  showPassword = false;

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  get isDisabled(): boolean {
    return this.disabled || this.controlDisabled;
  }

  get hasPasswordToggle(): boolean {
    return this.type === 'password' && this.showPasswordToggle;
  }

  get effectiveType(): string {
    if (this.hasPasswordToggle && this.showPassword) {
      return 'text';
    }
    return this.type;
  }

  togglePasswordVisibility(): void {
    if (this.isDisabled) {
      return;
    }
    this.showPassword = !this.showPassword;
  }

  writeValue(value: any): void {
    this.value = value ?? '';
  }

  registerOnChange(fn: (value: any) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.controlDisabled = isDisabled;
  }

  onInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (this.type === 'number') {
      const parsed = input.value === '' ? null : Number(input.value);
      this.value = parsed;
      this.onChange(parsed);
    } else {
      this.value = input.value;
      this.onChange(input.value);
    }
  }

  onFocus(event: FocusEvent): void {
    this.focus.emit(event);
  }

  onBlur(event: FocusEvent): void {
    this.onTouched();
    this.blur.emit(event);
  }
}

