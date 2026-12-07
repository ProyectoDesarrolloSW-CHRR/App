import { Routes } from '@angular/router';
import { DestinationDetail } from './destination-detail/destination-detail';
import { FavouriteList } from './favourite-list/favourite-list';
import { destinationDetailResolver } from 'src/app/resolvers/destinations/destination-detail.resolver';

export const DESTINATIONS_ROUTES: Routes = [
  {
    path: 'by-apiId/:apiId',
    component: DestinationDetail,
    resolve: {
      destinationData: destinationDetailResolver
    }
  },
  {
    path: 'favourite-list',
    component: FavouriteList
  }
];