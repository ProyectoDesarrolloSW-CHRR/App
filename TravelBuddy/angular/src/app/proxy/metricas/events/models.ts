import type { PagedResultDto } from '@abp/ng.core';

export interface CreateEventApiSearchMetricaDTO {
  searchEventsRequest: SearchEventsRequestDTO;
  responseTimeMs: number;
  isSuccess: boolean;
}

export interface EventApiSearchMetricaSummaryDTO {
  averageResponseTimeMs: number;
  totalSearches: number;
  failedSearches: number;
  searchEventsRequests: PagedResultDto<SearchEventsMetricaResponseDTO>;
}

export interface SearchEventsMetricaResponseDTO {
  responseTimeMs: number;
  creationTime?: string;
  isSuccess: boolean;
  latitude: number;
  longitude: number;
  startDate?: string;
  endDate?: string;
}

export interface SearchEventsRequestDTO {
  latitude: number;
  longitude: number;
  startDate?: string;
  endDate?: string;
}
