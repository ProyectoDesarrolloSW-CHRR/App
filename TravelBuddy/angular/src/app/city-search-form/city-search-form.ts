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
  country: string = '';
  minPopulation: number = 0;
  countrySelected: CountryResponseDTO = { name: '', code: ''};

  @Output() search = new EventEmitter<CitySearchFormModel>();
  @Output() getCountries = new EventEmitter<string>();

  searchCities() {
    this.search.emit({
      namePrefix: this.namePrefix,
      country: this.country,
      minPopulation: this.minPopulation
    });
  }

  fetchCountries() {
    this.getCountries.emit(this.country);
  }

  selectCountry(countryResponseDTO: CountryResponseDTO) {
    this.countrySelected = countryResponseDTO;
    this.country = countryResponseDTO.code;
    this.countriesList = [];
  }

  @Input() countriesList: CountryResponseDTO[] = [];
}
