import { Component, EventEmitter, Input, Output, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FilterIcon } from 'src/app/shared/icons/filter-icon/filter-icon';
import { CloseIcon } from 'src/app/shared/icons/close-icon/close-icon';
import { SearchButton } from 'src/app/shared/components/search-button/search-button';
import { ClearButton } from 'src/app/shared/components/clear-button/clear-button';
import { FieldConfig, FieldType, AutocompleteSuggestion, SearchFormFieldChangeEvent, AutocompleteInputEvent, AutocompleteSelectEvent } from './search-form.types';
import { FilterButton } from '../filter-button/filter-button';
import { Label } from '../label/label';
import { AppInput } from '../input/input';
import { Selector } from '../selector/selector';

@Component({
  selector: 'app-search-form',
  standalone: true,
  imports: [CommonModule, FormsModule, FilterIcon, CloseIcon, SearchButton, ClearButton, FilterButton, Label, AppInput, Selector],
  templateUrl: './search-form.html',
  styleUrl: './search-form.scss'
})
export class SearchForm implements OnDestroy {
  FieldType = FieldType;

  @Input() fields: FieldConfig[] = [];
  @Input() values: Record<string, any> = {};
  @Input() displayValues: Record<string, string> = {};
  @Input() searchButtonText: string = 'Apply Filters';
  @Input() clearButtonText: string = 'Clear';
  @Input() filterTitle: string = 'Filter Results';
  @Input() triggerButtonText: string = 'Filters';
  @Input() showClearButton: boolean = true;

  @Output() searchSubmit = new EventEmitter<Record<string, any>>();
  @Output() clear = new EventEmitter<void>();
  @Output() fieldChange = new EventEmitter<SearchFormFieldChangeEvent>();
  @Output() autocompleteInput = new EventEmitter<AutocompleteInputEvent>();
  @Output() autocompleteSelect = new EventEmitter<AutocompleteSelectEvent>();

  isModalOpen: boolean = false;
  openSelectKey: string | null = null;
  activeAutocompleteKey: string | null = null;

  openModal() {
    this.isModalOpen = true;
    this.openSelectKey = null;
    this.activeAutocompleteKey = null;
    document.body.style.overflow = 'hidden';
  }

  closeModal() {
    this.isModalOpen = false;
    this.openSelectKey = null;
    this.activeAutocompleteKey = null;
    document.body.style.overflow = '';
  }

  onOverlayMouseDown(event: MouseEvent) {
    if (event.target === event.currentTarget) {
      this.closeModal();
    }
  }

  ngOnDestroy() {
    document.body.style.overflow = '';
  }

  dismissDropdowns() {
    this.openSelectKey = null;
    this.activeAutocompleteKey = null;
  }

  toggleSelect(key: string, event: Event) {
    event.stopPropagation();
    this.activeAutocompleteKey = null;
    if (this.openSelectKey === key) {
      this.openSelectKey = null;
    } else {
      this.openSelectKey = key;
    }
  }

  getSelectLabel(field: FieldConfig): string {
    const val = this.values[field.key];
    if (field.options && field.options.length > 0) {
      const matched = field.options.find(opt => opt.value === val);
      if (matched) return matched.label;
    }
    return field.placeholder || 'Select option';
  }

  onChooseSelectOption(key: string, value: any, event: Event) {
    event.stopPropagation();
    this.values[key] = value;
    this.openSelectKey = null;
    this.fieldChange.emit({ key, value });
  }

  hasActiveFilters(): boolean {
    if (!this.values) return false;
    return Object.values(this.values).some(
      v => v !== '' && v !== null && v !== undefined && v !== 0
    );
  }

  onValueChange(key: string, value: any) {
    this.values[key] = value;
    this.fieldChange.emit({ key, value });
  }

  getDisplayValue(field: FieldConfig): string {
    if (this.displayValues && this.displayValues[field.key] !== undefined) {
      return this.displayValues[field.key];
    }
    return field.displayValue ?? '';
  }

  onAutocompleteFocus(key: string, event: Event) {
    event.stopPropagation();
    this.openSelectKey = null;
    this.activeAutocompleteKey = key;
  }

  onAutocompleteInputChange(key: string, event: Event) {
    event.stopPropagation();
    this.openSelectKey = null;
    this.activeAutocompleteKey = key;
    const input = event.target as HTMLInputElement;
    const query = input ? input.value : '';
    this.displayValues[key] = query;
    this.values[key] = '';
    this.autocompleteInput.emit({ key, query });
  }

  onSelectSuggestion(key: string, suggestion: AutocompleteSuggestion, event: Event) {
    event.stopPropagation();
    this.values[key] = suggestion.value;
    this.displayValues[key] = suggestion.label;
    this.activeAutocompleteKey = null;
    this.autocompleteSelect.emit({ key, suggestion });
  }

  shouldShowSuggestions(field: FieldConfig): boolean {
    if (field.type !== FieldType.Autocomplete || field.disabled) {
      return false;
    }
    if (this.activeAutocompleteKey !== field.key) {
      return false;
    }
    const currentVal = this.values[field.key];
    const displayVal = this.getDisplayValue(field).trim();

    if (!currentVal) {
      const hasSuggestions = field.suggestions && field.suggestions.length > 0;
      return displayVal !== '' || !!field.isLoading || !!hasSuggestions;
    }
    return false;
  }

  onSearch() {
    this.dismissDropdowns();
    this.searchSubmit.emit({ ...this.values });
    this.closeModal();
  }

  onClear() {
    this.dismissDropdowns();
    this.clear.emit();
  }
}
