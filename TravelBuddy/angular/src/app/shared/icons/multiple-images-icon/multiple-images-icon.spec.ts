import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MultipleImagesIcon } from './multiple-images-icon';

describe('MultipleImagesIcon', () => {
  let component: MultipleImagesIcon;
  let fixture: ComponentFixture<MultipleImagesIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MultipleImagesIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MultipleImagesIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
