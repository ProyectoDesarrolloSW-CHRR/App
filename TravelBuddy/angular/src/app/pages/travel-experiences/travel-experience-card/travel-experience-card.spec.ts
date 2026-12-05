import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TravelExperienceCard } from './travel-experience-card';

describe('TravelExperienceCard', () => {
  let component: TravelExperienceCard;
  let fixture: ComponentFixture<TravelExperienceCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TravelExperienceCard]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TravelExperienceCard);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
