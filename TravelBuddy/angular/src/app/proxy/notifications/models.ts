import type { AuditedEntityDto, EntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import type { Entity } from '../volo/abp/domain/entities/models';

export interface CreateUpdateNotificationDTO {
  title: string;
  message: string;
  destinationId: string;
}

export interface NotificationDTO extends AuditedEntityDto<string> {
  title?: string;
  message?: string;
  destinationId?: string;
  notificationUsers: NotificationUserDTO[];
}

export interface NotificationUser extends Entity {
  notificationId?: string;
  userId?: string;
  isRead: boolean;
}

export interface NotificationUserDTO extends EntityDto {
  notificationId?: string;
  userId?: string;
  isRead: boolean;
}

export interface SearchNotificationsRequestDTO {
  pagingAndSorting: PagedAndSortedResultRequestDto;
  userId?: string;
}
