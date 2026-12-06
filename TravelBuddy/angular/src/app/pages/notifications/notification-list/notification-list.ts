import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { MAX_NOTIFICATIONS_RESULT_COUNT } from 'src/app/constants';
import { NotificationResponseDTO, NotificationService } from 'src/app/proxy/notifications';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { DateUtils } from 'src/app/shared/helpers/DateUtils';

@Component({
    selector: 'app-notification-list',
    imports: [
        CommonModule,
        Pagination
    ],
    templateUrl: './notification-list.html',
    styleUrl: './notification-list.scss'
})
export class NotificationList implements OnInit {

    user: any;

    notificationList: NotificationResponseDTO[] = [];

    totalCount: number = 0;
    itemsPerPage: number = MAX_NOTIFICATIONS_RESULT_COUNT;
    currentPage: number = 1;

    constructor(
        private authService: AuthService,
        private config: ConfigStateService,
        private notificationService: NotificationService
    ) { }

    ngOnInit(): void {
        this.user = this.config.getOne('currentUser');

        if (!this.user) {
            this.authService.navigateToLogin();
            return;
        }

        this.currentPage = 1;
        this.performLoadNotifications();
    }

    performLoadNotifications(): void {
        const notificationRequest: PagedAndSortedResultRequestDto = {
            maxResultCount: this.itemsPerPage,
            skipCount: (this.currentPage - 1) * this.itemsPerPage
        };

        this.notificationService
            .getNotificationsForUser(notificationRequest)
            .subscribe(res => {
                this.notificationList = res.items ?? [];
                this.totalCount = res.totalCount ?? 0;
            });
    }

    onPageChange(page: number): void {
        this.currentPage = page;
        this.performLoadNotifications();
    }

    markAsRead(notificationId: string): void {
        if (!notificationId) {
            return;
        }

        this.notificationService
            .markNotificationAsReadByNotificationId(notificationId)
            .subscribe(() => {
                const notification = this.notificationList.find(
                    n => n.notificationId === notificationId
                );

                if (notification) {
                    notification.isRead = true;
                }
            });
    }

    formatNotificationDate(
        value: string | Date | null | undefined
    ): string {
        return DateUtils.formatDate(value);
    }
}
