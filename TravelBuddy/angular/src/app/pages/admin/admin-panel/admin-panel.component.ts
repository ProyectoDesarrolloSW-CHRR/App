import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminUserManagementComponent } from '../admin-user-management/admin-user-management.component';
import { ApiMetricas } from '../api-metricas/api-metricas';

@Component({
  selector: 'app-admin-panel',
  standalone: true,
  imports: [CommonModule, AdminUserManagementComponent, ApiMetricas],
  templateUrl: './admin-panel.component.html',
  styleUrls: ['./admin-panel.component.scss'],
})
export class AdminPanelComponent {
  selectedTab = 0;

  changeSelectedTab(tab: number) {
    this.selectedTab = tab;
  }
}
