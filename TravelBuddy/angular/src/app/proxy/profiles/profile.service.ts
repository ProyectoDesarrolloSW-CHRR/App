import type { AdminUpdateProfileDTO, ChangePasswordDTO, CreateProfileDTO, PublicProfileDTO, SearchProfileDTO, UpdateProfileDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  apiName = 'Default';
  

  adminUpdateUser = (userId: string, input: AdminUpdateProfileDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO>({
      method: 'POST',
      url: `/api/app/profile/admin-update-user/${userId}`,
      body: input,
    },
    { apiName: this.apiName,...config });
  

  changePassword = (input: ChangePasswordDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/profile/change-password',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  create = (input: CreateProfileDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO>({
      method: 'POST',
      url: '/api/app/profile',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  deleteAccount = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: '/api/app/profile/account',
    },
    { apiName: this.apiName,...config });
  

  getProfile = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO>({
      method: 'GET',
      url: `/api/app/profile/${id}/profile`,
    },
    { apiName: this.apiName,...config });
  

  getProfileByUserName = (userName: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO>({
      method: 'GET',
      url: '/api/app/profile/profile-by-user-name',
      params: { userName },
    },
    { apiName: this.apiName,...config });
  

  getProfilesByUsername = (searchProfileDTO: SearchProfileDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<PublicProfileDTO>>({
      method: 'GET',
      url: '/api/app/profile/profiles-by-username',
      params: { ["PagingAndSorting.Sorting"]: searchProfileDTO.pagingAndSorting.sorting, ["PagingAndSorting.SkipCount"]: searchProfileDTO.pagingAndSorting.skipCount, ["PagingAndSorting.MaxResultCount"]: searchProfileDTO.pagingAndSorting.maxResultCount, partialUserName: searchProfileDTO.partialUserName },
    },
    { apiName: this.apiName,...config });
  

  update = (input: UpdateProfileDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO>({
      method: 'PUT',
      url: '/api/app/profile',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  updatePreferencesByNotificationsEnabledAndByMailAndByScreenAndWeekly = (notificationsEnabled: boolean, byMail: boolean, byScreen: boolean, weekly: boolean, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'PUT',
      url: '/api/app/profile/preferences',
      params: { notificationsEnabled, byMail, byScreen, weekly },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
