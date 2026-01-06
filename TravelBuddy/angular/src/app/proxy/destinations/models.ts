import type { AuditedEntityDto } from '@abp/ng.core';

export interface CalificationDTO extends AuditedEntityDto<string> {
  destinationId?: string;
  userId?: string;
  rating: number;
  comment?: string;
}

export interface CityDTO {
  id: number;
  name?: string;
  country?: string;
  wikiDataId?: string;
  type?: string;
  city?: string;
  countryCode?: string;
  region?: string;
  regionCode?: string;
  regionWdId?: string;
  population: number;
  latitude: number;
  longitude: number;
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
}

export interface DestinationDTO extends AuditedEntityDto<string> {
  name?: string;
  country?: string;
  population: number;
  latitude: number;
  longitude: number;
  image?: string;
}

export interface SearchByNameRequestDTO {
  partialCityName?: string;
}

export interface SearchByNameResponseDTO {
  cities: CityDTO[];
}
