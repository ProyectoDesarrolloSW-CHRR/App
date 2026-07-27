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
  imports: [CommonModule, Pagination, RouterModule],
  templateUrl: './travel-experiences-list.html',
  styleUrls: ['./travel-experiences-list.scss'],
})
export class TravelExperiencesList implements OnChanges {
  @Input() travelExperienceList: TravelExperienceDTO[] = [];
  @Input() totalCount: number = 0;
  @Input() currentPage: number = 1;
  @Input() itemsPerPage: number = 5;

  @Output() pageChange = new EventEmitter<number>();

  appreciations = Appreciation;

  detailedTravelExperienceList: DetailedTravelExperienceList[] = [];

  constructor(
    private destinationService: DestinationService,
    private profileService: ProfileService
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['travelExperienceList']) {
      this.detailedTravelExperienceList = [];
      this.travelExperienceList.forEach(te => {
        forkJoin({
          dest: this.destinationService.get(te?.destinationId ?? ''),
          user: this.profileService.getProfile(te?.userId ?? '')
        }).subscribe(({ dest, user }) => {
          const photoUrl = user.profilePhoto
            ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
            : 'assets/images/default-avatar.png';

          const imageUrls = te.images.map(image =>
            `${environment.apis.default.url}${image.imageUrl}`
          );

          this.detailedTravelExperienceList.push({
            travelExperience: te,
            destination: dest,
            user: user,
            photoUrl: photoUrl,
            imageUrls: imageUrls,
            currentImagePage: 1
          });
        })
      })
    }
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
}
