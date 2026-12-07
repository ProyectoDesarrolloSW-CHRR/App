import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { DestinationDTO, DestinationService } from '../proxy/destinations';
import { CitySearchForm, CitySearchFormModel } from './components/city-search-form/city-search-form';
import { DestinationsList } from './components/destinations-list/destinations-list';
import { MAX_RESULT_COUNTS } from '../constants';
import { FloatingNotification } from '../shared/components/floating-notification/floating-notification';
import { NotificationResponseDTO } from '../proxy/notifications';
import { NotificationRealtimeService, WeeklySummaryReady } from '../shared/services/notification-realtime-service';
import { CountryResponseDTO, RegionResponseDTO } from '../proxy/search-cities';
import { Loader } from '../shared/components/loader/loader';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  imports: [CitySearchForm, DestinationsList, FloatingNotification, Loader]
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
  lastSearchWasExecuted: boolean | null = null;

  floatingNotification: NotificationResponseDTO | WeeklySummaryReady | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private destinationService: DestinationService,
    private notificationRealtimeService: NotificationRealtimeService
  ) {}

  async ngOnInit() {
    if (!this.hasLoggedIn) {
      this.login();
      return;
    }

    this.route.queryParams.subscribe(params => {
      const namePrefix = params['city'] || '';
      const country = params['country'] || '';
      const region = params['region'] || '';
      const minPopulation = params['minPopulation'] ? Number(params['minPopulation']) : 0;
      const isSearch = params['search'] === 'true';

      const newSearchModel: CitySearchFormModel = {
        namePrefix,
        country,
        region,
        minPopulation
      };

      if (this.isSameSearch(this.lastSearchParams, newSearchModel) && this.lastSearchWasExecuted === isSearch) return;

      this.lastSearchParams = newSearchModel;
      this.lastSearchWasExecuted = isSearch;
      this.currentPage = 1;

      if (isSearch) {
        this.performSearch();
      } else {
        this.loadPopularDestinations();
      }
    });

    this.notificationRealtimeService.notification$.subscribe(notification => {
      this.floatingNotification = notification;

      setTimeout(() => {
        this.floatingNotification = null;
      }, 3000);
    });

    this.notificationRealtimeService.weeklySummary$.subscribe(not => {
      this.floatingNotification = not;

      setTimeout(() => {
        this.floatingNotification = null;
      }, 3000);
    });

    await this.notificationRealtimeService.start();
  }

  private isSameSearch(a: CitySearchFormModel | null, b: CitySearchFormModel): boolean {
    if (!a) return false;
    return (
      (a.namePrefix || '') === (b.namePrefix || '') &&
      (a.country || '') === (b.country || '') &&
      (a.region || '') === (b.region || '') &&
      Number(a.minPopulation || 0) === Number(b.minPopulation || 0)
    );
  }

  private loadPopularDestinations() {
    this.isLoading = true;
    const pagedRequest: PagedAndSortedResultRequestDto = {
      skipCount: (this.currentPage - 1) * this.itemsPerPage,
      maxResultCount: this.itemsPerPage
    };

    this.destinationService.getPopularDestinations(pagedRequest).subscribe(dest => {
      this.destinationsList = dest?.items ?? [];
      this.totalCount = dest?.totalCount ?? 0;
    }).add(() => {
      this.isLoading = false;
    });
  }

  onCitySearch(event: CitySearchFormModel) {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {
        search: true,
        city: event.namePrefix || null,
        country: event.country || null,
        region: event.region || null,
        minPopulation: event.minPopulation ? event.minPopulation : null
      }
    });
  }

  onPageChange(page: number) {
    this.currentPage = page;

    if (this.lastSearchWasExecuted) {
      this.performSearch();
    } else {
      this.loadPopularDestinations();
    }
  }

  private performSearch() {
    if (!this.lastSearchParams) return;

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
    return this.authService.isAuthenticated;
  }

  login() {
    this.authService.navigateToLogin();
  }
}
