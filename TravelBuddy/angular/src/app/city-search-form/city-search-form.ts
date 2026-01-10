import { Component, EventEmitter, Input, input, Output } from '@angular/core';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { FormsModule } from '@angular/forms';
import { CountryResponseDTO } from '../proxy/destinations';
import { CommonModule } from '@angular/common';

export interface CitySearchFormModel {
  namePrefix: string;
  country: string;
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

  @Output() search = new EventEmitter<CitySearchFormModel>();
  @Output() getCountries = new EventEmitter<string>();

  searchCities() {
    this.search.emit({
      namePrefix: this.namePrefix,
      country: this.countryCode,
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

  selectCountry(country: CountryResponseDTO) {
    this.countryInput = `${country.name} (${country.code})`;
    this.countryCode = country.code;
    this.countriesList = [];
  }

  @Input() countriesList: CountryResponseDTO[] = [];
}
