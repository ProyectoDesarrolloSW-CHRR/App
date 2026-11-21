import { Component, Input, Output, EventEmitter } from '@angular/core';
import { StarRatingComponent } from 'src/app/shared/components/star-rating/star-rating';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-add-comment-section',
  imports: [StarRatingComponent, FormsModule],
  templateUrl: './add-comment-section.html',
  styleUrl: './add-comment-section.scss'
})
export class AddCommentSection {
  @Input() selectedRating: number = 0;
  @Input() comment: string = '';
  @Input() hasUserCalification: boolean = false;

  @Output() ratingChange = new EventEmitter<number>();
  @Output() commentChange = new EventEmitter<string>();
  @Output() submitCalification = new EventEmitter<void>();

  onRatingSelected(rating: number) {
    this.selectedRating = rating;
    this.ratingChange.emit(rating);
  }

  onCommentChange(value: string) {
    this.comment = value;
    this.commentChange.emit(value);
  }

  onSubmit() {
    this.submitCalification.emit();
  }
}
