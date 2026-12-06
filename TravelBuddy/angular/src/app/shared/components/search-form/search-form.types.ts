export enum FieldType {
  Text = 'text',
  Number = 'number',
  Select = 'select',
  Autocomplete = 'autocomplete'
}

export interface SelectOption {
  label: string;
  value: any;
}

export interface AutocompleteSuggestion {
  label: string;
  value: any;
  raw?: any;
}

export interface FieldConfig {
  key: string;
  label: string;
  type: FieldType;
  placeholder?: string;
  disabled?: boolean;
  options?: SelectOption[];
  displayValue?: string;
  suggestions?: AutocompleteSuggestion[];
  isLoading?: boolean;
  noResultsText?: string;
}

export interface SearchFormFieldChangeEvent {
  key: string;
  value: any;
}

export interface AutocompleteInputEvent {
  key: string;
  query: string;
}

export interface AutocompleteSelectEvent {
  key: string;
  suggestion: AutocompleteSuggestion;
}
