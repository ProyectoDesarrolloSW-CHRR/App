import { provideAbpCore, withOptions, ReplaceableComponentsService } from '@abp/ng.core';
import { provideAbpOAuth } from '@abp/ng.oauth';
import { provideSettingManagementConfig } from '@abp/ng.setting-management/config';
import { provideFeatureManagementConfig } from '@abp/ng.feature-management';
import { provideAbpThemeShared, } from '@abp/ng.theme.shared';
import { provideIdentityConfig } from '@abp/ng.identity/config';
import { provideAccountConfig } from '@abp/ng.account/config';
import { provideTenantManagementConfig } from '@abp/ng.tenant-management/config';
import { registerLocale } from '@abp/ng.core/locale';
import { eThemeLeptonXComponents, provideThemeLeptonX } from '@abp/ng.theme.lepton-x';
import { provideSideMenuLayout } from '@abp/ng.theme.lepton-x/layouts';
import { provideAccountLayout } from '@abp/ng.theme.lepton-x/account';
import { provideLogo, withEnvironmentOptions } from "@volo/ngx-lepton-x.core";
import { APP_INITIALIZER, ApplicationConfig, inject } from '@angular/core';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideRouter } from '@angular/router';
import { environment } from '../environments/environment';
import { APP_ROUTES } from './app.routes';
import { APP_ROUTE_PROVIDER } from './route.provider';
import { CustomPersonalSettingsComponent } from './pages/account/custom-personal-settings/custom-personal-settings.component';
import { CustomChangePasswordComponent } from './pages/account/custom-change-password/custom-change-password.component';
import { CustomManageProfileComponent } from './pages/account/custom-manage-profile/custom-manage-profile.component';
import { CustomLayout } from './shared/layouts/custom-layout/custom-layout';
import { CustomAccountLayout } from './shared/layouts/custom-account-layout/custom-account-layout';
import { LoginForm } from './shared/components/login-form/login-form';

function replaceAccountComponents() {
  return () => {
    const replaceableComponents = inject(ReplaceableComponentsService);
    replaceableComponents.add({
      key: 'Account.LoginComponent',
      component: LoginForm,
    });
    replaceableComponents.add({
      key: 'Account.PersonalSettingsComponent',
      component: CustomPersonalSettingsComponent,
    });
    replaceableComponents.add({
      key: 'Account.ChangePasswordComponent',
      component: CustomChangePasswordComponent,
    });
    replaceableComponents.add({
      key: 'Account.ManageProfileComponent',
      component: CustomManageProfileComponent,
    });
    replaceableComponents.add({
      key: eThemeLeptonXComponents.ApplicationLayout,
      component: CustomLayout,
    });
    replaceableComponents.add({
      key: eThemeLeptonXComponents.AccountLayout,
      component: CustomAccountLayout,
    });
  };
}

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(APP_ROUTES),
    APP_ROUTE_PROVIDER,
    provideAnimations(),
    provideAbpCore(
      withOptions({
        environment,
        registerLocaleFn: registerLocale(),
      }),
    ),
    provideAbpOAuth(),
    provideIdentityConfig(),
    provideSettingManagementConfig(),
    provideFeatureManagementConfig(),
    provideThemeLeptonX(),
    provideSideMenuLayout(),
    provideAccountLayout(),
    provideLogo(withEnvironmentOptions(environment)),
    provideAccountConfig(),
    provideTenantManagementConfig(),
    provideAbpThemeShared(),
    {
      provide: APP_INITIALIZER,
      useFactory: replaceAccountComponents,
      multi: true,
    },
  ]
};

