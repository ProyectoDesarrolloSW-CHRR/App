import type { AuditedEntityDto, EntityDto } from '@abp/ng.core';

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

export interface NotificationResponseDTO extends AuditedEntityDto<string> {
  title?: string;
  message?: string;
  destinationId?: string;
  notificationId?: string;
  isRead: boolean;
}

export interface NotificationUserDTO extends EntityDto {
  notificationId?: string;
  userId?: string;
  isRead: boolean;
}
