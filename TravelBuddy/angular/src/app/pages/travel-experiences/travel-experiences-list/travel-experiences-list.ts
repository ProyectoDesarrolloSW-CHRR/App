import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { forkJoin } from 'rxjs';
import { TravelExperienceDTO } from 'src/app/proxy/travel-experiences';
import { ProfileService } from 'src/app/proxy/profiles';
import { DestinationService } from 'src/app/proxy/destinations';
import { environment } from 'src/environments/environment';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { TravelExperienceExpansion } from '../travel-experience-expansion/travel-experience-expansion';
import { DetailedTravelExperienceList, TravelExperienceCard } from '../travel-experience-card/travel-experience-card';

@Component({
  selector: 'app-travel-experiences-list',
  standalone: true,
  imports: [
    Pagination,
    TravelExperienceExpansion,
    TravelExperienceCard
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

            const imageUrls = (te.images ?? []).map(
              image => `${environment.apis.default.url}${image.imageUrl}`
            );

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

  onPageChange(page: number): void {
    this.pageChange.emit(page);
  }

  openExpansion(experience: DetailedTravelExperienceList): void {
    this.expandedTravelExperience = experience;
  }

  closeExpansion(): void {
    this.expandedTravelExperience = null;
  }

  onEdit(travelExperience: TravelExperienceDTO): void {
    this.expandedTravelExperience = null;
    this.edit.emit(travelExperience);
  }

  onDelete(travelExperienceId: string): void {
    this.expandedTravelExperience = null;
    this.delete.emit(travelExperienceId);
  }
}