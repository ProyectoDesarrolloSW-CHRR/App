import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface CountryResponseDTO {
  code?: string;
  name?: string;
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
