import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NavMenuIcon } from './nav-menu-icon';

describe('NavMenuIcon', () => {
  let component: NavMenuIcon;
  let fixture: ComponentFixture<NavMenuIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NavMenuIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(NavMenuIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
