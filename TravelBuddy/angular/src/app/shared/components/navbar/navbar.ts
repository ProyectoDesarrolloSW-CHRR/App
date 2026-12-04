
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { NavMenuIcon } from '../../icons/nav-menu-icon/nav-menu-icon';
import { AddToFavListIcon } from '../../icons/add-to-fav-list-icon/add-to-fav-list-icon';
import { SearchIcon } from '../../icons/search-icon/search-icon';
import { HomeIcon } from '../../icons/home-icon/home-icon';
import { ProfileIcon } from '../../icons/profile-icon/profile-icon';
import { SettingsIcon } from '../../icons/settings-icon/settings-icon';
import { LogoutIcon } from '../../icons/logout-icon/logout-icon';
import { BellIcon } from '../../icons/bell-icon/bell-icon';
import { ProfileService } from '../../../proxy/profiles';
import { NotificationResponseDTO, NotificationService } from '../../../proxy/notifications';
import { environment } from 'src/environments/environment';
import { MAX_RESULT_COUNTS } from '../../../constants';
import { Loader } from '../loader/loader';
import { OpenChevronIcon } from '../../icons/open-chevron-icon/open-chevron-icon';

@Component({
    selector: 'app-navbar',
    imports: [
        CommonModule,
        RouterModule,
        NavMenuIcon,
        HomeIcon,
        SearchIcon,
        AddToFavListIcon,
        ProfileIcon,
        SettingsIcon,
        LogoutIcon,
        BellIcon,
        OpenChevronIcon,
        Loader
    ],
    templateUrl: './navbar.html',
    styleUrl: './navbar.scss'
})
export class Navbar implements OnInit {
    mobileMenuOpen: boolean = false;
    accountDropdown: boolean = false;
    notificationsDropdown: boolean = false;
    user: any;
    username: string = '';
    profileImage: string = '';
    profileImageLoaded: boolean = false;
    isAdmin: boolean = false;
    notificationsEnabled: boolean = false;
    hasNotificationsUnread: boolean = false;
    notificationsList: NotificationResponseDTO[] = [];
    isLoadingNotifications: boolean = false;
    areNotificationsFetched: boolean = false;

    private readonly defaultProfileImage = 'assets/images/default-avatar.png';

    constructor(
        private profileService: ProfileService,
        private config: ConfigStateService,
        private authService: AuthService,
        private notificationService: NotificationService
    ) {}

    ngOnInit(): void {
        const currentUser = this.config.getOne('currentUser');

        if (!currentUser) {
            return;
        }

        this.username = currentUser?.userName ?? '';

        const roles: string[] = currentUser?.roles ?? [];
        this.isAdmin = roles.includes('admin');

        this.loadUserProfile();
    }

    loadUserProfile(): void {
        this.profileService.getProfileByUserName(this.username).subscribe({
            next: user => {
                this.user = user;

                const imageUrl = user.profilePhoto
                    ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
                    : this.defaultProfileImage;

                this.loadProfileImage(imageUrl);

                this.loadNotificationSettings(user?.id ?? '');
            },
            error: () => {
                this.loadProfileImage(this.defaultProfileImage);
            }
        });
    }

    loadProfileImage(imageUrl: string): void {
        const image = new Image();

        image.onload = () => {
            this.profileImage = imageUrl;
            this.profileImageLoaded = true;
        };

        image.onerror = () => {
            if (imageUrl !== this.defaultProfileImage) {
                this.loadProfileImage(this.defaultProfileImage);
            } else {
                this.profileImage = '';
                this.profileImageLoaded = false;
            }
        };

        image.src = imageUrl;
    }

    loadNotificationSettings(userId: string): void {
        this.profileService.getProfile(userId).subscribe({
            next: res => {
                this.notificationsEnabled = !!res.notificationsEnabled;

                if (this.notificationsEnabled) {
                    this.hasUnreadNotifications();
                }
            }
        });
    }

    hasUnreadNotifications(): void {
        this.notificationService.hasUnreadNotifications().subscribe({
            next: res => {
                this.hasNotificationsUnread = res;
            }
        });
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
                this.loadNotifications();
            }
        }
    }

    /**
     * Fetches the user's notifications.
     */
    private loadNotifications(): void {
        this.isLoadingNotifications = true;

        const pagedRequest: PagedAndSortedResultRequestDto = {
            maxResultCount: MAX_RESULT_COUNTS,
            skipCount: 0
        };

        this.notificationService
            .getNotificationsForUser(pagedRequest)
            .subscribe({
                next: res => {
                    this.notificationsList = res?.items ?? [];
                    this.areNotificationsFetched = true;
                },
                error: () => {
                    this.notificationsList = [];
                }
            })
            .add(() => {
                this.isLoadingNotifications = false;
            });
    }

    logout(): void {
        this.authService.logout().subscribe();
        this.authService.navigateToLogin();
    }
}
