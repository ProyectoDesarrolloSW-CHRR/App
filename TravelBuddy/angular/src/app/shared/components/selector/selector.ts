import { Component, ElementRef, EventEmitter, HostListener, Input, Output, forwardRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

export interface SelectorOption {
  label: string;
  value: any;
}

@Component({
  selector: 'app-selector',
  standalone: true,
  imports: [],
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
  @Input() id: string = '';
  @Input() options: SelectorOption[] = [];
  @Input() placeholder: string = 'Select option';
  @Input() disabled: boolean = false;
  @Input() allowNullOption: boolean = false;
  @Input() nullOptionLabel: string = '';
  @Input() value: any = null;

  @Output() valueChange = new EventEmitter<any>();

  isOpen: boolean = false;

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  constructor(private elementRef: ElementRef) {}

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.isOpen = false;
    }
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
    this.disabled = isDisabled;
  }

  toggleOpen(event: Event): void {
    if (this.disabled) return;
    event.stopPropagation();
    this.isOpen = !this.isOpen;
  }

  getSelectedLabel(): string {
    if (this.options && this.options.length > 0) {
      const matched = this.options.find(opt => opt.value === this.value);
      if (matched) return matched.label;
    }
    if (this.allowNullOption && this.value === null && this.nullOptionLabel) {
      return this.nullOptionLabel;
    }
    return this.placeholder || 'Select option';
  }

  onChooseOption(value: any, event: Event): void {
    event.stopPropagation();
    this.value = value;
    this.isOpen = false;
    this.onChange(value);
    this.onTouched();
    this.valueChange.emit(value);
  }
}
