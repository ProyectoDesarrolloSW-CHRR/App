import { Routes } from '@angular/router';
import { DestinationDetail } from './destination-detail/destination-detail';

export const DESTINATIONS_ROUTES: Routes = [
  {
    path: ':apiId',
    component: DestinationDetail
  }
];