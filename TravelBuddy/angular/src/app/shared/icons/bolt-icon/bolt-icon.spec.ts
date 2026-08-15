import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BoltIcon } from './bolt-icon';

describe('BoltIcon', () => {
  let component: BoltIcon;
  let fixture: ComponentFixture<BoltIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BoltIcon]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BoltIcon);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
