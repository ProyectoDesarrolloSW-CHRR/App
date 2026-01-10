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

  @Input() regionsList: RegionResponseDTO[] = [];
  @Input() countriesList: CountryResponseDTO[] = [];
  @Output() search = new EventEmitter<CitySearchFormModel>();
  @Output() getCountries = new EventEmitter<string>();
  @Output() getRegions = new EventEmitter<{ countryCode: string, regionPrefix: string }>();

  searchCities() {
    this.search.emit({
      namePrefix: this.namePrefix,
      country: this.countryCode,
      region: this.regionCode,
      minPopulation: this.minPopulation
    });
  }

  fetchCountries() {
    const value = this.countryInput.trim();

    if (!value) {
      this.countriesList = [];
      this.countryCode = '';
      clearTimeout(this.countryDebounceTimer);
      return;
    }

    clearTimeout(this.countryDebounceTimer);

    this.countryDebounceTimer = setTimeout(() => {
      this.getCountries.emit(value);
    }, 500);
  }

  fetchRegions() {
    const regionValue = this.regionInput.trim();
    const countryValue = this.countryCode;

    if (!countryValue) {
      this.regionsList = [];
      this.regionCode = '';
      clearTimeout(this.regionDebounceTimer);
      return;
    }

    clearTimeout(this.regionDebounceTimer);

    this.regionDebounceTimer = setTimeout(() => {
      this.getRegions.emit({countryCode:countryValue, regionPrefix:regionValue});
    }, 500);
  }

  selectCountry(country: CountryResponseDTO) {
    this.countryInput = `${country.name} (${country.code})`;
    this.countryCode = country.code;
    this.countriesList = [];
  }

  selectRegion(region: RegionResponseDTO) {
    this.regionInput = `${region.name} (${region.isoCode})`;
    this.regionCode = region.isoCode;
    this.regionsList = [];
  }

}
