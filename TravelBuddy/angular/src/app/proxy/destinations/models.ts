import type { AuditedEntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface CalificationDTO extends AuditedEntityDto<string> {
  destinationId?: string;
  userId?: string;
  rating: number;
  comment?: string;
}

export interface CalificationResponseDTO {
  calification: CalificationDTO;
  userName?: string;
}

export interface CalificationsRequestDTO {
  pagingAndSorting: PagedAndSortedResultRequestDto;
  destinationId?: string;
}

export interface CountryResponseDTO {
  code?: string;
  name?: string;
}

export interface CreateFavDestinationDTO {
  destinationId: string;
}

export interface CreateUpdateCalificationDTO {
  destinationId: string;
  rating: number;
  comment?: string;
}

export interface CreateUpdateDestinationDTO {
  name: string;
  country: string;
  population: number;
  latitude: number;
  longitude: number;
  image: string;
  apiId: number;
}

export interface DestinationDTO extends AuditedEntityDto<string> {
  name?: string;
  country?: string;
  population: number;
  latitude: number;
  longitude: number;
  image?: string;
  apiId: number;
  avgCalification?: number;
  countCalifications: number;
}

export interface FavDestinationDTO extends AuditedEntityDto<string> {
  destination: DestinationDTO;
  userId?: string;
}

export interface RegionResponseDTO {
  isoCode?: string;
  name?: string;
}

export interface SearchRequestDTO {
  pagingAndSorting: PagedAndSortedResultRequestDto;
  partialCityName?: string;
  country?: string;
  region?: string;
  minPopulation?: number;
}
