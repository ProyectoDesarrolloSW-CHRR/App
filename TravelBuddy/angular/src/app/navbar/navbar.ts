import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { NavMenuIcon } from '../shared/icons/nav-menu-icon/nav-menu-icon';
import { AddToFavListIcon } from '../shared/icons/add-to-fav-list-icon/add-to-fav-list-icon';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { HomeIcon } from '../shared/icons/home-icon/home-icon';
import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { ProfileService } from '../proxy/profiles';
import { environment } from 'src/environments/environment';
import { ProfileIcon } from '../shared/icons/profile-icon/profile-icon';
import { SettingsIcon } from '../shared/icons/settings-icon/settings-icon';
import { LogoutIcon } from '../shared/icons/logout-icon/logout-icon';
import { BellIcon } from '../shared/icons/bell-icon/bell-icon';
import { NotificationUnreadIcon } from '../shared/icons/notification-unread-icon/notification-unread-icon';
import { NotificationResponseDTO, NotificationService } from '../proxy/notifications';
import { MAX_RESULT_COUNTS } from '../constants';
import { Loader } from '../shared/components/loader/loader';

@Component({
  selector: 'app-navbar',
  imports: [CommonModule, RouterModule, NavMenuIcon, HomeIcon, SearchIcon, AddToFavListIcon, ProfileIcon, SettingsIcon, LogoutIcon, BellIcon, NotificationUnreadIcon, Loader],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss'
})
export class Navbar implements OnInit {
  mobileMenuOpen: boolean = false;
  accountDropdown: boolean = false;
  notificationsDropdown: boolean = false;
  user: any;
  profileImage: string = ''
  username: string = ''
  isAdmin: boolean = false;
  notificationsEnabled: boolean = false;
  hasNotificationsUnread: boolean = false;
  notificationsList: NotificationResponseDTO[] = [];
  isLoadingNotifications: boolean = false;
  areNotificationsFetched: boolean = false;

  constructor(
    private profileService: ProfileService,
    private config: ConfigStateService,
    private authService: AuthService,
    private notificationService: NotificationService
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
                
              this.profileService.getProfile(this.user.id ?? '').subscribe(res => {
                if (res.notificationsEnabled) {
                  this.notificationsEnabled = res.notificationsEnabled;
                  this.hasUnreadNotifications();
                }
              })
            },
            error: () => this.profileImage = ''
          });

        this.username = user?.userName ?? ''

        const roles: string[] = user?.roles ?? [];
        this.isAdmin = roles.includes('admin');
      }

  }

  hasUnreadNotifications() {
    this.notificationService.hasUnreadNotifications().subscribe(res => {
      this.hasNotificationsUnread = res;
    })
  }

  toggleMenu(): void {
    this.mobileMenuOpen = !this.mobileMenuOpen;

    if (this.mobileMenuOpen) {
      this.accountDropdown = false;
      this.notificationsDropdown = false;
    }
  }

  toggleAccountDropdown(): void {
    this.accountDropdown = !this.accountDropdown;
    
    if (this.accountDropdown) {
      this.notificationsDropdown = false;
      this.mobileMenuOpen = false;
    }
  }

  toggleNotificationsDropdown(): void {
    this.notificationsDropdown = !this.notificationsDropdown;

    if (this.notificationsDropdown) {
      this.accountDropdown = false;
      this.mobileMenuOpen = false;

      if (!this.areNotificationsFetched && this.notificationsEnabled) {
        this.isLoadingNotifications = true;

        const pagedRequest: PagedAndSortedResultRequestDto = {
          maxResultCount: MAX_RESULT_COUNTS,
          skipCount: 0
        }

        this.notificationService.getNotificationsForUser(pagedRequest).subscribe(res => {
          this.notificationsList = res?.items ?? [];
        }).add(() => this.isLoadingNotifications = false)
      }
    }
  }

  logout(): void {
    this.authService.logout().subscribe()
    this.authService.navigateToLogin()
  }
}
