import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClearIcon } from './clear-icon';

describe('ClearIcon', () => {
  let component: ClearIcon;
  let fixture: ComponentFixture<ClearIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClearIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ClearIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
