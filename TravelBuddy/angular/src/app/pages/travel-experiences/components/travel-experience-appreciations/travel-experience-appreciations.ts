import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TravelExperienceAppreciationsDto } from 'src/app/proxy/travel-experiences';
import { PlusIcon } from 'src/app/shared/icons/plus-icon/plus-icon';
import { EqualIcon } from 'src/app/shared/icons/equal-icon/equal-icon';
import { NegativeIcon } from 'src/app/shared/icons/negative-icon/negative-icon';

@Component({
  selector: 'app-travel-experience-appreciations',
  standalone: true,
  imports: [CommonModule, PlusIcon, EqualIcon, NegativeIcon],
  templateUrl: './travel-experience-appreciations.html',
  styleUrls: ['./travel-experience-appreciations.scss']
})
export class TravelExperienceAppreciations implements OnChanges {
  @Input() appreciationsData: TravelExperienceAppreciationsDto | null = null;

  positiveCount = 0;
  neutralCount = 0;
  negativeCount = 0;
  totalCount = 0;

  positivePercent = 0;
  neutralPercent = 0;
  negativePercent = 0;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['appreciationsData']) {
      this.calculateMetrics();
    }
  }

  private calculateMetrics(): void {
    if (!this.appreciationsData) {
      this.positiveCount = 0;
      this.neutralCount = 0;
      this.negativeCount = 0;
      this.totalCount = 0;
      this.positivePercent = 0;
      this.neutralPercent = 0;
      this.negativePercent = 0;
      return;
    }

    this.positiveCount = this.appreciationsData.positive ?? 0;
    this.neutralCount = this.appreciationsData.neutral ?? 0;
    this.negativeCount = this.appreciationsData.negative ?? 0;

    this.totalCount = this.positiveCount + this.neutralCount + this.negativeCount;

    if (this.totalCount > 0) {
      this.positivePercent = (this.positiveCount / this.totalCount) * 100;
      this.neutralPercent = (this.neutralCount / this.totalCount) * 100;
      this.negativePercent = (this.negativeCount / this.totalCount) * 100;
    } else {
      this.positivePercent = 0;
      this.neutralPercent = 0;
      this.negativePercent = 0;
    }
  }
}
