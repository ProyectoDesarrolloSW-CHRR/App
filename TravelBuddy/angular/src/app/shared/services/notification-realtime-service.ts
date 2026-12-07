import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';
import * as SignalR from '@microsoft/signalr'
import { NotificationResponseDTO } from 'src/app/proxy/notifications';
import { AbpOAuthService } from '@abp/ng.oauth';
import { EnvironmentService } from '@abp/ng.core';

export interface WeeklySummaryReady {
  userId: string;
  title: string;
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class NotificationRealtimeService {

  private hubConnection!: SignalR.HubConnection;
  private notificationSubject = new Subject<NotificationResponseDTO>();
  private weeklySummarySubject = new Subject<WeeklySummaryReady>();

  private backendUrl: string;

  constructor(
    private oAuthService: AbpOAuthService,
    private environmentService: EnvironmentService
  ) {
    this.backendUrl = this.environmentService.getApiUrl('/');
  }

  notification$ = this.notificationSubject.asObservable();  
  weeklySummary$ = this.weeklySummarySubject.asObservable();

  async start(): Promise<void> {

    const token = this.oAuthService.getAccessToken();
    const hubUrl = `${this.backendUrl}/signalr-hubs/notification`;

    this.hubConnection = new SignalR.HubConnectionBuilder()
      .withUrl(hubUrl, {
        accessTokenFactory: () => token 
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ReceiveNotification', (notification: NotificationResponseDTO) => {
        this.notificationSubject.next(notification);
      }
    );

    this.hubConnection.on('WeeklySummaryReady', (weeklySummary: WeeklySummaryReady) => {
        this.weeklySummarySubject.next(weeklySummary);
      }
    );

    await this.hubConnection.start();
  }

  async stop(): Promise<void> {
    if (this.hubConnection) {
      await this.hubConnection.stop();
    }
  }
}
