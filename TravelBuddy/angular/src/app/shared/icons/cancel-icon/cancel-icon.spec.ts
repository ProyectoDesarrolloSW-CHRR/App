import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CancelIcon } from './cancel-icon';

describe('CancelIcon', () => {
  let component: CancelIcon;
  let fixture: ComponentFixture<CancelIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CancelIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CancelIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
