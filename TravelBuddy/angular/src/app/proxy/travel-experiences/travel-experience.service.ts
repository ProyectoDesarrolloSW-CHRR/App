import type { FilterTravelExperienceRequestDTO, FilterTravelExperiencesByUserRequestDTO, TravelExperienceAppreciationsDto, TravelExperienceDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class TravelExperienceService {
  apiName = 'Default';
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/travel-experience/${id}`,
    },
    { apiName: this.apiName,...config });
  

  filterTravelExperiencesByFilter = (filter: FilterTravelExperienceRequestDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'POST',
      url: '/api/app/travel-experience/filter-travel-experiences',
      body: filter,
    },
    { apiName: this.apiName,...config });
  

  filterTravelExperiencesForUserByFilter = (filter: FilterTravelExperiencesByUserRequestDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'POST',
      url: '/api/app/travel-experience/filter-travel-experiences-for-user',
      body: filter,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, TravelExperienceDTO>({
      method: 'GET',
      url: `/api/app/travel-experience/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'GET',
      url: '/api/app/travel-experience',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getTravelExperienceAppreciationsByDestinationId = (destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, TravelExperienceAppreciationsDto>({
      method: 'GET',
      url: `/api/app/travel-experience/travel-experience-appreciations/${destinationId}`,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
