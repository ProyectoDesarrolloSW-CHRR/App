import { Routes } from '@angular/router';
import { ProfileDetails } from './profile-details/profile-details';
import { ProfileSearch } from './profile-search/profile-search';
import { profileDetailsResolver } from 'src/app/resolvers/profiles/profile-details.resolver';

export const PROFILES_ROUTES: Routes = [
  {
    path: '',
    component: ProfileSearch
  },
  {
    path: ':userName',
    component: ProfileDetails,
    resolve: {
      profileData: profileDetailsResolver
    }
  }
];