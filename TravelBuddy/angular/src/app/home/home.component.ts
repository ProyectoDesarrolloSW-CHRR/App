import { Component, inject, OnInit } from '@angular/core';
import { AuthService } from '@abp/ng.core';
import { DestinationDTO, GeoDBCitiesSearchService } from '../proxy/destinations';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { LocationIcon } from '../shared/icons/location-icon/location-icon';
import { PopulationIcon } from '../shared/icons/population-icon/population-icon';
import { MapIcon } from '../shared/icons/map-icon/map-icon';
import { CitySearchForm } from '../city-search-form/city-search-form';
import { DestinationsList } from '../destinations-list/destinations-list';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  imports: [CitySearchForm, DestinationsList]
})
export class HomeComponent implements OnInit {
  destinationsList: DestinationDTO[] = [];
  isLoading: boolean = false;

  constructor(
    private citiesSearchService: GeoDBCitiesSearchService,
  ) 
  {}

  ngOnInit() {
    if (!this.hasLoggedIn) this.login();
  }

  onSearch(namePrefix: string) {
    if (this.isLoading) return;

    this.isLoading = true;

    this.citiesSearchService.searchCitiesByRequest({ partialCityName: namePrefix }).subscribe((result) => {
      this.destinationsList = result.cities.map(city => (
        {
          id: city.id.toString(),
          name: city.name,
          country: city.country,
          population: city.population,
          latitude: city.latitude,
          longitude: city.longitude,
          image: ''
        }
      ))
    }).add(() => {
      this.isLoading = false;
    });
  }

  private authService = inject(AuthService);

  get hasLoggedIn(): boolean {
    return this.authService.isAuthenticated
  }

  login() {
    this.authService.navigateToLogin();
  }
}
