import { Component, OnInit } from '@angular/core';
import { NavMenuIcon } from '../shared/icons/nav-menu-icon/nav-menu-icon';
import { AddToFavListIcon } from '../shared/icons/add-to-fav-list-icon/add-to-fav-list-icon';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { HomeIcon } from '../shared/icons/home-icon/home-icon';
import { AuthService, ConfigStateService } from '@abp/ng.core';
import { ProfileService } from '../proxy/profiles';
import { environment } from 'src/environments/environment';
import { ProfileIcon } from '../shared/icons/profile-icon/profile-icon';
import { SettingsIcon } from '../shared/icons/settings-icon/settings-icon';
import { LogoutIcon } from '../shared/icons/logout-icon/logout-icon';

@Component({
  selector: 'app-navbar',
  imports: [NavMenuIcon, HomeIcon, SearchIcon, AddToFavListIcon, ProfileIcon, SettingsIcon, LogoutIcon],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss'
})
export class Navbar implements OnInit {
  mobileMenuOpen: boolean = false;
  accountDropdown:boolean = false;
  user: any;
  profileImage: string = ''
  username: string = ''

  constructor(
    private profileService: ProfileService,
    private config: ConfigStateService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
      const user = this.config.getOne("currentUser");
      if (user) {
        this.username = user?.userName ?? ''
        this.profileService.getProfileByUserName(this.username).subscribe({
            next: user => {
              this.user = user;
              this.profileImage = user.profilePhoto
                ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
                : 'assets/images/default-avatar.png';
            },
            error: () => this.profileImage = ''
          });

        this.username = user?.userName ?? ''
      }

  }

  toggleMenu(): void {
    this.mobileMenuOpen = !this.mobileMenuOpen;

    if (this.mobileMenuOpen) {
      this.accountDropdown = false;
    }
  }

  toggleAccountDropdown(): void {
    this.accountDropdown = !this.accountDropdown;

    if (this.accountDropdown) {
      this.mobileMenuOpen = false;
    }
  }

  logout(): void {
    this.authService.logout().subscribe()
    this.authService.navigateToLogin()
  }
}