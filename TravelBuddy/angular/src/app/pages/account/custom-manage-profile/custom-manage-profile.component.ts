import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfigStateService } from '@abp/ng.core';
import { CustomChangePasswordComponent } from '../custom-change-password/custom-change-password.component';
import { CustomPersonalSettingsComponent } from '../custom-personal-settings/custom-personal-settings.component';
import { CustomDeleteAccountComponent } from '../custom-delete-account/custom-delete-account.component';

@Component({
  selector: 'app-custom-manage-profile',
  standalone: true,
  imports: [
    CommonModule,
    CustomChangePasswordComponent,
    CustomPersonalSettingsComponent,
    CustomDeleteAccountComponent,
  ],
  templateUrl: './custom-manage-profile.component.html',
  styleUrls: ['./custom-manage-profile.component.scss'],
})
export class CustomManageProfileComponent implements OnInit {
  selectedTab = 0;
  hideChangePasswordTab = false;
  currentUser: any;

  constructor(private configState: ConfigStateService) {}

  ngOnInit(): void {
    this.currentUser = this.configState.getOne('currentUser');
    this.hideChangePasswordTab = this.currentUser?.isExternal ?? false;
    if (this.hideChangePasswordTab) {
      this.selectedTab = 1;
    }
  }
}
