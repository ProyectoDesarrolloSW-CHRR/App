import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NotificationUnreadIcon } from './notification-unread-icon';

describe('NotificationUnreadIcon', () => {
  let component: NotificationUnreadIcon;
  let fixture: ComponentFixture<NotificationUnreadIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NotificationUnreadIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(NotificationUnreadIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
