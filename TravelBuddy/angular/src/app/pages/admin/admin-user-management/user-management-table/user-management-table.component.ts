import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToasterService } from '@abp/ng.theme.shared';
import { ProfileService } from 'src/app/proxy/profiles/profile.service';
import { PublicProfileDTO } from 'src/app/proxy/profiles';
import { finalize } from 'rxjs/operators';
import { UserManagementModalComponent } from '../user-management-modal/user-management-modal.component';
import { TableComponent, TableColumn } from 'src/app/shared/components/table/table';
import { MAX_RESULT_COUNTS } from 'src/app/constants';
import { PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { AddButton } from 'src/app/shared/components/add-button/add-button';

@Component({
  selector: 'app-user-management-table',
  standalone: true,
  imports: [CommonModule, UserManagementModalComponent, TableComponent, AddButton],
  templateUrl: './user-management-table.component.html',
  styleUrls: ['./user-management-table.component.scss']
})
export class UserManagementTableComponent implements OnInit {
  users: PublicProfileDTO[] = [];
  isLoading = false;
  showModal = false;
  totalCount = 0;
  itemsPerPage = MAX_RESULT_COUNTS;
  currentPage = 1;

  columns: TableColumn<PublicProfileDTO>[] = [
    { header: 'Username', field: 'userName' },
    { header: 'Name', valueGetter: (user) => `${user.name ?? ''} ${user.surname ?? ''}`.trim() },
    { header: 'Email', field: 'email' },
    {
      header: 'Role',
      type: 'badge',
      badgeTextGetter: (user) => user.role ?? 'user',
      badgeClassGetter: (user) => user.role === 'admin' ? 'tb-role-badge tb-role-admin' : 'tb-role-badge tb-role-user'
    }
  ];

  constructor(
    private profileService: ProfileService,
    private toasterService: ToasterService
  ) { }

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.isLoading = true;

    const pagedAndSortedRequest: PagedAndSortedResultRequestDto = {
      skipCount: (this.currentPage - 1) * this.itemsPerPage,
      maxResultCount: this.itemsPerPage,
    };

    this.profileService
      .getProfilesByUsername({ pagingAndSorting: pagedAndSortedRequest })
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (result) => {
          this.users = result.items ?? [];
          this.totalCount = result.totalCount ?? 0;
        },
        error: (err) => {
          const msg = err?.error?.error?.message || 'Error loading users';
          this.toasterService.error(msg);
        },
      });
  }

  openModal(): void {
    this.showModal = true;
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.loadUsers();
  }
}
