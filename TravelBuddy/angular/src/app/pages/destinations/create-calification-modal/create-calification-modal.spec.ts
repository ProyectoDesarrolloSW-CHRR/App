import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateCalificationModal } from './create-calification-modal';

describe('CreateCalificationModal', () => {
  let component: CreateCalificationModal;
  let fixture: ComponentFixture<CreateCalificationModal>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateCalificationModal]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreateCalificationModal);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
