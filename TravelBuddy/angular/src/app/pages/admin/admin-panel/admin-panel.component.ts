import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminUserManagementComponent } from '../admin-user-management/admin-user-management.component';
import { ApiMetricas } from '../api-metricas/api-metricas';
import { AdminSidebar, SidebarItem } from 'src/app/shared/components/admin-sidebar/admin-sidebar';

@Component({
  selector: 'app-admin-panel',
  standalone: true,
  imports: [
    CommonModule,
    AdminUserManagementComponent,
    ApiMetricas,
    AdminSidebar
  ],
  templateUrl: './admin-panel.component.html',
  styleUrls: ['./admin-panel.component.scss'],
})
export class AdminPanelComponent {
  selectedTab = 'users';

  sidebarItems: SidebarItem[] = [
    { id: 'users', title: 'User Management' },
    { id: 'metrics', title: 'API Metrics' }
  ];
}
