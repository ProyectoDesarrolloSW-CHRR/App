import { AuthService, ConfigStateService } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MAX_RESULT_COUNTS } from 'src/app/constants';
import { ProfileService, PublicProfileDTO, SearchProfileDTO } from 'src/app/proxy/profiles';
import { SearchIcon } from 'src/app/shared/icons/search-icon/search-icon';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-profile-search',
  imports: [CommonModule, FormsModule, SearchIcon],
  templateUrl: './profile-search.html',
  styleUrl: './profile-search.scss'
})
export class ProfileSearch implements OnInit {
  userName: string = ''
  users: PublicProfileDTO[] = []

  constructor(
    private authService: AuthService,
    private config: ConfigStateService,
    private profileService: ProfileService
  ) {}

  ngOnInit() {
    const user = this.config.getOne("currentUser")
    
    if (!user) this.authService.navigateToLogin()
  }

  onSearch() {
    const searchProfileDTO: SearchProfileDTO = {
      pagingAndSorting: {
        skipCount: 0,
        maxResultCount: MAX_RESULT_COUNTS
      },
      partialUserName: this.userName
    }

    this.profileService.getProfilesByUsername(searchProfileDTO)
      .subscribe(usersResponse => {
        const users = usersResponse?.items ?? []

        users.forEach(user => {
          user.profilePhoto =
            user.profilePhoto
              ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
              : 'assets/images/default-avatar.png';
        })

        this.users = users
        console.log(users)
      })
  }
}
