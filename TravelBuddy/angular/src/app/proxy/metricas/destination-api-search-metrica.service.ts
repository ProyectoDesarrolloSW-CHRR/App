import type { CreateDestinationApiSearchMetricaDTO, DestinationApiSearchMetricaSummaryDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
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
  

  createMetricaRecordByStartTimeAndIsSuccess = (startTime: string, isSuccess: boolean, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/destination-api-search-metrica/metrica-record',
      params: { startTime, isSuccess },
    },
    { apiName: this.apiName,...config });
  

  getMetricasSummary = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationApiSearchMetricaSummaryDTO>({
      method: 'GET',
      url: '/api/app/destination-api-search-metrica/metricas-summary',
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
