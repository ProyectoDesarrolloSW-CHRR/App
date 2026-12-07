import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CitySearchForm } from './city-search-form';

describe('CitySearchForm', () => {
  let component: CitySearchForm;
  let fixture: ComponentFixture<CitySearchForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CitySearchForm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CitySearchForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
