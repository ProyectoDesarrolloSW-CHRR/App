import type { AuditedEntityDto } from '@abp/ng.core';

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
  countCalifications?: number;
}
