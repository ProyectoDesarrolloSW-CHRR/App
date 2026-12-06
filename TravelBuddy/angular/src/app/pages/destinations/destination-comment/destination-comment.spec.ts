import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DestinationComment } from './destination-comment';

describe('DestinationComment', () => {
  let component: DestinationComment;
  let fixture: ComponentFixture<DestinationComment>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DestinationComment]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DestinationComment);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
