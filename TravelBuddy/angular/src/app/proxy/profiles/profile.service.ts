import type { PublicProfileDTO, UpdateProfileDTO } from './models';
import { RestService, Rest, EnvironmentService } from '@abp/ng.core';
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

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
      { apiName: this.apiName, ...config });

  getProfileByUserName = (userName: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO>({
      method: 'GET',
      url: '/api/app/profile/profile-by-user-name',
      params: { userName },
    },
      { apiName: this.apiName, ...config });

  getProfilesByUsername = (partialUserName: string, skipCount?: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicProfileDTO[]>({
      method: 'GET',
      url: '/api/app/profile/profiles-by-username',
      params: { partialUserName, skipCount },
    },
      { apiName: this.apiName, ...config });

  updateProfile = (input: UpdateProfileDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<UpdateProfileDTO, PublicProfileDTO>({
      method: 'PUT',
      url: '/api/app/profile',
      body: input,
    },
      { apiName: this.apiName, ...config });

  uploadProfilePhoto(file: File): Observable<void> {
    const apiUrl = this.environmentService.getApiUrl('Default');
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<void>(`${apiUrl}/api/profile/upload-photo`, formData);
  }

  constructor(
    private restService: RestService,
    private http: HttpClient,
    private environmentService: EnvironmentService,
  ) { }
}
