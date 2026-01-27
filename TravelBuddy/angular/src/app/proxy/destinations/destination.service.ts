import type { CalificationDTO, CalificationResponseDTO, CountryResponseDTO, CreateFavDestinationDTO, CreateUpdateCalificationDTO, CreateUpdateDestinationDTO, DestinationDTO, FavDestinationDTO, RegionResponseDTO, SearchRequestDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class DestinationService {
  apiName = 'Default';
  

  addDestinationToFavListByCreateFavDestinationDTO = (createFavDestinationDTO: CreateFavDestinationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO>({
      method: 'POST',
      url: '/api/app/destination/destination-to-fav-list',
      body: createFavDestinationDTO,
    },
    { apiName: this.apiName,...config });
  

  create = (createUpdateDestinationDTO: CreateUpdateDestinationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'POST',
      url: '/api/app/destination',
      body: createUpdateDestinationDTO,
    },
    { apiName: this.apiName,...config });
  

  createCalificationByCreateUpdateCalificationDTO = (createUpdateCalificationDTO: CreateUpdateCalificationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CalificationDTO>({
      method: 'POST',
      url: '/api/app/destination/calification',
      body: createUpdateCalificationDTO,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/destination/${id}`,
    },
    { apiName: this.apiName,...config });
  

  deleteDestinationFromFavouriteListByIdFavDest = (idFavDest: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: '/api/app/destination/destination-from-favourite-list',
      params: { idFavDest },
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'GET',
      url: `/api/app/destination/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getAvgCalificationByDestinationIdByDestinationId = (destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, number>({
      method: 'GET',
      url: `/api/app/destination/avg-calification-by-destination-id/${destinationId}`,
    },
    { apiName: this.apiName,...config });
  

  getByApiId = (apiId: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'GET',
      url: `/api/app/destination/by-api-id/${apiId}`,
    },
    { apiName: this.apiName,...config });
  

  getCalificationsById = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, CalificationResponseDTO[]>({
      method: 'GET',
      url: `/api/app/destination/${id}/califications`,
    },
    { apiName: this.apiName,...config });
  

  getCalificationsCountByDestinationIdByDestinationId = (destinationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, number>({
      method: 'GET',
      url: `/api/app/destination/califications-count-by-destination-id/${destinationId}`,
    },
    { apiName: this.apiName,...config });
  

  getDestinationByApiIdFromApiByApiId = (apiId: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO>({
      method: 'GET',
      url: `/api/app/destination/destination-by-api-id-from-api/${apiId}`,
    },
    { apiName: this.apiName,...config });
  

  getDestinationFavouriteList = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO[]>({
      method: 'GET',
      url: '/api/app/destination/destination-favourite-list',
    },
    { apiName: this.apiName,...config });
  

  getDestinationFromFavListByIdFavDest = (idFavDest: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO>({
      method: 'GET',
      url: '/api/app/destination/destination-from-fav-list',
      params: { idFavDest },
    },
    { apiName: this.apiName,...config });
  

  getDestinationInFavouriteListByIdDestination = (idDestination: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO>({
      method: 'GET',
      url: '/api/app/destination/destination-in-favourite-list',
      params: { idDestination },
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<DestinationDTO>>({
      method: 'GET',
      url: '/api/app/destination',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getPopularDestinations = (maxResultCount: number = 5, config?: Partial<Rest.Config>) =>
    this.restService.request<any, DestinationDTO[]>({
      method: 'GET',
      url: '/api/app/destination/popular-destinations',
      params: { maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  mapDestinationToFavDestinationDTOByDestAndFavDestination = (dest: DestinationDTO, favDestination: FavDestinationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, FavDestinationDTO>({
      method: 'POST',
      url: '/api/app/destination/map-destination-to-fav-destination-dTO',
      body: favDestination,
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
