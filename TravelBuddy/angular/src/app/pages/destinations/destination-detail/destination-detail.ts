import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { DestinationDTO, DestinationService, CalificationService, CreateUpdateDestinationDTO } from 'src/app/proxy/destinations';
import { AuthService, ConfigStateService, PagedResultDto } from '@abp/ng.core';
import { MAX_RESULT_COUNTS } from 'src/app/constants';
import { DestinationInfo } from '../destination-info/destination-info';
import { DestinationComments } from '../destination-comments/destination-comments';
import { Pagination } from 'src/app/shared/components/pagination/pagination';
import { TravelExperiencesList } from 'src/app/pages/travel-experiences/components/travel-experiences-list/travel-experiences-list';
import { Appreciation, FilterTravelExperienceRequestDTO, TravelExperienceAppreciationsDto, TravelExperienceDTO, TravelExperienceService } from 'src/app/proxy/travel-experiences';
import { CreateTravelExperienceModal } from 'src/app/pages/travel-experiences/components/create-travel-experience-modal/create-travel-experience-modal';
import { Loader } from 'src/app/shared/components/loader/loader';
import { ConfirmModal } from 'src/app/shared/components/confirm-modal/confirm-modal';
import { TravelExperienceSearchForm, SearchCriteria } from '../../travel-experiences/components/travel-experience-search-form/travel-experience-search-form';
import { TravelExperienceAppreciations } from '../../travel-experiences/components/travel-experience-appreciations/travel-experience-appreciations';
import { CalificationAverage, CalificationDTO, CalificationResponseDTO, CalificationsRequestDTO, CreateUpdateCalificationDTO } from 'src/app/proxy/califications';
import { CreateFavDestinationDTO } from 'src/app/proxy/favorite-destinations';
import { CreateCalificationModal } from '../create-calification-modal/create-calification-modal';
import { AddButton } from 'src/app/shared/components/add-button/add-button';
import { CountsPerRating } from '../counts-per-rating/counts-per-rating';

@Component({
  selector: 'app-destination-detail',
  standalone: true,
  imports: [
    DestinationInfo,
    DestinationComments,
    TravelExperiencesList,
    Pagination,
    CreateTravelExperienceModal,
    CreateCalificationModal,
    TravelExperienceSearchForm,
    TravelExperienceAppreciations,
    Loader,
    ConfirmModal,
    AddButton,
    CountsPerRating
  ],
  templateUrl: './destination-detail.html',
  styleUrl: './destination-detail.scss'
})
export class DestinationDetail implements OnInit {
  destination!: DestinationDTO;
  califications: CalificationResponseDTO[] = [];
  isFavourite: boolean = false;
  idFavList: string | null = null;
  comment = '';
  selectedRating = 0;
  user: any;
  userCalification: CalificationResponseDTO | null = null;
  travelExperienceList: TravelExperienceDTO[] = [];
  keyWord: string = '';
  appreciation?: Appreciation;
  isLoadingTravelExperiences: boolean = true;
  isLoadingComments: boolean = true;
  totalCount: number = 0;
  currentPage: number = 1;
  itemsPerPage: number = MAX_RESULT_COUNTS;
  totalCountTE: number = 0;
  currentPageTE: number = 1;
  itemsPerPageTE: number = MAX_RESULT_COUNTS;
  isCreateTravelExperienceModalOpen: boolean = false;
  isCreateCalificationModalOpen: boolean = false;
  selectedTravelExperience: TravelExperienceDTO | null = null;
  selectedCalification: CalificationDTO | null = null;
  isConfirmDeleteModalOpen: boolean = false;
  travelExperienceToDeleteId: string | null = null;
  isDeletingTravelExperience: boolean = false;
  appreciationsData: TravelExperienceAppreciationsDto | null = null;
  calificationAverage: CalificationAverage | null = null;

  constructor(
    private route: ActivatedRoute,
    private destinationService: DestinationService,
    private config: ConfigStateService,
    private authService: AuthService,
    private calificationService: CalificationService,
    private travelExperienceService: TravelExperienceService
  ) { }

  ngOnInit() {
    this.user = this.config.getOne('currentUser');

    if (!this.user) {
      this.authService.navigateToLogin();
      return;
    }

    this.route.data.subscribe(data => {
      const dest = data['destinationData'];
      if (!dest) return;

      const {
        id,
        ...createUpdateDestDTO
      } = dest;
      this.destinationService
        .create(createUpdateDestDTO as CreateUpdateDestinationDTO)
        .subscribe(d => {
          this.destination = d;
          this.getDestinationAverageAndCountCalifications();
          this.loadCalifications();
          this.isInFavouriteList();
          this.onSearchTravelExperiences();
        });
    });
  }

