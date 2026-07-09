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

export interface UpdateProfileDTO {
  name?: string;
  surname?: string;
  email?: string;
  byMail: boolean;
  byScreen: boolean;
  weeklySummary: boolean;
}
