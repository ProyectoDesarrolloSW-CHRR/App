import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CountsPerRating } from './counts-per-rating';

describe('CountsPerRating', () => {
  let component: CountsPerRating;
  let fixture: ComponentFixture<CountsPerRating>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CountsPerRating]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CountsPerRating);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