  openCreateTravelExperienceModal(): void {
    this.selectedTravelExperience = null;
    this.isCreateTravelExperienceModalOpen = true;
  }

  onOpenCreateCalificationModal(newVal: boolean): void {
    this.selectedCalification = null;
    this.isCreateCalificationModalOpen = newVal;
  }

  onEditTravelExperience(travelExperience: TravelExperienceDTO): void {
    this.selectedTravelExperience = travelExperience;
    this.isCreateTravelExperienceModalOpen = true;
  }

  onEditCalification(calification: CalificationDTO): void {
    this.selectedCalification = calification;
    this.isCreateCalificationModalOpen = true;
  }

  closeCreateTravelExperienceModal(): void {
    this.isCreateTravelExperienceModalOpen = false;
    this.selectedTravelExperience = null;
  }

  closeCreateCalificationModal(): void {
    this.isCreateCalificationModalOpen = false;
    this.selectedCalification = null;
  }

  onTravelExperienceSaved(): void {
    this.isCreateTravelExperienceModalOpen = false;
    this.selectedTravelExperience = null;
    this.currentPageTE = 1;
    this.onSearchTravelExperiences();
  }

  onCalificationSaved(): void {
    this.isCreateCalificationModalOpen = false;
    this.selectedCalification = null;
    this.loadCalifications();
    this.getDestinationAverageAndCountCalifications();
  }

  onDeleteTravelExperience(id: string): void {
    this.travelExperienceToDeleteId = id;
    this.isConfirmDeleteModalOpen = true;
  }

  cancelDeleteTravelExperience(): void {
    if (this.isDeletingTravelExperience) return;
    this.isConfirmDeleteModalOpen = false;
    this.travelExperienceToDeleteId = null;
  }

  confirmDeleteTravelExperience(): void {
    if (this.isDeletingTravelExperience || !this.travelExperienceToDeleteId) return;

    this.isDeletingTravelExperience = true;

    this.travelExperienceService
      .delete(this.travelExperienceToDeleteId)
      .subscribe({
        next: () => {
          this.isConfirmDeleteModalOpen = false;
          this.travelExperienceToDeleteId = null;
          this.isDeletingTravelExperience = false;
          this.onSearchTravelExperiences();
        },

        error: (error: any) => {
          console.error('Error deleting travel experience:', error);
          this.isDeletingTravelExperience = false;
        }
      });
  }

  onSearchTravelExperiences(criteria?: SearchCriteria) {
    this.currentPageTE = 1;
    if (criteria) {
      this.keyWord = criteria.keyword;
      this.appreciation = criteria.appreciation;
    }

    this.performSearchTravelExperiences();
  }

  performSearchTravelExperiences(): void {
    const request: FilterTravelExperienceRequestDTO = {
      pagingAndSorting: {
        skipCount: (this.currentPageTE - 1) * this.itemsPerPageTE,
        maxResultCount: this.itemsPerPageTE
      },
      keyWord: this.keyWord ?? '',
      appreciation: this.appreciation as Appreciation,
      destinationId: this.destination?.id ?? '',
    };

    this.isLoadingTravelExperiences = true;

    this.travelExperienceService
      .filterTravelExperiencesByFilter(request)
      .subscribe((teList: PagedResultDto<TravelExperienceDTO>) => {
        this.travelExperienceList = teList?.items ?? [];
        this.totalCountTE = teList?.totalCount ?? 0;

        if (this.travelExperienceList.length > 0) {
          this.travelExperienceService
            .getTravelExperienceAppreciationsByDestinationId(this.destination?.id ?? '')
            .subscribe({
              next: (data: TravelExperienceAppreciationsDto) => {
                this.appreciationsData = data;
              },
              error: (err : any) => {
                console.error('Error fetching travel experience appreciations:', err);
                this.appreciationsData = null;
              }
            });
        } else {
          this.appreciationsData = null;
        }
      })
      .add(() => {
        this.isLoadingTravelExperiences = false;
      });
  }

  onTravelExperiencePageChange(page: number) {
    this.currentPageTE = page;
    this.performSearchTravelExperiences();
  }

