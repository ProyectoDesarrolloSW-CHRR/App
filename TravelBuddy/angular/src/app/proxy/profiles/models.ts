import type { EntityDto } from '@abp/ng.core';

export interface PublicProfileDTO extends EntityDto<string> {
  userName?: string;
  email?: string;
  name?: string;
  surname?: string;
  profilePhoto?: string;
  byMail: boolean;
  byScreen: boolean;
  weeklySummary: boolean;
}
