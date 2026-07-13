import { AuthService, ConfigStateService } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MAX_RESULT_COUNTS } from 'src/app/constants';
import { ProfileService, PublicProfileDTO, SearchProfileDTO } from 'src/app/proxy/profiles';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { SearchIcon } from 'src/app/shared/icons/search-icon/search-icon';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-profile-search',
  imports: [CommonModule, FormsModule, Pagination, SearchIcon],
  templateUrl: './profile-search.html',
  styleUrl: './profile-search.scss'
})
export class ProfileSearch implements OnInit {
  userName: string = ''
  users: PublicProfileDTO[] = []
  totalCount: number = 0;
  currentPage: number = 1;
  itemsPerPage: number = MAX_RESULT_COUNTS;

  lastSearch: string | null = null

  constructor(
    private authService: AuthService,
    private config: ConfigStateService,
    private profileService: ProfileService
  ) {}

  ngOnInit() {
    const user = this.config.getOne("currentUser")
    
    if (!user) this.authService.navigateToLogin()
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

    this.profileService.getProfilesByUsername(searchProfileDTO)
      .subscribe(usersResponse => {
        this.totalCount = usersResponse?.totalCount ?? 0
        const users = usersResponse?.items ?? []

        users.forEach(user => {
          user.profilePhoto =
            user.profilePhoto
              ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
              : 'assets/images/default-avatar.png';
        })

        this.users = users
      })
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.performSearch()
  }
}
