import { Component, EventEmitter, Input, Output, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CountryResponseDTO, RegionResponseDTO } from 'src/app/proxy/search-cities';
import { SearchForm } from 'src/app/shared/components/search-form/search-form';
import {
  FieldConfig,
  FieldType,
  AutocompleteInputEvent,
  AutocompleteSelectEvent
} from 'src/app/shared/components/search-form/search-form.types';

export interface CitySearchFormModel {
  namePrefix: string;
  country: string;
  region?: string;
  minPopulation: number;
}

export interface RegionRequestModel {
  countryCode: string;
  regionPrefix: string;
}

@Component({
  selector: 'app-city-search-form',
  standalone: true,
  imports: [CommonModule, SearchForm],
  templateUrl: './city-search-form.html',
  styleUrl: './city-search-form.scss'
})
export class CitySearchForm implements OnInit, OnChanges {
  @Input() initialNamePrefix: string = '';
  @Input() initialCountry: string = '';
  @Input() initialRegion: string = '';
  @Input() initialMinPopulation: number = 0;

  namePrefix: string = '';
  countryInput: string = '';
  countryCode: string = '';
  minPopulation: number = 0;
  countryDebounceTimer: any;
  regionInput: string = '';
  regionCode: string = '';
  regionDebounceTimer: any;

  @Input() isLoadingCountries: boolean = false;
  @Input() isLoadingRegions: boolean = false;
  @Input() regionsList: RegionResponseDTO[] = [];
  @Input() countriesList: CountryResponseDTO[] = [];

  @Output() startLoadingCountries = new EventEmitter<void>();
  @Output() startLoadingRegions = new EventEmitter<void>();
  @Output() citySearch = new EventEmitter<CitySearchFormModel>();
  @Output() getCountries = new EventEmitter<string>();
  @Output() getRegions = new EventEmitter<RegionRequestModel>();

  formValues: Record<string, any> = {
    namePrefix: '',
    country: '',
    region: '',
    minPopulation: 0
  };

  formDisplayValues: Record<string, string> = {
    country: '',
    region: ''
  };

  ngOnInit() {
    this.syncInitialValues();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (
      changes['initialNamePrefix'] ||
      changes['initialCountry'] ||
      changes['initialRegion'] ||
      changes['initialMinPopulation']
    ) {
      this.syncInitialValues();
    }
  }

  private syncInitialValues() {
    this.namePrefix = this.initialNamePrefix || '';
    this.countryCode = this.initialCountry || '';
    this.regionCode = this.initialRegion || '';
    this.minPopulation = this.initialMinPopulation || 0;

    this.formValues = {
      namePrefix: this.namePrefix,
      country: this.countryCode,
      region: this.regionCode,
      minPopulation: this.minPopulation
    };

    this.formDisplayValues = {
      country: this.countryCode,
      region: this.regionCode
    };
  }

  get fields(): FieldConfig[] {
    return [
      {
        key: 'namePrefix',
        label: 'City',
        type: FieldType.Text,
        placeholder: 'City name'
      },
      {
        key: 'country',
        label: 'Country',
        type: FieldType.Autocomplete,
        placeholder: 'Country',
        isLoading: this.isLoadingCountries,
        suggestions: (this.countriesList || []).map(c => ({
          label: `${c.name} (${c.code})`,
          value: c.code ?? '',
          raw: c
        }))
      },
      {
        key: 'region',
        label: 'Region',
        type: FieldType.Autocomplete,
        placeholder: 'Region',
        disabled: !this.countryCode,
        isLoading: this.isLoadingRegions,
        suggestions: (this.regionsList || []).map(r => ({
          label: `${r.name} (${r.isoCode})`,
          value: r.isoCode ?? '',
          raw: r
        }))
      },
      {
        key: 'minPopulation',
        label: 'Min Population',
        type: FieldType.Number,
        placeholder: 'Minimum Population'
      }
    ];
  }

