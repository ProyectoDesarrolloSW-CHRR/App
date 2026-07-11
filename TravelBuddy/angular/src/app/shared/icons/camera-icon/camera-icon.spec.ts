import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CameraIcon } from './camera-icon';

describe('CameraIcon', () => {
  let component: CameraIcon;
  let fixture: ComponentFixture<CameraIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CameraIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CameraIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