  isInFavouriteList() {
    this.destinationService
      .getDestinationInFavouriteListByIdDestination(this.destination?.id ?? '', { skipHandleError: true })
      .subscribe({
        next: (favDest) => {
          this.isFavourite = !!favDest?.id;
          this.idFavList = favDest?.id ?? null;
        },
        error: () => {
          this.isFavourite = false;
          this.idFavList = null;
        }
      });
  }

  addToFavouriteList() {
    const createFavDest: CreateFavDestinationDTO = {
      destinationId: this.destination?.id ?? ''
    };

    this.destinationService.addDestinationToFavListByCreateFavDestinationDTO(createFavDest)
      .subscribe(fav => {
        this.isFavourite = true;
        this.idFavList = fav?.id ?? '';
      });
  }

  deleteFromFavouriteList() {
    this.destinationService.deleteDestinationFromFavouriteListByIdFavDest(this?.idFavList ?? '')
      .subscribe(() => {
        this.isFavourite = false;
        this.idFavList = null;
      });
  }

  onToggleFavourite() {
    if (this.isFavourite) this.deleteFromFavouriteList();
    else this.addToFavouriteList();
  }

  getDestinationAverageAndCountCalifications() {
    this.destinationService.getCalificationAverageForDestination(this.destination.id ?? '').subscribe(res => {
      this.destination.countCalifications = res.totalCount ?? 0;
      this.destination.avgCalification = res.average ?? 0;
      this.calificationAverage = res;
    })
  }

  loadCalifications() {
    this.currentPage = 1;
    this.performLoadCalifications();
  }

  performLoadCalifications() {
    this.isLoadingComments = true;
    this.califications = [];
    if (this.currentPage === 1) {
      this.userCalification = null;
    }

    const calificationRequest: CalificationsRequestDTO = {
      pagingAndSorting: {
        skipCount: (this.currentPage - 1) * this.itemsPerPage,
        maxResultCount: this.itemsPerPage
      },
      destinationId: this.destination.id
    };

    this.destinationService
      .getCalificationsByCalificationsRequestDTO(calificationRequest)
      .subscribe(async cals => {
        this.totalCount = cals?.totalCount ?? 0;

        for (const cal of cals?.items ?? []) {
          const username =
            cal.calification.userId === this.user.id
              ? `${cal.userName} (you)`
              : cal.userName;

          cal.userName = username;

          if (cal.calification.userId === this.user.id) {
            this.userCalification = cal;
            this.califications.unshift(cal);
          } else {
            this.califications.push(cal);
          }
        }
      })
      .add(() => {
        this.isLoadingComments = false;
      });
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.performLoadCalifications();
  }

  onRatingSelected(rating: number) {
    this.selectedRating = rating;
  }

  onCommentChange(value: string) {
    this.comment = value;
  }

  onEdit(cal: CalificationDTO) {
    this.selectedRating = cal.rating;
    this.comment = cal?.comment ?? '';
  }

  createUpdateCalification() {
    if (!this.selectedRating || !this.comment.trim()) return;

    const cal = this.userCalification?.calification;
    const destinationId = cal?.destinationId ?? '';

    if (this.userCalification) {
      this.calificationService
        .update(cal?.id ?? '',
          {
            destinationId,
            rating: this.selectedRating,
            comment: this.comment
          }
        )
        .subscribe(() => {
          this.userCalification!.calification.rating = this.selectedRating;
          this.userCalification!.calification.comment = this.comment;
          this.userCalification!.calification.lastModificationTime = new Date();
          this.resetForm();
          this.getDestinationAverageAndCountCalifications();
        });
      return;
    }

    const createUpdateCalificationDTO: CreateUpdateCalificationDTO = {
      destinationId: this.destination?.id ?? '',
      rating: this.selectedRating,
      comment: this.comment
    };

    this.destinationService
      .createCalificationByCreateUpdateCalificationDTO(
        createUpdateCalificationDTO
      )
      .subscribe(() => {
        this.resetForm();
        this.getDestinationAverageAndCountCalifications();
        this.loadCalifications();
      });
  }

  deleteCalification(id: string) {
    this.calificationService
      .delete(id)
      .subscribe(() => {
        this.loadCalifications();
        this.getDestinationAverageAndCountCalifications();
      });
  }

  resetForm() {
    this.comment = '';
    this.selectedRating = 0;
  }

  hasUserCalification(): boolean {
    return !!this.userCalification;
  }
}