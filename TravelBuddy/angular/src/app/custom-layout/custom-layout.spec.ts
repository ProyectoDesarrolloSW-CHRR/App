import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CustomLayout } from './custom-layout';

describe('CustomLayout', () => {
  let component: CustomLayout;
  let fixture: ComponentFixture<CustomLayout>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomLayout]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CustomLayout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
