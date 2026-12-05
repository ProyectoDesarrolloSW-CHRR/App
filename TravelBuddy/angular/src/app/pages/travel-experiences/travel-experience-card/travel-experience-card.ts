import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Appreciation, appreciationOptions, TravelExperienceDTO } from 'src/app/proxy/travel-experiences';
import { DateUtils } from 'src/app/shared/helpers/DateUtils';
import { UserBadge } from 'src/app/shared/components/user-badge/user-badge';
import { PublicProfileDTO } from 'src/app/proxy/profiles';
import { DestinationDTO } from 'src/app/proxy/destinations';
import { DotsIcon } from 'src/app/shared/icons/dots-icon/dots-icon';
import { EditIcon } from 'src/app/shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from 'src/app/shared/icons/delete-icon/delete-icon';
import { ExpandIcon } from 'src/app/shared/icons/expand-icon/expand-icon';
import { MultipleImagesIcon } from 'src/app/shared/icons/multiple-images-icon/multiple-images-icon';

export interface DetailedTravelExperienceList {
  destination: DestinationDTO;
  travelExperience: TravelExperienceDTO;
  user: PublicProfileDTO;
  photoUrl: string;
  imageUrls: string[];
}

@Component({
  selector: 'app-travel-experience-card',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    DotsIcon,
    EditIcon,
    DeleteIcon,
    ExpandIcon,
    MultipleImagesIcon,
    UserBadge
  ],
  templateUrl: './travel-experience-card.html',
  styleUrls: ['./travel-experience-card.scss']
})
export class TravelExperienceCard {
  @Input({ required: true }) experience!: DetailedTravelExperienceList;
  @Input() currentUserId: string | null = null;

  @Output() expand = new EventEmitter<DetailedTravelExperienceList>();
  @Output() edit = new EventEmitter<TravelExperienceDTO>();
  @Output() delete = new EventEmitter<string>();

  appreciations = Appreciation;

  openMenu = false;

  isOwner(): boolean {
    return !!this.currentUserId &&
      this.experience.travelExperience.userId === this.currentUserId;
  }

  get formattedTravelExperienceDate() {
    return this.experience.travelExperience.lastModificationTime
            ? DateUtils.formatDate(this.experience.travelExperience.lastModificationTime)
            : DateUtils.formatDate(this.experience.travelExperience.creationTime)
    
  }

  transformAppreciationToText(appreciation: number) {
    const app = appreciationOptions.find(a => a.value === appreciation);
    return app?.key ?? undefined;
  }

  toggleMenu(): void {
    this.openMenu = !this.openMenu;
  }

  openExpansion(): void {
    this.openMenu = false;
    this.expand.emit(this.experience);
  }

  onEdit(): void {
    this.openMenu = false;
    this.edit.emit(this.experience.travelExperience);
  }

  onDelete(): void {
    this.openMenu = false;
    this.delete.emit(this.experience.travelExperience.id);
  }

  closeMenu(): void {
    this.openMenu = false;
  }
}