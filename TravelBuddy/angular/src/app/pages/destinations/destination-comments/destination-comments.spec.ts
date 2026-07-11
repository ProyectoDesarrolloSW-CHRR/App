import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DestinationComments } from './destination-comments';

describe('DestinationComments', () => {
  let component: DestinationComments;
  let fixture: ComponentFixture<DestinationComments>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DestinationComments]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DestinationComments);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
