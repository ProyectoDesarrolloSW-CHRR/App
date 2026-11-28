import { Component, OnInit } from '@angular/core';
import { CustomChangePasswordComponent } from '../custom-change-password/custom-change-password.component';
import { CustomPersonalSettingsComponent } from '../custom-personal-settings/custom-personal-settings.component';
import { CustomDeleteAccountComponent } from '../custom-delete-account/custom-delete-account.component';
import { AdminSidebar, SidebarItem } from 'src/app/shared/components/admin-sidebar/admin-sidebar';

@Component({
  selector: 'app-custom-manage-profile',
  standalone: true,
  imports: [
    AdminSidebar,
    CustomChangePasswordComponent,
    CustomPersonalSettingsComponent,
    CustomDeleteAccountComponent,
  ],
  templateUrl: './custom-manage-profile.component.html',
  styleUrls: ['./custom-manage-profile.component.scss'],
})
export class CustomManageProfileComponent implements OnInit {
  selectedTab = 'password';
  hideChangePasswordTab = false;
  currentUser: any;

  sidebarItems: SidebarItem[] = [];

  constructor() {}

  ngOnInit(): void {
    this.sidebarItems = [
      { id: 'password', title: 'Change Password' },
      { id: 'personal', title: 'Personal Settings' },
      { id: 'delete', title: 'Delete Account' },
    ];

    if (this.hideChangePasswordTab) {
      this.selectedTab = 'personal';
    }
  }
}