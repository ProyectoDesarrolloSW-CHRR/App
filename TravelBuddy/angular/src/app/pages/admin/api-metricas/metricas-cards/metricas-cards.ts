import { Component, Input } from '@angular/core';
import { BoltIcon } from 'src/app/shared/icons/bolt-icon/bolt-icon';
import { ExclamationIcon } from 'src/app/shared/icons/exclamation-icon/exclamation-icon';
import { SearchIcon } from 'src/app/shared/icons/search-icon/search-icon';

@Component({
  selector: 'app-metricas-cards',
  imports: [SearchIcon, BoltIcon, ExclamationIcon],
  templateUrl: './metricas-cards.html',
  styleUrl: './metricas-cards.scss'
})
export class MetricasCards {
  @Input() averageResponseTimeMs: number = 0;
  @Input() totalSearches: number = 0;
  @Input() failedSearches: number = 0;

  transformAvgResponseTime() {
    return Math.round(this.averageResponseTimeMs * 100) / 100;
  }

  transformWidth() {
    return Math.min((this.averageResponseTimeMs ?? 0) / 1000 * 100, 100);
  }
}
