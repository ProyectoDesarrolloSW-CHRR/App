import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { Component, OnInit } from '@angular/core';
import { formatDate } from '@angular/common';
import { MAX_API_METRICAS_COUNT } from 'src/app/constants';
import { TableComponent, TableColumn } from 'src/app/shared/components/table/table';
import { MetricasCards } from '../metricas-cards/metricas-cards';
import { EventApiSearchMetricaSummaryDTO, EventsApiSearchMetricaService, SearchEventsMetricaResponseDTO } from 'src/app/proxy/metricas/events';

@Component({
  selector: 'app-search-events-metricas',
  imports: [TableComponent, MetricasCards],
  templateUrl: './search-events-metricas.html',
  styleUrl: './search-events-metricas.scss'
})
export class SearchEventsMetricas implements OnInit {
  itemsPerPage: number = MAX_API_METRICAS_COUNT;
  skipCount: number = 0;
  isLoading: boolean = false;
  totalCount: number = 0;
  response: EventApiSearchMetricaSummaryDTO = {
    averageResponseTimeMs: 0,
    failedSearches: 0,
    totalSearches: 0,
    searchEventsRequests: {
      totalCount: 0,
      items: []
    }
  }
  currentPage: number = 1;
  user: any;

  columns: TableColumn<SearchEventsMetricaResponseDTO>[] = [
    { header: 'Date', valueGetter: (metrica) => metrica.creationTime ? formatDate(metrica.creationTime, 'yyyy/MM/dd HH:mm', 'en-US') : '-' },
    { header: 'Response Time', valueGetter: (metrica) => this.transformResponseTime(metrica.responseTimeMs) ?? '-' },
    { header: 'Latitude', valueGetter: (metrica) => metrica.latitude ?? '-' },
    { header: 'Longitude', valueGetter: (metrica) => metrica.longitude ?? '-' },
    { header: 'Start Date', valueGetter: (metrica) => metrica.startDate ? formatDate(metrica.startDate, 'yyyy/MM/dd HH:mm', 'en-US') : '-' },
    { header: 'End Date', valueGetter: (metrica) => metrica.endDate ? formatDate(metrica.endDate, 'yyyy/MM/dd HH:mm', 'en-US') : '-'},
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
    private eventsApiSearchMetricaService: EventsApiSearchMetricaService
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

    this.eventsApiSearchMetricaService.getMetricasSummaryByPagedAndSorted(request).subscribe(result => {
      this.totalCount = result.searchEventsRequests?.totalCount ?? 0;

      this.response = {
        averageResponseTimeMs: result.averageResponseTimeMs ?? 0,
        failedSearches: result.failedSearches ?? 0,
        totalSearches: result.totalSearches ?? 0,
        searchEventsRequests: {
          totalCount: result.searchEventsRequests?.totalCount ?? 0,
          items: result.searchEventsRequests?.items ?? []
        }
      }
    }).add(() => this.isLoading = false)
  }
}
