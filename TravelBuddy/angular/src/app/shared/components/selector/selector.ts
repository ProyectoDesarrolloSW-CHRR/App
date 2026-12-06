import { CommonModule } from '@angular/common';
import { Component, forwardRef, HostListener, Input } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { OpenChevronIcon } from '../../icons/open-chevron-icon/open-chevron-icon';

export interface SelectorOption {
  label: string;
  value: any;
}

@Component({
  selector: 'app-selector',
  standalone: true,
  imports: [CommonModule, OpenChevronIcon],
  templateUrl: './selector.html',
  styleUrl: './selector.scss',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => Selector),
      multi: true
    }
  ]
})
export class Selector implements ControlValueAccessor {
  @Input() id = '';
  @Input() name = '';
  @Input() placeholder = 'Select option';
  @Input() options: SelectorOption[] = [];
  @Input() disabled = false;
  @Input() required = false;

  value: any = null;
  controlDisabled = false;
  isOpen = false;

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  get isDisabled(): boolean {
    return this.disabled || this.controlDisabled;
  }

  get selectedLabel(): string {
    const matched = this.options.find(opt => opt.value === this.value);
    if (matched) return matched.label;
    return this.placeholder;
  }

  get hasSelection(): boolean {
    return (
      this.options.some(opt => opt.value === this.value) ||
      (this.value !== null && this.value !== undefined)
    );
  }

  writeValue(value: any): void {
    this.value = value;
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

  toggleOpen(event: Event): void {
    event.stopPropagation();
    if (this.isDisabled) return;
    this.isOpen = !this.isOpen;
  }

  selectOption(option: SelectorOption, event: Event): void {
    event.stopPropagation();
    this.value = option.value;
    this.onChange(option.value);
    this.onTouched();
    this.isOpen = false;
  }

  @HostListener('document:click')
  onDocumentClick(): void {
    if (this.isOpen) {
      this.isOpen = false;
    }
  }
}

