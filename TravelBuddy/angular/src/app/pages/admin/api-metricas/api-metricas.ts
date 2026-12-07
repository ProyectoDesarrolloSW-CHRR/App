import { Component } from '@angular/core';
import { SearchCitiesMetricas } from './search-cities-metricas/search-cities-metricas';
import { SearchEventsMetricas } from './search-events-metricas/search-events-metricas';

@Component({
  selector: 'app-api-metricas',
  imports: [SearchCitiesMetricas, SearchEventsMetricas],
  templateUrl: './api-metricas.html',
  styleUrl: './api-metricas.scss'
})
export class ApiMetricas {
  selectedTab: number = 0;

  changeSelectedTab(tab: number) {
    this.selectedTab = tab;
  }
}
