import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SearchCitiesMetricas } from './search-cities-metricas';

describe('SearchCitiesMetricas', () => {
  let component: SearchCitiesMetricas;
  let fixture: ComponentFixture<SearchCitiesMetricas>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SearchCitiesMetricas]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SearchCitiesMetricas);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
