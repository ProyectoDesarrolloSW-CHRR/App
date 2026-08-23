import type { CreateUpdateNotificationDTO, NotificationDTO, NotificationResponseDTO, NotificationUserDTO } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedAndSortedResultRequestDto, PagedResultDto } from '@abp/ng.core';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class NotificationService {
  apiName = 'Default';
  

  create = (input: CreateUpdateNotificationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, NotificationDTO>({
      method: 'POST',
      url: '/api/app/notification',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/notification/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, NotificationDTO>({
      method: 'GET',
      url: `/api/app/notification/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<NotificationDTO>>({
      method: 'GET',
      url: '/api/app/notification',
      params: { sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getNotificationsForUser = (pagedAndSorted: PagedAndSortedResultRequestDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<NotificationResponseDTO>>({
      method: 'GET',
      url: '/api/app/notification/notifications-for-user',
      params: { sorting: pagedAndSorted.sorting, skipCount: pagedAndSorted.skipCount, maxResultCount: pagedAndSorted.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getWeeklySummaryForUser = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, NotificationDTO[]>({
      method: 'GET',
      url: '/api/app/notification/weekly-summary-for-user',
    },
    { apiName: this.apiName,...config });
  

  hasUnreadNotifications = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, boolean>({
      method: 'POST',
      url: '/api/app/notification/has-unread-notifications',
    },
    { apiName: this.apiName,...config });
  

  markNotificationAsReadByNotificationId = (notificationId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, NotificationUserDTO>({
      method: 'POST',
      url: `/api/app/notification/mark-notification-as-read/${notificationId}`,
    },
    { apiName: this.apiName,...config });
  

  sendNotificationToByUserIdAndNotification = (userId: string, notification: NotificationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: `/api/app/notification/send-notification-to/${userId}`,
      body: notification,
    },
    { apiName: this.apiName,...config });
  

  sendNotificationsByEmailForEvents = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/notification/send-notifications-by-email-for-events',
    },
    { apiName: this.apiName,...config });
  

  sendWeeklySummaryNotifications = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/notification/send-weekly-summary-notifications',
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: CreateUpdateNotificationDTO, config?: Partial<Rest.Config>) =>
    this.restService.request<any, NotificationDTO>({
      method: 'PUT',
      url: `/api/app/notification/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });

  constructor(private restService: RestService) {}
}
