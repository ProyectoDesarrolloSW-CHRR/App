import { Component, inject, OnInit } from '@angular/core';
import { AuthService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { CountryResponseDTO, DestinationDTO, DestinationService, RegionResponseDTO } from '../proxy/destinations';
import { CitySearchForm, CitySearchFormModel } from '../city-search-form/city-search-form';
import { DestinationsList } from '../destinations-list/destinations-list';
import { MAX_RESULT_COUNTS } from '../constants';
import { FloatingNotification } from '../shared/components/floating-notification/floating-notification';
import { NotificationResponseDTO } from '../proxy/notifications';
import { NotificationRealtimeService, WeeklySummaryReady } from '../shared/services/notification-realtime-service';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  imports: [CitySearchForm, DestinationsList, FloatingNotification]
})
export class HomeComponent implements OnInit {
  destinationsList: DestinationDTO[] = [];
  countriesList: CountryResponseDTO[] = [];
  regionsList: RegionResponseDTO[] = [];
  isLoading: boolean = false;
  isLoadingRegions: boolean = false;
  isLoadingCountries: boolean = false;

  totalCount: number = 0;
  currentPage: number = 1;
  itemsPerPage: number = MAX_RESULT_COUNTS;
  lastSearchParams: CitySearchFormModel | null = null;

  floatingNotification: NotificationResponseDTO | WeeklySummaryReady | null = null;

  constructor(
    private destinationService: DestinationService,
    private notificationRealtimeService: NotificationRealtimeService
  ) 
  {}

  async ngOnInit() {
    if (!this.hasLoggedIn) this.login();
    this.loadPopularDestinations();

    this.notificationRealtimeService.notification$.subscribe(notification => {
      this.floatingNotification = notification;

      setTimeout(() => {
        this.floatingNotification = null;
      }, 3000)
    })

    this.notificationRealtimeService.weeklySummary$.subscribe(not => {
      this.floatingNotification = not;

      setTimeout(() => {
        this.floatingNotification = null;
      }, 3000);
    });

    await this.notificationRealtimeService.start();
  }

  private loadPopularDestinations() {
    this.isLoading = true;
    const pagedRequest : PagedAndSortedResultRequestDto = {
      skipCount: (this.currentPage - 1) * this.itemsPerPage,
      maxResultCount: this.itemsPerPage
    }

    this.destinationService.getPopularDestinations(pagedRequest).subscribe(dest => {
      this.destinationsList = dest?.items ?? [];
      this.totalCount = dest?.totalCount ?? 0;
    }).add(() => {
      this.isLoading = false;
    });
  }

  onCitySearch(event: CitySearchFormModel) {
    if (event === this.lastSearchParams) return

    this.lastSearchParams = event;
    this.currentPage = 1;
    this.performSearch();
  }

  onPageChange(page: number) {
    this.currentPage = page;
    if (this.lastSearchParams) {
      this.performSearch();
    } else {
      this.loadPopularDestinations();
    }
  }

  private performSearch() {
    if (this.isLoading || !this.lastSearchParams) return;

    const { namePrefix, region, country, minPopulation } = this.lastSearchParams;
    this.isLoading = true;

    this.destinationService.searchCities({
      pagingAndSorting: {
        maxResultCount: this.itemsPerPage,
        skipCount: (this.currentPage - 1) * this.itemsPerPage
      },
      partialCityName: namePrefix,
      region,
      country,
      minPopulation,
    }).subscribe((result) => {
      this.destinationsList = result?.items ?? [];
      this.totalCount = result?.totalCount ?? 0;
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
