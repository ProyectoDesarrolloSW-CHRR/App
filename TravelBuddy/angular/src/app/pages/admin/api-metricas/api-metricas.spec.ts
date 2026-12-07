import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ApiMetricas } from './api-metricas';

describe('ApiMetricas', () => {
  let component: ApiMetricas;
  let fixture: ComponentFixture<ApiMetricas>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ApiMetricas]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ApiMetricas);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
