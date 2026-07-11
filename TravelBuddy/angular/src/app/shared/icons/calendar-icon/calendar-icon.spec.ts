import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CalendarIcon } from './calendar-icon';

describe('CalendarIcon', () => {
  let component: CalendarIcon;
  let fixture: ComponentFixture<CalendarIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CalendarIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CalendarIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
