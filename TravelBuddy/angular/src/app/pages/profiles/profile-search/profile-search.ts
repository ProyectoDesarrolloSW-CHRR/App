import { AuthService, ConfigStateService } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MAX_RESULT_COUNTS } from 'src/app/constants';
import { ProfileService, PublicProfileDTO, SearchProfileDTO } from 'src/app/proxy/profiles';
import { Loader } from 'src/app/shared/components/loader/loader';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { environment } from 'src/environments/environment';
import { ProfileSearchForm, SearchCriteria } from '../profile-search-form/profile-search-form';
import { ActivatedRoute, Router } from '@angular/router';
import { ProfilesList } from '../profiles-list/profiles-list';

@Component({
  selector: 'app-profile-search',
  imports: [CommonModule, FormsModule, Pagination, ProfileSearchForm, Loader, ProfilesList],
  templateUrl: './profile-search.html',
  styleUrl: './profile-search.scss'
})
export class ProfileSearch implements OnInit {
  userName: string = ''
  users: PublicProfileDTO[] = []
  totalCount: number = 0;
  currentPage: number = 1;
  itemsPerPage: number = MAX_RESULT_COUNTS;
  isLoadingProfiles: boolean = false;

  lastSearch: string | null = null

  constructor(
    private authService: AuthService,
    private config: ConfigStateService,
    private profileService: ProfileService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    const user = this.config.getOne("currentUser")
    
    if (!user) this.authService.navigateToLogin()

    this.route.queryParams.subscribe(params => {
      this.userName = params['username'] || '';

      this.currentPage = 1;
      this.searchUsers();
    });
  }

  onSearchUsers(criteria: SearchCriteria): void {
    this.router.navigate(['/profiles'], {
      queryParams: {
        username: criteria.username || null
      }
    });
  }

  searchUsers() {
    if (this.lastSearch && this.lastSearch === this.userName) return
    
    this.currentPage = 1
    this.lastSearch = this.userName
    this.performSearch()
  }

  performSearch() {
    const searchProfileDTO: SearchProfileDTO = {
      pagingAndSorting: {
        skipCount: (this.currentPage - 1) * this.itemsPerPage,
        maxResultCount: this.itemsPerPage
      },
      partialUserName: this.userName
    }

    this.isLoadingProfiles = true;
    this.users = [];

    this.profileService.getProfilesByUsername(searchProfileDTO)
      .subscribe({
        next: usersResponse => {
          this.totalCount = usersResponse?.totalCount ?? 0
          const users = usersResponse?.items ?? []

          users.forEach(user => {
            user.profilePhoto =
              user.profilePhoto
                ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
                : 'assets/images/default-avatar.png';
          })

          this.users = users
        },
        error: error => {
          console.error('Error loading users:', error);
          this.users = [];
          this.totalCount = 0;
        },
        complete: () => {
          this.isLoadingProfiles = false;
        }
      })
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.performSearch()
  }
}
