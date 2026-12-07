import type { CountryResponseDTO, RegionResponseDTO, SearchRequestDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';
import type { DestinationDTO } from '../destinations/models';

@Injectable({
  providedIn: 'root',
})
export class GeoDBCitiesSearchService {
  apiName = 'Default';
  

  searchCitiesByRequest = (request: SearchRequestDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<DestinationDTO>>({
      method: 'POST',
      url: '/api/app/geo-dBCities-search/search-cities',
      body: request,
    },
    { apiName: this.apiName,...config });
  

  searchCityByApiIdByApiId = (apiId: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'POST',
      url: `/api/app/geo-dBCities-search/search-city-by-api-id/${apiId}`,
    },
    { apiName: this.apiName,...config });
  

  searchCountriesByCountryNamePrefix = (countryNamePrefix: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CountryResponseDTO[]>({
      method: 'POST',
      url: '/api/app/geo-dBCities-search/search-countries',
      params: { countryNamePrefix },
    },
    { apiName: this.apiName,...config });
  

  searchRegionsByCountryCodeAndRegionNamePrefix = (countryCode: string, regionNamePrefix: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, RegionResponseDTO[]>({
      method: 'POST',
      url: '/api/app/geo-dBCities-search/search-regions',
      params: { countryCode, regionNamePrefix },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
