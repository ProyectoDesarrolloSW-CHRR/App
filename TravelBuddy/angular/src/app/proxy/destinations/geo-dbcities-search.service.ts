import type { SearchByNameRequestDTO, SearchByNameResponseDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class GeoDBCitiesSearchService {
  apiName = 'Default';
  

  searchCitiesByRequest = (request: SearchByNameRequestDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, SearchByNameResponseDTO>({
      method: 'POST',
      url: '/api/app/geo-dBCities-search/search-cities',
      body: request,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
