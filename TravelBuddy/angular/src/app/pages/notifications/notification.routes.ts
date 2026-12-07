import { Routes } from "@angular/router";
import { NotificationList } from "./notification-list/notification-list";

export const NOTIFICATION_ROUTES: Routes = [
    {
        path: '',
        component: NotificationList
    }
]