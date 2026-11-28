import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { forkJoin } from 'rxjs';
import { Appreciation, appreciationOptions, TravelExperienceDTO } from 'src/app/proxy/travel-experiences';
import { PublicProfileDTO, ProfileService } from 'src/app/proxy/profiles';
import { DestinationDTO, DestinationService } from 'src/app/proxy/destinations';
import { environment } from 'src/environments/environment';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { DotsIcon } from '../../../../shared/icons/dots-icon/dots-icon';
import { EditIcon } from '../../../../shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from '../../../../shared/icons/delete-icon/delete-icon';
import { TravelExperienceExpansion } from '../travel-experience-expansion/travel-experience-expansion';
import { DateUtils } from 'src/app/shared/helpers/DateUtils';
import { ExpandIcon } from 'src/app/shared/icons/expand-icon/expand-icon';
import { MultipleImagesIcon } from 'src/app/shared/icons/multiple-images-icon/multiple-images-icon';
import { UserBadge } from 'src/app/shared/components/user-badge/user-badge';

export interface DetailedTravelExperienceList {
  destination: DestinationDTO;
  travelExperience: TravelExperienceDTO;
  user: PublicProfileDTO;
  photoUrl: string;
  imageUrls: string[];
}

@Component({
  selector: 'app-travel-experiences-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    Pagination,
    DotsIcon,
    EditIcon,
    DeleteIcon,
    ExpandIcon,
    TravelExperienceExpansion,
    MultipleImagesIcon,
    UserBadge
],
  templateUrl: './travel-experiences-list.html',
  styleUrls: ['./travel-experiences-list.scss'],
})
export class TravelExperiencesList implements OnChanges {
  @Input() travelExperienceList: TravelExperienceDTO[] = [];
  @Input() totalCount: number = 0;
  @Input() currentPage: number = 1;
  @Input() itemsPerPage: number = 5;
  @Input() currentUserId: string | null = null;
  @Input() showResultsInfo: boolean = true;
  @Input() paginationPosition: 'fixed' | 'inline' = 'fixed';

  @Output() edit = new EventEmitter<TravelExperienceDTO>();
  @Output() pageChange = new EventEmitter<number>();
  @Output() delete = new EventEmitter<string>();

  appreciations = Appreciation;
  openMenuId: string | null = null;
  detailedTravelExperienceList: DetailedTravelExperienceList[] = [];
  expandedTravelExperience: DetailedTravelExperienceList | null = null;

  constructor(
    private destinationService: DestinationService,
    private profileService: ProfileService
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (!changes['travelExperienceList']) return;

    if (this.travelExperienceList.length === 0) {
      this.detailedTravelExperienceList = [];
      this.expandedTravelExperience = null;
      return;
    }

    const requests = this.travelExperienceList.map(te =>
      forkJoin({
        dest: this.destinationService.get(te?.destinationId ?? ''),
        user: this.profileService.getProfile(te?.userId ?? '')
      })
    );

    forkJoin(requests).subscribe({
      next: results => {
        this.detailedTravelExperienceList = results.map(
          ({ dest, user }, index) => {
            const te = this.travelExperienceList[index];

            const photoUrl = user.profilePhoto
              ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
              : 'assets/images/default-avatar.png';

            const imageUrls = (te.images ?? []).map(image => `${environment.apis.default.url}${image.imageUrl}`);

            return {
              travelExperience: te,
              destination: dest,
              user,
              photoUrl,
              imageUrls
            };
          }
        );

        if (this.expandedTravelExperience) {
          const updatedExperience = this.detailedTravelExperienceList.find(
            item =>
              item.travelExperience.id ===
              this.expandedTravelExperience?.travelExperience.id
          );

          this.expandedTravelExperience = updatedExperience ?? null;
        }
      },
      error: error => {
        console.error('Error loading travel experiences details:', error);
        this.detailedTravelExperienceList = [];
        this.expandedTravelExperience = null;
      }
    });
  }

  isOwner(travelExperience: TravelExperienceDTO): boolean {
    return !!this.currentUserId &&
      travelExperience.userId === this.currentUserId;
  }

  formatTravelExperienceDate(date: Date) {
    return DateUtils.formatDate(date);
  }

  toggleMenu(travelExperienceId: string): void {
    this.openMenuId =
      this.openMenuId === travelExperienceId ? null : travelExperienceId;
  }

  transformAppreciationToText(appreciation: number) {
    const app = appreciationOptions.find(a => a.value === appreciation);
    return app?.key ?? undefined;
  }

  onPageChange(page: number): void {
    this.pageChange.emit(page);
  }

  openExpansion(experience: DetailedTravelExperienceList): void {
    this.openMenuId = null;
    this.expandedTravelExperience = experience;
  }

  closeExpansion(): void {
    this.expandedTravelExperience = null;
  }

  onEdit(travelExperience: TravelExperienceDTO): void {
    this.openMenuId = null;
    this.expandedTravelExperience = null;
    this.edit.emit(travelExperience);
  }

  onDelete(travelExperience: TravelExperienceDTO): void {
    this.openMenuId = null;
    this.expandedTravelExperience = null;
    this.delete.emit(travelExperience.id);
  }

  closeMenu(): void {
    this.openMenuId = null;
  }
}