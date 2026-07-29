import { Injectable } from '@angular/core';
import { Rest, RestService } from '@abp/ng.core';
import { TravelExperienceDTO } from 'src/app/proxy/travel-experiences';
import { environment } from 'src/environments/environment';

export interface CreateUpdateTravelExperienceForm {
    comment?: string;
    appreciation: number;
    destinationId: string;
    keyWords: string[];
    files: File[];
    existingImageIds?: string[];
}
@Injectable({
    providedIn: 'root',
})
export class TravelExperienceCustomService {

    private readonly apiName = 'Default';

    constructor(
        private readonly restService: RestService
    ) {}

    create(form: CreateUpdateTravelExperienceForm, config?: Partial<Rest.Config>) {
        const formData = this.buildFormData(form);

        return this.restService.request<any, TravelExperienceDTO>(
            {
                method: 'POST',
                url: '/api/travel-experience',
                body: formData,
            },
            { apiName: this.apiName,...config }
        );
    }

    update(id: string, form: CreateUpdateTravelExperienceForm, config?: Partial<Rest.Config>) {
        const formData = this.buildFormData(form);

        return this.restService.request<any, TravelExperienceDTO>(
            {
                method: 'PUT',
                url: `/api/travel-experience/${id}`,
                body: formData,
            },
            { apiName: this.apiName,...config }
        );
    }

    private buildFormData(form: CreateUpdateTravelExperienceForm): FormData {
        const formData = new FormData();

        if (form.comment?.trim()) formData.append('Comment', form.comment.trim());

        formData.append('Appreciation', form.appreciation.toString());
        formData.append('DestinationId', form.destinationId);

        for (const keyWord of form.keyWords) {
            formData.append('KeyWords', keyWord);
        }

        for (const file of form.files) {
            formData.append('Files', file, file.name);
        }
        
        for (const imageId of form.existingImageIds ?? []) {
            formData.append('ExistingImageIds', imageId);
        }

        return formData;
    }
}