import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddToFavListIcon } from './add-to-fav-list-icon';

describe('AddToFavListIcon', () => {
  let component: AddToFavListIcon;
  let fixture: ComponentFixture<AddToFavListIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddToFavListIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddToFavListIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
