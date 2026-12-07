import type { EntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface AdminUpdateProfileDTO {
  name?: string;
  surname?: string;
  email?: string;
  role?: string;
}

export interface ChangePasswordDTO {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}

export interface CreateProfileDTO {
  userName: string;
  email: string;
  password: string;
  name: string;
  surname: string;
  role?: string;
}

export interface PublicProfileDTO extends EntityDto<string> {
  userName?: string;
  email?: string;
  name?: string;
  surname?: string;
  profilePhoto?: string;
  byMail: boolean;
  byScreen: boolean;
  weeklySummary: boolean;
  notificationsEnabled: boolean;
  role?: string;
}

export interface SearchProfileDTO {
  pagingAndSorting: PagedAndSortedResultRequestDto;
  partialUserName?: string;
}

export interface UpdateProfileDTO {
  name?: string;
  surname?: string;
  email?: string;
  notificationsEnabled: boolean;
  byMail: boolean;
  byScreen: boolean;
  weeklySummary: boolean;
}
