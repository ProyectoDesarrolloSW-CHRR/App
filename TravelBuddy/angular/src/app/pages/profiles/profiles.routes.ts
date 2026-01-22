import { Routes } from '@angular/router';
import { ProfileDetails } from './profile-details/profile-details';

export const PROFILES_ROUTES: Routes = [
  {
    path: ':userName',
    component: ProfileDetails
  }
];