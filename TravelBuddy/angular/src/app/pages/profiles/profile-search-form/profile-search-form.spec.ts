import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProfileSearchForm } from './profile-search-form';

describe('ProfileSearchForm', () => {
  let component: ProfileSearchForm;
  let fixture: ComponentFixture<ProfileSearchForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfileSearchForm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProfileSearchForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
