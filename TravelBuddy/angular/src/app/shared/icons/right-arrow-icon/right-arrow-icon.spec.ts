import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RightArrowIcon } from './right-arrow-icon';

describe('RightArrowIcon', () => {
  let component: RightArrowIcon;
  let fixture: ComponentFixture<RightArrowIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RightArrowIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RightArrowIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
