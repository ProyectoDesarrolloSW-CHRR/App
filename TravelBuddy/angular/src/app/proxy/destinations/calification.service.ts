import type { CalificationDTO, CalificationsRequestDTO, CreateUpdateCalificationDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class CalificationService {
  apiName = 'Default';
  

  create = (input: CreateUpdateCalificationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CalificationDTO>({
      method: 'POST',
      url: '/api/app/calification',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/calification/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CalificationDTO>({
      method: 'GET',
      url: `/api/app/calification/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getAvgCalificationByDestinationId = (destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, number>({
      method: 'GET',
      url: `/api/app/calification/avg-calification/${destinationId}`,
    },
    { apiName: this.apiName,...config });
  

  getCalificationsByDestinationId = (calificationsRequestDTO: CalificationsRequestDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<CalificationDTO>>({
      method: 'GET',
      url: '/api/app/calification/califications-by-destination-id',
      params: { ["PagingAndSorting.Sorting"]: calificationsRequestDTO.pagingAndSorting.sorting, ["PagingAndSorting.SkipCount"]: calificationsRequestDTO.pagingAndSorting.skipCount, ["PagingAndSorting.MaxResultCount"]: calificationsRequestDTO.pagingAndSorting.maxResultCount, destinationId: calificationsRequestDTO.destinationId },
    },
    { apiName: this.apiName,...config });
  

  getCalificationsCountByDestinationId = (destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, number>({
      method: 'GET',
      url: `/api/app/calification/califications-count/${destinationId}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<CalificationDTO>>({
      method: 'GET',
      url: '/api/app/calification',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getListForUserByInput = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<CalificationDTO>>({
      method: 'GET',
      url: '/api/app/calification/for-user',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: CreateUpdateCalificationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CalificationDTO>({
      method: 'PUT',
      url: `/api/app/calification/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
