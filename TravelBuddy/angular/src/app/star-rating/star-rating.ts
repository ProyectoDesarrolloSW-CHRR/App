import { Component, Input, OnChanges } from '@angular/core';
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

  stars: ('full' | 'half' | 'empty')[] = [];

  ngOnChanges() {
    this.stars = [];

    const full = Math.floor(this.rating);
    const hasHalf = this.rating - full >= 0.5;
    const empty = 5 - full - (hasHalf ? 1 : 0);

    this.stars.push(...Array(full).fill('full'));
    if (hasHalf) this.stars.push('half');
    this.stars.push(...Array(empty).fill('empty'));
  }
}