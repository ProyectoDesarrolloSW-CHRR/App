import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MetricasCards } from './metricas-cards';

describe('MetricasCards', () => {
  let component: MetricasCards;
  let fixture: ComponentFixture<MetricasCards>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MetricasCards]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MetricasCards);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