  onAutocompleteInput(event: AutocompleteInputEvent) {
    if (event.key === 'country') {
      this.countryInput = event.query;
      this.countryCode = '';
      this.formDisplayValues['country'] = event.query;
      this.formValues['country'] = '';

      this.regionInput = '';
      this.regionCode = '';
      this.formDisplayValues['region'] = '';
      this.formValues['region'] = '';
      this.regionsList = [];

      this.fetchCountries();
    } else if (event.key === 'region') {
      this.regionInput = event.query;
      this.regionCode = '';
      this.formDisplayValues['region'] = event.query;
      this.formValues['region'] = '';

      this.fetchRegions();
    }
  }

  onAutocompleteSelect(event: AutocompleteSelectEvent) {
    if (event.key === 'country') {
      const country = event.suggestion.raw as CountryResponseDTO;
      if (country) {
        this.selectCountry(country);
      } else if (event.suggestion.value) {
        this.countryCode = event.suggestion.value;
        this.formValues['country'] = event.suggestion.value;
        this.formDisplayValues['country'] = event.suggestion.label;
      }
    } else if (event.key === 'region') {
      const region = event.suggestion.raw as RegionResponseDTO;
      if (region) {
        this.selectRegion(region);
      } else if (event.suggestion.value) {
        this.regionCode = event.suggestion.value;
        this.formValues['region'] = event.suggestion.value;
        this.formDisplayValues['region'] = event.suggestion.label;
      }
    }
  }

  searchCities() {
    this.citySearch.emit({
      namePrefix: this.formValues['namePrefix'] || '',
      country: this.countryCode,
      region: this.regionCode,
      minPopulation: Number(this.formValues['minPopulation'] || 0)
    });
  }

  fetchCountries() {
    const value = this.countryInput.trim();
    
    this.countryCode = '';
    this.regionCode = '';
    this.regionInput = '';
    this.formDisplayValues['region'] = '';
    this.formValues['region'] = '';
    this.regionsList = [];

    clearTimeout(this.countryDebounceTimer);

    if (!value) {
      this.countriesList = [];
      return;
    }

    this.startLoadingCountries.emit();
    
    this.countryDebounceTimer = setTimeout(() => {
      this.getCountries.emit(value);
    }, 500);
  }

  fetchRegions() {
    this.regionCode = '';
    
    const regionValue = this.regionInput.trim();
    const countryValue = this.countryCode;
    
    clearTimeout(this.regionDebounceTimer);

    if (!countryValue) {
      this.regionsList = [];
      return;
    }

    this.startLoadingRegions.emit();

    this.regionDebounceTimer = setTimeout(() => {
      this.getRegions.emit({ countryCode: countryValue, regionPrefix: regionValue });
    }, 500);
  }

  selectCountry(country: CountryResponseDTO) {
    this.countryInput = `${country.name} (${country.code})`;
    this.countryCode = country.code ?? '';
    this.formDisplayValues['country'] = this.countryInput;
    this.formValues['country'] = this.countryCode;
    this.countriesList = [];

    this.regionInput = '';
    this.regionCode = '';
    this.formDisplayValues['region'] = '';
    this.formValues['region'] = '';
    this.regionsList = [];

    this.fetchRegions();
  }

  selectRegion(region: RegionResponseDTO) {
    this.regionInput = `${region.name} (${region.isoCode})`;
    this.regionCode = region.isoCode ?? '';
    this.formDisplayValues['region'] = this.regionInput;
    this.formValues['region'] = this.regionCode;
    this.regionsList = [];
  }

  onClear() {
    this.countryInput = '';
    this.countryCode = '';
    this.regionInput = '';
    this.regionCode = '';
    this.countriesList = [];
    this.regionsList = [];
    this.formValues = {
      namePrefix: '',
      country: '',
      region: '',
      minPopulation: 0
    };
    this.formDisplayValues = {
      country: '',
      region: ''
    };
    this.searchCities();
  }
}
