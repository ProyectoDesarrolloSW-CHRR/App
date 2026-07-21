import { Component } from '@angular/core';
import { UserManagementTableComponent } from './user-management-table/user-management-table.component';

@Component({
  selector: 'app-admin-user-management',
  standalone: true,
  imports: [UserManagementTableComponent],
  templateUrl: './admin-user-management.component.html',
  styleUrls: ['./admin-user-management.component.scss']
})
export class AdminUserManagementComponent {}
