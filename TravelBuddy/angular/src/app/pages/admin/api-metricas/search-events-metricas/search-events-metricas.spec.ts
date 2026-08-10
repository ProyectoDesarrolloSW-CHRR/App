import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SearchEventsMetricas } from './search-events-metricas';

describe('SearchEventsMetricas', () => {
  let component: SearchEventsMetricas;
  let fixture: ComponentFixture<SearchEventsMetricas>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SearchEventsMetricas]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SearchEventsMetricas);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
