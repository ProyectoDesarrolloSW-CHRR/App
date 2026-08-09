import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Appreciation } from 'src/app/proxy/travel-experiences';

@Component({
  selector: 'app-travel-experience-appreciations',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './travel-experience-appreciations.html',
  styleUrls: ['./travel-experience-appreciations.scss']
})
export class TravelExperienceAppreciations implements OnChanges {
  @Input() appreciationsData: Record<any, number> | null = null;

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

    this.positiveCount = this.appreciationsData.positive ?? 
                        this.appreciationsData.Positive ?? 
                        this.appreciationsData[Appreciation.Positive] ?? 
                        this.appreciationsData['Positive'] ?? 
                        this.appreciationsData[3] ?? 
                        this.appreciationsData['3'] ?? 0;

    this.neutralCount = this.appreciationsData.neutral ?? 
                       this.appreciationsData.Neutral ?? 
                       this.appreciationsData[Appreciation.Neutral] ?? 
                       this.appreciationsData['Neutral'] ?? 
                       this.appreciationsData[2] ?? 
                       this.appreciationsData['2'] ?? 0;

    this.negativeCount = this.appreciationsData.negative ?? 
                        this.appreciationsData.Negative ?? 
                        this.appreciationsData[Appreciation.Negative] ?? 
                        this.appreciationsData['Negative'] ?? 
                        this.appreciationsData[1] ?? 
                        this.appreciationsData['1'] ?? 0;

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
