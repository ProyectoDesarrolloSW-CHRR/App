import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LeftChevronIcon } from './left-chevron-icon';

describe('LeftChevronIcon', () => {
  let component: LeftChevronIcon;
  let fixture: ComponentFixture<LeftChevronIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LeftChevronIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LeftChevronIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
