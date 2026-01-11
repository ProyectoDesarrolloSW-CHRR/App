import { Component, inject, OnInit } from '@angular/core';
import { AuthService } from '@abp/ng.core';
import { CountryResponseDTO, DestinationDTO, GeoDBCitiesSearchService, RegionResponseDTO } from '../proxy/destinations';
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
  regionsList: RegionResponseDTO[] = [];
  isLoading: boolean = false;
  isLoadingRegions: boolean = false;
  isLoadingCountries: boolean = false;

  constructor(
    private citiesSearchService: GeoDBCitiesSearchService,
  ) 
  {}

  ngOnInit() {
    if (!this.hasLoggedIn) this.login();
  }

  onSearch(event: CitySearchFormModel) {
    if (this.isLoading) return;

    const { namePrefix, region, country, minPopulation } = event;
    this.isLoading = true;

    this.citiesSearchService.searchCitiesByRequest({ partialCityName: namePrefix, region: region, country: country, minPopulation: minPopulation }).subscribe((result) => {
      this.destinationsList = result
    }).add(() => {
      this.isLoading = false;
    });
  }

  onGetCountries(countryPrefix: string) {
    if (!countryPrefix) return;

    this.citiesSearchService
      .searchCountriesByCountryNamePrefix(countryPrefix)
      .subscribe((result) => {
        this.countriesList = result;
      })
      .add(() => {
        this.isLoadingCountries = false;
      });
  }
  
  onGetRegions(event: { countryCode: string; regionPrefix: string }) {
    const { countryCode, regionPrefix } = event;

    if (!countryCode) return;

    this.citiesSearchService
      .searchRegionsByCountryCodeAndRegionNamePrefix(
        countryCode,
        regionPrefix
      )
      .subscribe((result) => {
        this.regionsList = result;
      })
      .add(() => {
        this.isLoadingRegions = false;
      });
  }

  onStartLoadingCountries() {
    this.isLoadingCountries = true;
  }

  onStartLoadingRegions() {
    this.isLoadingRegions = true;
  }

  private authService = inject(AuthService);
  
  get hasLoggedIn(): boolean {
    return this.authService.isAuthenticated
  }

  login() {
    this.authService.navigateToLogin();
  }
}
