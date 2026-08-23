import type { EventDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class TicketMasterEventSearchService {
  apiName = 'Default';
  

  searchEvents = (latitude: number, longitude: number, startDateTime?: string, endDateTime?: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, EventDTO[]>({
      method: 'POST',
      url: '/api/app/ticket-master-event-search/search-events',
      params: { latitude, longitude, startDateTime, endDateTime },
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
