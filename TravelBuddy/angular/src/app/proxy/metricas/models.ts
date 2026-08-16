import type { PagedResultDto } from '@abp/ng.core';

export interface CreateDestinationApiSearchMetricaDTO {
  searchCitiesRequest: SearchCitiesRequestDTO;
  responseTimeMs: number;
  isSuccess: boolean;
}

export interface CreateEventApiSearchMetricaDTO {
  searchEventsRequest: SearchEventsRequestDTO;
  responseTimeMs: number;
  isSuccess: boolean;
}

export interface DestinationApiSearchMetricaSummaryDTO {
  averageResponseTimeMs: number;
  totalSearches: number;
  failedSearches: number;
  searchCitiesRequests: PagedResultDto<SearchCitiesMetricaResponseDTO>;
}

export interface EventApiSearchMetricaSummaryDTO {
  averageResponseTimeMs: number;
  totalSearches: number;
  failedSearches: number;
  searchEventsRequests: PagedResultDto<SearchEventsMetricaResponseDTO>;
}

export interface SearchCitiesMetricaResponseDTO {
  responseTimeMs: number;
  isSuccess: boolean;
  creationTime?: string;
  cityPrefix?: string;
  countryPrefix?: string;
  regionPrefix?: string;
  minPopulation?: number;
  apiId?: number;
}

export interface SearchCitiesRequestDTO {
  cityPrefix?: string;
  countryPrefix?: string;
  regionPrefix?: string;
  minPopulation?: number;
  apiId?: number;
}

export interface SearchEventsMetricaResponseDTO {
  responseTimeMs: number;
  creationTime?: string;
  isSuccess: boolean;
  latitude: number;
  longitude: number;
}

export interface SearchEventsRequestDTO {
  latitude: number;
  longitude: number;
}
