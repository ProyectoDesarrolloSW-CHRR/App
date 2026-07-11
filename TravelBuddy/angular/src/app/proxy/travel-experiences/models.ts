import type { Appreciation } from './appreciation.enum';
import type { AuditedEntityDto } from '@abp/ng.core';

export interface CreateUpdateTravelExperienceDTO {
  comment?: string;
  appreciation: Appreciation;
  images: string[];
  keyWords: string[];
  destinationId: string;
}

export interface KeyWordDTO extends AuditedEntityDto<string> {
  word?: string;
}

export interface TravelExperienceDTO extends AuditedEntityDto<string> {
  userId?: string;
  destinationId?: string;
  appreciationText?: string;
  images: TravelExperienceImageDTO[];
  keyWords: KeyWordDTO[];
  comment?: string;
}

export interface TravelExperienceImageDTO extends AuditedEntityDto<string> {
  imageUrl?: string;
}
