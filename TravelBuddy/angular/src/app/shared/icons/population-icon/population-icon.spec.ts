import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PopulationIcon } from './population-icon';

describe('PopulationIcon', () => {
  let component: PopulationIcon;
  let fixture: ComponentFixture<PopulationIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PopulationIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PopulationIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
