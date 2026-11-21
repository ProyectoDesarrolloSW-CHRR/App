import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Appreciation, FilterTravelExperienceRequestDTO, TravelExperienceDTO, TravelExperienceService } from 'src/app/proxy/travel-experiences';
import { TravelExperiencesList } from 'src/app/pages/travel-experiences/components/travel-experiences-list/travel-experiences-list';
import { TravelExperienceSearchForm, SearchCriteria } from './components/travel-experience-search-form/travel-experience-search-form';
import { ConfigStateService } from '@abp/ng.core';
import { Loader } from 'src/app/shared/components/loader/loader';
import { CreateTravelExperienceModal } from 'src/app/pages/travel-experiences/components/create-travel-experience-modal/create-travel-experience-modal';
import { ConfirmModal } from 'src/app/shared/components/confirm-modal/confirm-modal';

@Component({
  selector: 'app-travel-experiences-page',
  standalone: true,
  imports: [
    CommonModule,
    TravelExperiencesList,
    TravelExperienceSearchForm,
    Loader,
    CreateTravelExperienceModal,
    ConfirmModal
  ],
  templateUrl: './travel-experiences.html',
  styleUrls: ['./travel-experiences.scss']
})
export class TravelExperiencesPage implements OnInit {
  travelExperienceList: TravelExperienceDTO[] = [];

  keyword: string = '';
  appreciation?: Appreciation;

  currentPage: number = 1;
  itemsPerPage: number = 5;
  totalCount: number = 0;

  isLoading: boolean = false;

  currentUserId: string = '';

  selectedTravelExperience: TravelExperienceDTO | null = null;

  isEditTravelExperienceModalOpen: boolean = false;

  isConfirmDeleteModalOpen: boolean = false;
  isDeletingTravelExperience: boolean = false;

  travelExperienceToDelete: TravelExperienceDTO | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private config: ConfigStateService,
    private travelExperienceService: TravelExperienceService
  ) {}

  ngOnInit(): void {
    const user = this.config.getOne('currentUser');

    if (user) {
      this.currentUserId = user?.id ?? '';
    }

    this.route.queryParams.subscribe(params => {
      this.keyword = params['keyword'] || '';

      const appParam = params['appreciation'];

      if (appParam !== undefined && appParam !== null && appParam !== '') {
        this.appreciation = Number(appParam) as Appreciation;
      } else {
        this.appreciation = undefined;
      }

      this.currentPage = 1;
      this.fetchExperiences();
    });
  }

  fetchExperiences(): void {
    const request: FilterTravelExperienceRequestDTO = {
      pagingAndSorting: {
        skipCount: (this.currentPage - 1) * this.itemsPerPage,
        maxResultCount: this.itemsPerPage,
      },
      appreciation: this.appreciation as Appreciation,
      keyWord: this.keyword
    };

    this.isLoading = true;

    this.travelExperienceService
      .filterTravelExperiencesByFilter(request)
      .subscribe({
        next: res => {
          this.travelExperienceList = res?.items ?? [];
          this.totalCount = res?.totalCount ?? 0;
        },
        error: error => {
          console.error('Error loading travel experiences:', error);
          this.travelExperienceList = [];
          this.totalCount = 0;
        },
        complete: () => {
          this.isLoading = false;
        }
      });
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.fetchExperiences();
  }

  onSearchTravelExperiences(criteria: SearchCriteria): void {
    this.router.navigate(['/travel-experiences'], {
      queryParams: {
        keyword: criteria.keyword || null,
        appreciation: criteria.appreciation !== undefined ? criteria.appreciation : null
      }
    });
  }

  onEditTravelExperience(travelExperience: TravelExperienceDTO): void {
    this.selectedTravelExperience = travelExperience;
    this.isEditTravelExperienceModalOpen = true;
  }

  closeEditTravelExperienceModal(): void {
    if (this.isDeletingTravelExperience) return;

    this.isEditTravelExperienceModalOpen = false;
    this.selectedTravelExperience = null;
  }

  onTravelExperienceSaved(): void {
    this.closeEditTravelExperienceModal();
    this.fetchExperiences();
  }

  onDeleteTravelExperience(travelExperienceId: string): void {
    const travelExperience = this.travelExperienceList.find(
      te => te.id === travelExperienceId
    );

    if (!travelExperience) return;

    this.travelExperienceToDelete = travelExperience;
    this.isConfirmDeleteModalOpen = true;
  }

  cancelDeleteTravelExperience(): void {
    if (this.isDeletingTravelExperience) return;

    this.isConfirmDeleteModalOpen = false;
    this.travelExperienceToDelete = null;
  }

  confirmDeleteTravelExperience(): void {
    if (!this.travelExperienceToDelete || this.isDeletingTravelExperience) return;

    this.isDeletingTravelExperience = true;

    this.travelExperienceService
      .delete(this.travelExperienceToDelete.id ?? '')
      .subscribe({
        next: () => {
          this.isConfirmDeleteModalOpen = false;
          this.travelExperienceToDelete = null;

          if (this.travelExperienceList.length === 1 && this.currentPage > 1) {
            this.currentPage--;
          }

          this.fetchExperiences();
        },
        error: error => {
          console.error('Error deleting travel experience:', error);
        },
        complete: () => {
          this.isDeletingTravelExperience = false;
        }
      });
  }
}