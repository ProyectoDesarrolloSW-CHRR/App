import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EqualIcon } from './equal-icon';

describe('EqualIcon', () => {
  let component: EqualIcon;
  let fixture: ComponentFixture<EqualIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EqualIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EqualIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
