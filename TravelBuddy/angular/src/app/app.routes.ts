import { authGuard, permissionGuard } from '@abp/ng.core';
import { ApplicationConfig } from '@angular/core';
import { provideRouter, Routes } from '@angular/router';
import { withInMemoryScrolling } from '@angular/router';



export const APP_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./home/home.component').then(c => c.HomeComponent),
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(c => c.createRoutes()),
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(c => c.createRoutes()),
  },
  {
    path: 'tenant-management',
    loadChildren: () => import('@abp/ng.tenant-management').then(c => c.createRoutes()),
  },
  {
    path: 'setting-management',
    loadChildren: () => import('@abp/ng.setting-management').then(c => c.createRoutes()),
  },
  {
    path: 'destinations',
    loadChildren: () => import('./pages/destinations/destinations.routes').then(c => c.DESTINATIONS_ROUTES),
  },
  {
    path: 'profiles',
    loadChildren: () => import('./pages/profiles/profiles.routes').then(c => c.PROFILES_ROUTES),
  },
  {
    path: 'admin',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./pages/admin/admin-panel/admin-panel.component').then(
        c => c.AdminPanelComponent
      ),
  },
  {
    path: 'travel-experiences',
    loadComponent: () => import('./pages/travel-experiences/travel-experiences').then(c => c.TravelExperiencesPage),
  }
];

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(
      APP_ROUTES,
      withInMemoryScrolling({
        anchorScrolling: 'enabled',
        scrollPositionRestoration: 'enabled'
      })
    )
  ]
};