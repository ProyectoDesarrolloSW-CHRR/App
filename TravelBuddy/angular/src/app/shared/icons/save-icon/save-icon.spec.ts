import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SaveIcon } from './save-icon';

describe('SaveIcon', () => {
  let component: SaveIcon;
  let fixture: ComponentFixture<SaveIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SaveIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SaveIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
