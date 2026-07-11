import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddCommentSection } from './add-comment-section';

describe('AddCommentSection', () => {
  let component: AddCommentSection;
  let fixture: ComponentFixture<AddCommentSection>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddCommentSection]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddCommentSection);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
