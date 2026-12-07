import type { AuditedEntityDto } from '@abp/ng.core';
import type { DestinationDTO } from '../destinations/models';

export interface CreateFavDestinationDTO {
  destinationId: string;
}

export interface FavDestinationDTO extends AuditedEntityDto<string> {
  destinationId?: string;
  userId?: string;
}

export interface FavDestinationDetailDTO extends AuditedEntityDto<string> {
  destination: DestinationDTO;
  userId?: string;
}
