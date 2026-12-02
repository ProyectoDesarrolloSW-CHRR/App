import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges} from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Appreciation, appreciationOptions } from 'src/app/proxy/travel-experiences';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { DetailedTravelExperienceList } from '../travel-experiences-list/travel-experiences-list';
import { CloseIcon } from 'src/app/shared/icons/close-icon/close-icon';
import { UserBadge } from 'src/app/shared/components/user-badge/user-badge';
import { DateUtils } from 'src/app/shared/helpers/DateUtils';

@Component({
  selector: 'app-travel-experience-expansion',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    CloseIcon,
    Pagination,
    UserBadge
  ],
  templateUrl: './travel-experience-expansion.html',
  styleUrls: ['./travel-experience-expansion.scss']
})
export class TravelExperienceExpansion implements OnChanges {
  @Input({ required: true })
  experience!: DetailedTravelExperienceList;

  @Output()
  close = new EventEmitter<void>();

  appreciations = Appreciation;

  currentImagePage = 1;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['experience']) {
      this.currentImagePage = 1;
    }
  }

  get formattedDate() {
    return DateUtils.formatDate(this.experience.travelExperience.lastModificationTime) 
          ?? DateUtils.formatDate(this.experience.travelExperience.creationTime);
  }

  transformAppreciationToText(appreciation: number) {
    const app = appreciationOptions.find(a => a.value === appreciation);
    return app?.key ?? undefined;
  }

  onImagePageChange(page: number): void {
    this.currentImagePage = page;
  }

  closeExpansion(): void {
    this.close.emit();
  }

  stopPropagation(event: Event): void {
    event.stopPropagation();
  }
}