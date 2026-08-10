import type { CreateEventApiSearchMetricaDTO, EventApiSearchMetricaSummaryDTO, SearchEventsRequestDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class EventsApiSearchMetricaService {
  apiName = 'Default';
  

  calculateResponseTimeByStartTime = (startTime: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, number>({
      method: 'POST',
      url: '/api/app/events-api-search-metrica/calculate-response-time',
      params: { startTime },
    },
    { apiName: this.apiName,...config });
  

  create = (createEventApiSearchMetricaDTO: CreateEventApiSearchMetricaDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/events-api-search-metrica',
      body: createEventApiSearchMetricaDTO,
    },
    { apiName: this.apiName,...config });
  

  createMetricaRecordByRequestAndStartTimeAndIsSuccess = (request: SearchEventsRequestDTO, startTime: string, isSuccess: boolean, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/events-api-search-metrica/metrica-record',
      params: { startTime, isSuccess },
      body: request,
    },
    { apiName: this.apiName,...config });
  

  createSearchEventRecordByLatitudeAndLongitude = (latitude: number, longitude: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SearchEventsRequestDTO>({
      method: 'POST',
      url: '/api/app/events-api-search-metrica/search-event-record',
      params: { latitude, longitude },
    },
    { apiName: this.apiName,...config });
  

  getMetricasSummaryByPagedAndSorted = (pagedAndSorted: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, EventApiSearchMetricaSummaryDTO>({
      method: 'GET',
      url: '/api/app/events-api-search-metrica/metricas-summary',
      params: { sorting: pagedAndSorted.sorting, skipCount: pagedAndSorted.skipCount, maxResultCount: pagedAndSorted.maxResultCount },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
