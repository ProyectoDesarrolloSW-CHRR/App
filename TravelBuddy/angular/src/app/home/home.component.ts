import { Component, inject, OnInit } from '@angular/core';
import { AuthService } from '@abp/ng.core';
import { CountryResponseDTO, DestinationDTO, GeoDBCitiesSearchService } from '../proxy/destinations';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { LocationIcon } from '../shared/icons/location-icon/location-icon';
import { PopulationIcon } from '../shared/icons/population-icon/population-icon';
import { MapIcon } from '../shared/icons/map-icon/map-icon';
import { CitySearchForm, CitySearchFormModel } from '../city-search-form/city-search-form';
import { DestinationsList } from '../destinations-list/destinations-list';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  imports: [CitySearchForm, DestinationsList]
})
export class HomeComponent implements OnInit {
  destinationsList: DestinationDTO[] = [];
  countriesList: CountryResponseDTO[] = [];
  isLoading: boolean = false;
  searchTimeout: any;

  constructor(
    private citiesSearchService: GeoDBCitiesSearchService,
  ) 
  {}

  ngOnInit() {
    if (!this.hasLoggedIn) this.login();
  }

  onSearch(event: CitySearchFormModel) {
    if (this.isLoading) return;

    const { namePrefix, country, minPopulation } = event;
    console.log('Search requested for:', namePrefix, country, minPopulation);
    this.isLoading = true;

    this.citiesSearchService.searchCitiesByRequest({ partialCityName: namePrefix, country: country, minPopulation: minPopulation }).subscribe((result) => {
      console.log('Search results:', result);
      this.destinationsList = result
    }).add(() => {
      this.isLoading = false;
    });
  }
  onGetCountries(countryPrefix: string) {
    clearTimeout(this.searchTimeout);
    if (!countryPrefix) return;
    this.searchTimeout = setTimeout(() => {
    this.citiesSearchService.searchCountriesByCountryNamePrefix(countryPrefix).subscribe((result) => {
      this.countriesList = result;
    })
    }, 800);
  }
  private authService = inject(AuthService);

  get hasLoggedIn(): boolean {
    return this.authService.isAuthenticated
  }

  login() {
    this.authService.navigateToLogin();
  }
}
