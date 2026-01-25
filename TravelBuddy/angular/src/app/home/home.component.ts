import { Component, inject, OnInit } from '@angular/core';
import { AuthService } from '@abp/ng.core';
import { CountryResponseDTO, DestinationDTO, DestinationService, RegionResponseDTO } from '../proxy/destinations';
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
    private destinationService: DestinationService
  ) 
  {}

  ngOnInit() {
    if (!this.hasLoggedIn) this.login();

    this.destinationService.getPopularDestinations().subscribe(dest => {
      this.destinationsList = dest;
    })
  }

  onSearch(event: CitySearchFormModel) {
    if (this.isLoading) return;


    const { namePrefix, region, country, minPopulation } = event;
    this.isLoading = true;

    this.destinationService.searchCities({
      partialCityName: namePrefix,
      region,
      country,
      minPopulation,
    }).subscribe((result) => {
      this.destinationsList = result;
      console.log(result);
    }).add(() => {
      this.isLoading = false;
    });
  }

  onGetCountries(countryPrefix: string) {
    if (!countryPrefix) return;

    this.destinationService
      .searchCountries(countryPrefix)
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

    this.destinationService
      .searchRegions(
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
