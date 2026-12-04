import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TravelExperienceExpansion } from './travel-experience-expansion';

describe('TravelExperienceExpansion', () => {
  let component: TravelExperienceExpansion;
  let fixture: ComponentFixture<TravelExperienceExpansion>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TravelExperienceExpansion]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TravelExperienceExpansion);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
