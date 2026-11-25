import type { AuditedEntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface CalificationAverage {
  totalCount: number;
  average: number;
  oneStarCount: number;
  twoStarCount: number;
  threeStarCount: number;
  fourStarCount: number;
  fiveStarCount: number;
}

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

export interface CreateUpdateCalificationDTO {
  destinationId: string;
  rating: number;
  comment?: string;
}
