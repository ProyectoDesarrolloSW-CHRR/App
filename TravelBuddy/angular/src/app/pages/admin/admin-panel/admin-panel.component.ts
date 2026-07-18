import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminUserManagementComponent } from '../admin-user-management/admin-user-management.component';

@Component({
  selector: 'app-admin-panel',
  standalone: true,
  imports: [CommonModule, AdminUserManagementComponent],
  templateUrl: './admin-panel.component.html',
  styleUrls: ['./admin-panel.component.scss'],
})
export class AdminPanelComponent {
  selectedTab = 0;
}
