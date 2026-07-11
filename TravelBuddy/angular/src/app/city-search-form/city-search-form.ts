import { Component, EventEmitter, Input, input, Output } from '@angular/core';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { FormsModule } from '@angular/forms';
import { CountryResponseDTO, RegionResponseDTO } from '../proxy/destinations';
import { CommonModule } from '@angular/common';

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
  imports: [FormsModule, SearchIcon, CommonModule],
  templateUrl: './city-search-form.html',
  styleUrl: './city-search-form.scss'
})
export class CitySearchForm {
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

  searchCities() {
    this.citySearch.emit({
      namePrefix: this.namePrefix,
      country: this.countryCode,
      region: this.regionCode,
      minPopulation: this.minPopulation
    });
  }

  fetchCountries() {
    const value = this.countryInput.trim();
    
    this.countryCode = '';
    this.regionCode = '';
    this.regionInput = '';
    this.regionsList = [];

    clearTimeout(this.countryDebounceTimer);

    if (!value) {
      this.countriesList = [];
      clearTimeout(this.countryDebounceTimer);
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
      clearTimeout(this.regionDebounceTimer);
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
    this.countriesList = [];

    this.regionInput = '';
    this.regionCode = '';
    this.regionsList = [];

    this.fetchRegions();
  }

  selectRegion(region: RegionResponseDTO) {
    this.regionInput = `${region.name} (${region.isoCode})`;
    this.regionCode = region.isoCode ?? '';
    this.regionsList = [];
  }

}
