import type { Appreciation } from './appreciation.enum';
import type { TravelExperienceDTO } from './models';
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
  

  filterTravelExperiencesByInputAndKeyWordAndAppreciation = (input: PagedAndSortedResultRequestDto, keyWord: string, appreciation: Appreciation, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'POST',
      url: '/api/app/travel-experience/filter-travel-experiences',
      params: { keyWord, appreciation },
      body: input,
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
  

  getListForUserByInputAndUserId = (input: PagedAndSortedResultRequestDto, userId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'GET',
      url: `/api/app/travel-experience/for-user/${userId}`,
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getTravelExperiencesByDestinationIdByInputAndDestinationId = (input: PagedAndSortedResultRequestDto, destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'GET',
      url: `/api/app/travel-experience/travel-experiences-by-destination-id/${destinationId}`,
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
