import type { CreateUpdateTravelExperienceDTO, TravelExperienceDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class TravelExperienceService {
  apiName = 'Default';
  

  create = (dto: CreateUpdateTravelExperienceDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, TravelExperienceDTO>({
      method: 'POST',
      url: '/api/app/travel-experience',
      body: dto,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/travel-experience/${id}`,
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
  

  getListForUserByUserId = (userId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, TravelExperienceDTO[]>({
      method: 'GET',
      url: `/api/app/travel-experience/for-user/${userId}`,
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, dto: CreateUpdateTravelExperienceDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, TravelExperienceDTO>({
      method: 'PUT',
      url: `/api/app/travel-experience/${id}`,
      body: dto,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
