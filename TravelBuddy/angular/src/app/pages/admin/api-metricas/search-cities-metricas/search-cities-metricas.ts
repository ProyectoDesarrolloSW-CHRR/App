import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { Component, OnInit } from '@angular/core';
import { formatDate } from '@angular/common';
import { MAX_API_METRICAS_COUNT } from 'src/app/constants';
import { MetricasCards } from '../metricas-cards/metricas-cards';
import { TableComponent, TableColumn } from 'src/app/shared/components/table/table';
import { DestinationApiSearchMetricaService, DestinationApiSearchMetricaSummaryDTO, SearchCitiesMetricaResponseDTO } from 'src/app/proxy/metricas/cities';

@Component({
  selector: 'app-search-cities-metricas',
  imports: [TableComponent, MetricasCards],
  templateUrl: './search-cities-metricas.html',
  styleUrl: './search-cities-metricas.scss'
})
export class SearchCitiesMetricas implements OnInit {
  itemsPerPage: number = MAX_API_METRICAS_COUNT;
  skipCount: number = 0;
  isLoading: boolean = false;
  totalCount: number = 0;
  response: DestinationApiSearchMetricaSummaryDTO = {
    averageResponseTimeMs: 0,
    failedSearches: 0,
    totalSearches: 0,
    searchCitiesRequests: {
      totalCount: 0,
      items: []
    }
  }
  currentPage: number = 1;
  user: any;

  columns: TableColumn<SearchCitiesMetricaResponseDTO>[] = [
    { header: 'Date', valueGetter: (metrica) => metrica.creationTime ? formatDate(metrica.creationTime, 'yyyy/MM/dd HH:mm', 'en-US') : '-' },
    { header: 'Response Time', valueGetter: (metrica) => this.transformResponseTime(metrica.responseTimeMs) ?? '-' },
    { header: 'ApiId', valueGetter: (metrica) => metrica.apiId ?? '-' },
    { header: 'City Prefix', valueGetter: (metrica) => metrica.cityPrefix ?? '-' },
    { header: 'Country', valueGetter: (metrica) => metrica.countryPrefix ?? '-' },
    { header: 'Region', valueGetter: (metrica) => metrica.regionPrefix ?? '-' },
    { header: 'Min Population', valueGetter: (metrica) => metrica.minPopulation ?? 0 },
    {
      header: 'Success',
      type: 'badge',
      badgeTextGetter: (metrica) => metrica.isSuccess ? 'Yes' : 'No',
      badgeClassGetter: (metrica) => metrica.isSuccess ? 'tb-metrica-badge tb-success' : 'tb-metrica-badge tb-error'
    }
  ];
  
  constructor(
    private config: ConfigStateService,
    private authService: AuthService,
    private destinationApiSearchMetricaService: DestinationApiSearchMetricaService
  ) {}

  ngOnInit() {
    this.user = this.config.getOne('currentUser');

    if (!this.user) {
      this.authService.navigateToLogin();
      return;
    }

    this.loadMetricaSummary();
  }

  transformResponseTime(responseTime: number) {
    return Math.round(responseTime * 100) / 100
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.performLoadMetricaSummary();
  }

  private loadMetricaSummary() {
    this.currentPage = 1;
    this.performLoadMetricaSummary();
  }

  private performLoadMetricaSummary() {
    const request: PagedAndSortedResultRequestDto = {
      maxResultCount: this.itemsPerPage,
      skipCount: (this.currentPage - 1) * this.itemsPerPage
    }

    this.isLoading = true;

    this.destinationApiSearchMetricaService.getMetricasSummaryByPagedAndSorted(request).subscribe(result => {
      this.totalCount = result.searchCitiesRequests?.totalCount ?? 0;

      this.response = {
        averageResponseTimeMs: result.averageResponseTimeMs ?? 0,
        failedSearches: result.failedSearches ?? 0,
        totalSearches: result.totalSearches ?? 0,
        searchCitiesRequests: {
          totalCount: result.searchCitiesRequests?.totalCount ?? 0,
          items: result.searchCitiesRequests?.items ?? []
        }
      }
    }).add(() => this.isLoading = false)
  }
}
