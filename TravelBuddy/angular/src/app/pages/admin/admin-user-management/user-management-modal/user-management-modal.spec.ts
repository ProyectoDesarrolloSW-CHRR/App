import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserManagementModal } from './user-management-modal';

describe('UserManagementModal', () => {
  let component: UserManagementModal;
  let fixture: ComponentFixture<UserManagementModal>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserManagementModal]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UserManagementModal);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
