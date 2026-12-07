import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NegativeIcon } from './negative-icon';

describe('NegativeIcon', () => {
  let component: NegativeIcon;
  let fixture: ComponentFixture<NegativeIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NegativeIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(NegativeIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
