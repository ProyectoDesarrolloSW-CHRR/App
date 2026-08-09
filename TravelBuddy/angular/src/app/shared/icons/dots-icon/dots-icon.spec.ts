import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DotsIcon } from './dots-icon';

describe('DotsIcon', () => {
  let component: DotsIcon;
  let fixture: ComponentFixture<DotsIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DotsIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DotsIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
