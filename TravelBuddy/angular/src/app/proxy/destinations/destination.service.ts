import type { CountryResponseDTO, CreateUpdateDestinationDTO, DestinationDTO, RegionResponseDTO, SearchRequestDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class DestinationService {
  apiName = 'Default';
  

  create = (input: CreateUpdateDestinationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'POST',
      url: '/api/app/destination',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/destination/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'GET',
      url: `/api/app/destination/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<DestinationDTO>>({
      method: 'GET',
      url: '/api/app/destination',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: CreateUpdateDestinationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'PUT',
      url: `/api/app/destination/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });
  

  searchCities = (request: SearchRequestDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO[]>({
      method: 'POST',
      url: '/api/app/destination/search-cities',
      body: request,
    },
    { apiName: this.apiName,...config });
  

  searchCountries = (countryNamePrefix: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CountryResponseDTO[]>({
      method: 'POST',
      url: '/api/app/destination/search-countries',
      params: { countryNamePrefix },
    },
    { apiName: this.apiName,...config });
  

  searchRegions = (CountryCode: string, regionNamePrefix: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, RegionResponseDTO[]>({
      method: 'POST',
      url: '/api/app/destination/search-regions',
      params: { countryCode: CountryCode, regionNamePrefix },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
