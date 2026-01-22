import type { EntityDto } from '@abp/ng.core';

export interface PublicProfileDTO extends EntityDto<string> {
  userName?: string;
}
