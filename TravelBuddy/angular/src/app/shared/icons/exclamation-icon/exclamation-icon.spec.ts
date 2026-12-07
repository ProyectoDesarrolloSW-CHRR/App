import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExclamationIcon } from './exclamation-icon';

describe('ExclamationIcon', () => {
  let component: ExclamationIcon;
  let fixture: ComponentFixture<ExclamationIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ExclamationIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ExclamationIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
