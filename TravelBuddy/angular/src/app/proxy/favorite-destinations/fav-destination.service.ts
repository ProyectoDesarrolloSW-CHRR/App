import type { CreateFavDestinationDTO, FavDestinationDTO, FavDestinationDetailDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class FavDestinationService {
  apiName = 'Default';
  

  create = (input: CreateFavDestinationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO>({
      method: 'POST',
      url: '/api/app/fav-destination',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/fav-destination/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO>({
      method: 'GET',
      url: `/api/app/fav-destination/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getDestinationInFavouriteListByDestinationId = (destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO>({
      method: 'GET',
      url: `/api/app/fav-destination/destination-in-favourite-list/${destinationId}`,
    },
    { apiName: this.apiName,...config });
  

  getFavDestinationsForUserByPagedAndSortedResultRequestDto = (pagedAndSortedResultRequestDto: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<FavDestinationDetailDTO>>({
      method: 'GET',
      url: '/api/app/fav-destination/fav-destinations-for-user',
      params: { sorting: pagedAndSortedResultRequestDto.sorting, skipCount: pagedAndSortedResultRequestDto.skipCount, maxResultCount: pagedAndSortedResultRequestDto.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<FavDestinationDTO>>({
      method: 'GET',
      url: '/api/app/fav-destination',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
