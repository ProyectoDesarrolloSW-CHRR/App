import { CommonModule } from '@angular/common';
import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CalificationAverage } from 'src/app/proxy/califications';
import { StarRatingComponent } from 'src/app/shared/components/star-rating/star-rating';


interface RatingCount {
  rating: number;
  count: number;
  percentage: number;
}

@Component({
  selector: 'app-counts-per-rating',
  imports: [CommonModule, StarRatingComponent],
  templateUrl: './counts-per-rating.html',
  styleUrl: './counts-per-rating.scss'
})
export class CountsPerRating implements OnChanges {

  @Input() calificationAverage: CalificationAverage | null = null;

  ratings: RatingCount[] = [];

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['calificationAverage']) {
      this.calculateRatings();
    }
  }

  private calculateRatings(): void {
    if (!this.calificationAverage) {
      this.ratings = [];
      return;
    }

    const data = this.calificationAverage;

    const counts = [
      { rating: 5, count: data.fiveStarCount ?? 0 },
      { rating: 4, count: data.fourStarCount ?? 0 },
      { rating: 3, count: data.threeStarCount ?? 0 },
      { rating: 2, count: data.twoStarCount ?? 0 },
      { rating: 1, count: data.oneStarCount ?? 0 }
    ];

    const total = data.totalCount ?? 0;

    this.ratings = counts.map(item => ({
      ...item,
      percentage: total > 0 ? (item.count / total) * 100 : 0
    }));
  }
}
