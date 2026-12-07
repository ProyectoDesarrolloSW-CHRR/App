import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RightChevronIcon } from './right-chevron-icon';

describe('RightChevronIcon', () => {
  let component: RightChevronIcon;
  let fixture: ComponentFixture<RightChevronIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RightChevronIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RightChevronIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
