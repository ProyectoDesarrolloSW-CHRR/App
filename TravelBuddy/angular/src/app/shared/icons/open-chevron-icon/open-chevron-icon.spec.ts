import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OpenChevronIcon } from './open-chevron-icon';

describe('OpenChevronIcon', () => {
  let component: OpenChevronIcon;
  let fixture: ComponentFixture<OpenChevronIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OpenChevronIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OpenChevronIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
