import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateTravelExperienceModal } from './create-travel-experience-modal';

describe('CreateTravelExperienceModal', () => {
  let component: CreateTravelExperienceModal;
  let fixture: ComponentFixture<CreateTravelExperienceModal>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateTravelExperienceModal]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreateTravelExperienceModal);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
