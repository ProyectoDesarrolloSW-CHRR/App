import type { Appreciation } from './appreciation.enum';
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
  

  filterTravelExperiencesByAppreciationByPagedAndSortedResultRequestDtoAndAppreciation = (pagedAndSortedResultRequestDto: PagedAndSortedResultRequestDto, appreciation: Appreciation, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'POST',
      url: '/api/app/travel-experience/filter-travel-experiences-by-appreciation',
      params: { appreciation },
      body: pagedAndSortedResultRequestDto,
    },
    { apiName: this.apiName,...config });
  

  filterTravelExperiencesByKeywordByPagedAndSortedResultRequestDtoAndKeyWord = (pagedAndSortedResultRequestDto: PagedAndSortedResultRequestDto, keyWord: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'POST',
      url: '/api/app/travel-experience/filter-travel-experiences-by-keyword',
      params: { keyWord },
      body: pagedAndSortedResultRequestDto,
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
  

  getListForUserByPagedAndSortedResultRequestDtoAndUserId = (pagedAndSortedResultRequestDto: PagedAndSortedResultRequestDto, userId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'GET',
      url: `/api/app/travel-experience/for-user/${userId}`,
      params: { sorting: pagedAndSortedResultRequestDto.sorting, skipCount: pagedAndSortedResultRequestDto.skipCount, maxResultCount: pagedAndSortedResultRequestDto.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getTravelExperiencesByDestinationIdByPagedAndSortedResultRequestDtoAndDestinationId = (pagedAndSortedResultRequestDto: PagedAndSortedResultRequestDto, destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<TravelExperienceDTO>>({
      method: 'GET',
      url: `/api/app/travel-experience/travel-experiences-by-destination-id/${destinationId}`,
      params: { sorting: pagedAndSortedResultRequestDto.sorting, skipCount: pagedAndSortedResultRequestDto.skipCount, maxResultCount: pagedAndSortedResultRequestDto.maxResultCount },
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
