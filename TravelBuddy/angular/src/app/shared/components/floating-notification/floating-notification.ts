import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { NotificationResponseDTO } from 'src/app/proxy/notifications';
import { CloseIcon } from '../../icons/close-icon/close-icon';
import { BellIcon } from '../../icons/bell-icon/bell-icon';
import { WeeklySummaryReady } from '../../services/notification-realtime-service';

@Component({
  selector: 'app-floating-notification',
  imports: [CloseIcon, BellIcon],
  templateUrl: './floating-notification.html',
  styleUrl: './floating-notification.scss'
})
export class FloatingNotification implements OnInit, OnDestroy {
  @Input() notification!: NotificationResponseDTO | WeeklySummaryReady;
  
  visible: boolean = false;
  hideTimeout?: ReturnType<typeof setTimeout>;

  ngOnInit(): void {
    this.show();
  }

  show(): void {
    this.visible = true;

    this.hideTimeout = setTimeout(() => {
      this.visible = false;
    }, 3000);
  }

  ngOnDestroy(): void {
    if (this.hideTimeout) {
      clearTimeout(this.hideTimeout);
    }
  }
}