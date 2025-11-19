import { Component, inject } from '@angular/core';
import { AuthService } from '@abp/ng.core';
import { DestinationDTO, GeoDBCitiesSearchService } from '../proxy/destinations';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { LocationIcon } from '../shared/icons/location-icon/location-icon';
import { PopulationIcon } from '../shared/icons/population-icon/population-icon';
import { MapIcon } from '../shared/icons/map-icon/map-icon';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  imports: [FormsModule, CommonModule, SearchIcon, LocationIcon, PopulationIcon, MapIcon]
})
export class HomeComponent {
  destinationsList: DestinationDTO[] = [];
  namePrefix: string;

  constructor(
    private citiesSearchService: GeoDBCitiesSearchService
  ) 
  {}

  searchCitiesByRequest(): void {
    this.citiesSearchService.searchCitiesByRequest({ partialCityName: this.namePrefix }).subscribe((result) => {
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
