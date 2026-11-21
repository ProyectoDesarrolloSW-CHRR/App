import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { Appreciation, appreciationOptions } from 'src/app/proxy/travel-experiences';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { PublicProfileDTO, ProfileService } from 'src/app/proxy/profiles';
import { TravelExperienceDTO } from 'src/app/proxy/travel-experiences';
import { DestinationDTO, DestinationService } from 'src/app/proxy/destinations';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { forkJoin } from 'rxjs';
import { environment } from 'src/environments/environment';
import { DotsIcon } from '../../../../shared/icons/dots-icon/dots-icon';
import { EditIcon } from '../../../../shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from '../../../../shared/icons/delete-icon/delete-icon';

export interface DetailedTravelExperienceList {
  destination: DestinationDTO;
  travelExperience: TravelExperienceDTO;
  user: PublicProfileDTO;
  photoUrl: string;
  imageUrls: string[];
  currentImagePage?: number;
}

@Component({
  selector: 'app-travel-experiences-list',
  standalone: true,
  imports: [CommonModule, Pagination, RouterModule, DotsIcon, EditIcon, DeleteIcon],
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

  constructor(
    private destinationService: DestinationService,
    private profileService: ProfileService
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (!changes['travelExperienceList']) return;

    if (this.travelExperienceList.length === 0) {
      this.detailedTravelExperienceList = [];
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
        this.detailedTravelExperienceList =
          results.map(({ dest, user }, index) => {
            const te = this.travelExperienceList[index];
            const photoUrl = user.profilePhoto
              ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
              : 'assets/images/default-avatar.png';
            const imageUrls = te.images.map(image =>
              `${environment.apis.default.url}${image.imageUrl}`
            );
            return {
              travelExperience: te,
              destination: dest,
              user: user,
              photoUrl: photoUrl,
              imageUrls: imageUrls,
              currentImagePage: 1
            };
          });
      },
      error: error => {
        console.error('Error loading travel experiences details:', error);
        this.detailedTravelExperienceList = [];
      }
    });
  }

  isOwner(travelExperience: TravelExperienceDTO): boolean {
    return !!this.currentUserId && travelExperience.userId === this.currentUserId;
  }

  toggleMenu(travelExperienceId: string): void {
    if (this.openMenuId === travelExperienceId) this.openMenuId = null;
    else this.openMenuId = travelExperienceId;
  }

  transformAppreciationToText(appreciation: number) {
    const app = appreciationOptions.find(a => a.value === appreciation);
    return app?.key ?? undefined;
  }

  onPageChange(page: number) {
    this.pageChange.emit(page);
  }

  onImagePageChange(page: number, index: number) {
    this.detailedTravelExperienceList[index].currentImagePage = page;
  }

  onEdit(travelExperience: TravelExperienceDTO): void {
    this.openMenuId = null;
    this.edit.emit(travelExperience);
  }

  onDelete(travelExperience: TravelExperienceDTO): void {
    this.openMenuId = null;
    this.delete.emit(travelExperience.id);
  }

  closeMenu(): void {
    this.openMenuId = null;
  }
}
