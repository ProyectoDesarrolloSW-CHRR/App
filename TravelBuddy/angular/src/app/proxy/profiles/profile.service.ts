import type { PublicProfileDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  apiName = 'Default';
  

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
  

  getProfilesByUsername = (partialUserName: string, skipCount?: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO[]>({
      method: 'GET',
      url: '/api/app/profile/profiles-by-username',
      params: { partialUserName, skipCount },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
