import type { EventDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable } from '@angular/core';
import type { SearchEventsRequestDTO } from '../metricas/events/models';

@Injectable({
  providedIn: 'root',
})
export class TicketMasterEventSearchService {
  apiName = 'Default';
  

  searchEvents = (searchEventsRequestDTO: SearchEventsRequestDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, EventDTO[]>({
      method: 'POST',
      url: '/api/app/ticket-master-event-search/search-events',
      body: searchEventsRequestDTO,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
