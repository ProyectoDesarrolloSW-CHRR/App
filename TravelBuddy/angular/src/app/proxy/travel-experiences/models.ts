import type { AuditedEntityDto } from '@abp/ng.core';

export interface CreateUpdateTravelExperienceDTO {
  comment?: string;
  images: string[];
  destinationId: string;
}

export interface TravelExperienceDTO extends AuditedEntityDto<string> {
  userId?: string;
  destinationId?: string;
  images: TravelExperienceImageDTO[];
  comment?: string;
}

export interface TravelExperienceImageDTO extends AuditedEntityDto<string> {
  imageUrl?: string;
}
