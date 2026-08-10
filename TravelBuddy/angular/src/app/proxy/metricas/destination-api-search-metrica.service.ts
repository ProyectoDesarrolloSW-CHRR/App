import type { CreateDestinationApiSearchMetricaDTO, DestinationApiSearchMetricaSummaryDTO, SearchCitiesRequestDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class DestinationApiSearchMetricaService {
  apiName = 'Default';
  

  calculateResponseTimeByStartTime = (startTime: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, number>({
      method: 'POST',
      url: '/api/app/destination-api-search-metrica/calculate-response-time',
      params: { startTime },
    },
    { apiName: this.apiName,...config });
  

  create = (createDestinationApiSearchMetricaDTO: CreateDestinationApiSearchMetricaDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/destination-api-search-metrica',
      body: createDestinationApiSearchMetricaDTO,
    },
    { apiName: this.apiName,...config });
  

  createMetricaRecordByRequestAndStartTimeAndIsSuccess = (request: SearchCitiesRequestDTO, startTime: string, isSuccess: boolean, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/destination-api-search-metrica/metrica-record',
      params: { startTime, isSuccess },
      body: request,
    },
    { apiName: this.apiName,...config });
  

  createSearchCityRecordByCityPrefixAndCountryPrefixAndRegionPrefixAndMinPopulationAndApiId = (cityPrefix: string, countryPrefix: string, regionPrefix: string, minPopulation: number, apiId: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SearchCitiesRequestDTO>({
      method: 'POST',
      url: `/api/app/destination-api-search-metrica/search-city-record/${apiId}`,
      params: { cityPrefix, countryPrefix, regionPrefix, minPopulation },
    },
    { apiName: this.apiName,...config });
  

  getMetricasSummaryByPagedAndSorted = (pagedAndSorted: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationApiSearchMetricaSummaryDTO>({
      method: 'GET',
      url: '/api/app/destination-api-search-metrica/metricas-summary',
      params: { sorting: pagedAndSorted.sorting, skipCount: pagedAndSorted.skipCount, maxResultCount: pagedAndSorted.maxResultCount },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
