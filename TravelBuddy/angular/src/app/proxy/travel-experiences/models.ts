import type { AuditedEntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import type { Appreciation } from './appreciation.enum';

export interface FilterTravelExperienceRequestDTO {
  pagingAndSorting: PagedAndSortedResultRequestDto;
  destinationId?: string;
  keyWord?: string;
  appreciation?: Appreciation;
}

export interface FilterTravelExperiencesByUserRequestDTO {
  userId?: string;
  pagingAndSorting: PagedAndSortedResultRequestDto;
  appreciation?: Appreciation;
  keyWord?: string;
}

export interface KeyWordDTO extends AuditedEntityDto<string> {
  word?: string;
}

export interface TravelExperienceAppreciationsDto {
  positive: number;
  neutral: number;
  negative: number;
}

export interface TravelExperienceDTO extends AuditedEntityDto<string> {
  userId?: string;
  destinationId?: string;
  appreciation: number;
  images: TravelExperienceImageDTO[];
  keyWords: KeyWordDTO[];
  comment?: string;
}

export interface TravelExperienceImageDTO extends AuditedEntityDto<string> {
  imageUrl?: string;
}
