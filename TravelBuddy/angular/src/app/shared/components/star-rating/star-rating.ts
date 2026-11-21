import { Component, Input, Output, EventEmitter, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-star-rating',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './star-rating.html',
  styleUrls: ['./star-rating.scss']
})
export class StarRatingComponent implements OnChanges {

  @Input() rating = 0;
  @Input() selectable = false;
  
  @Output() ratingChange = new EventEmitter<number>();

  stars: ('full' | 'half' | 'empty')[] = [];

  ngOnChanges() {
    this.buildStars(this.rating);
  }

  private buildStars(value: number) {
    this.stars = [];

    const full = Math.floor(value);
    const hasHalf = value - full >= 0.5;
    const empty = 5 - full - (hasHalf ? 1 : 0);

    this.stars.push(...Array(full).fill('full'));
    if (hasHalf) this.stars.push('half');
    this.stars.push(...Array(empty).fill('empty'));
  }

  selectStar(index: number) {
    if (!this.selectable) return;

    const newRating = index + 1;
    this.rating = newRating;
    this.buildStars(newRating);
    this.ratingChange.emit(newRating);
  }
}
