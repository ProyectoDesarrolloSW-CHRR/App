import { Routes } from '@angular/router';
import { DestinationDetail } from './destination-detail/destination-detail';
import { FavouriteList } from './favourite-list/favourite-list';

export const DESTINATIONS_ROUTES: Routes = [
  {
    path: 'by-apiId/:apiId',
    component: DestinationDetail
  },
  {
    path: 'favourite-list',
    component: FavouriteList
  }
];