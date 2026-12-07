import type { CreateUpdateTravelExperienceForm } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';
import type { IFormFile } from '../microsoft/asp-net-core/http/models';
import type { IActionResult } from '../microsoft/asp-net-core/mvc/models';
import type { TravelExperienceDTO } from '../travel-experiences/models';

@Injectable({
  providedIn: 'root',
})
export class TravelExperienceService {
  apiName = 'Default';
  

  createByForm = (form: CreateUpdateTravelExperienceForm, config?: Partial<Rest.Config>) =>
    this.restService.request<any, TravelExperienceDTO>({
      method: 'POST',
      url: '/api/travel-experience',
      body: form.files,
    },
    { apiName: this.apiName,...config });
  

  getImageByTravelExperienceIdAndImageId = (travelExperienceId: string, imageId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, IActionResult>({
      method: 'GET',
      url: `/api/travel-experience/${travelExperienceId}/images/${imageId}`,
    },
    { apiName: this.apiName,...config });
  

  updateByIdAndForm = (id: string, form: CreateUpdateTravelExperienceForm, config?: Partial<Rest.Config>) =>
    this.restService.request<any, TravelExperienceDTO>({
      method: 'PUT',
      url: `/api/travel-experience/${id}`,
      body: form.files,
    },
    { apiName: this.apiName,...config });
  

  uploadImagesByTravelExperienceIdAndFiles = (travelExperienceId: string, files: IFormFile[], config?: Partial<Rest.Config>) =>
    this.restService.request<any, IActionResult>({
      method: 'POST',
      url: `/api/travel-experience/${travelExperienceId}/upload-images`,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
