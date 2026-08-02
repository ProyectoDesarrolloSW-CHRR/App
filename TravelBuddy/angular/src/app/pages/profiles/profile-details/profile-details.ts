import { Component, OnInit } from '@angular/core';
import { ProfileService, PublicProfileDTO } from 'src/app/proxy/profiles';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { environment } from 'src/environments/environment';
import { AuthService, ConfigStateService } from '@abp/ng.core';
import { Appreciation, FilterTravelExperiencesByUserRequestDTO, TravelExperienceDTO, TravelExperienceService } from 'src/app/proxy/travel-experiences';
import { ProfileInfo } from './components/profile-info/profile-info';
import { TravelExperiencesList } from 'src/app/travel-experiences-list/travel-experiences-list';
import { ActivatedRoute } from '@angular/router';
import { Loader } from 'src/app/shared/components/loader/loader';
import { SearchCriteria, TravelExperienceSearchForm } from '../../travel-experiences/components/travel-experience-search-form/travel-experience-search-form';
import { CreateTravelExperienceModal } from 'src/app/create-travel-experience-modal/create-travel-experience-modal';
import { ConfirmModal } from 'src/app/shared/components/confirm-modal/confirm-modal';

@Component({
  selector: 'app-profile-details',
  imports: [CommonModule, ProfileInfo, TravelExperiencesList, Loader, TravelExperienceSearchForm, CreateTravelExperienceModal, ConfirmModal],
  templateUrl: './profile-details.html',
  styleUrls: ['./profile-details.scss'],
})
export class ProfileDetails implements OnInit {

  user?: PublicProfileDTO;
  photoUrl?: string;
  uploading = false;
  error?: string;
  travelExperienceList: TravelExperienceDTO[] = [];
  isLoadingTravelExperiences: boolean = false;
  keyWord: string = '';
  appreciation?: Appreciation;
  currentPage: number = 1;
  itemsPerPage: number = 5;
  totalCount: number = 0;
  currentUser: any;
  selectedTravelExperience: TravelExperienceDTO | null = null;
  isCreateTravelExperienceModalOpen = false;
  isConfirmDeleteModalOpen = false;
  travelExperienceToDeleteId: string | null = null;
  isDeletingTravelExperience = false;

  constructor(
    private config: ConfigStateService,
    private authService: AuthService,
    private profileService: ProfileService,
    private travelExperienceService: TravelExperienceService,
    private route: ActivatedRoute,
    private http: HttpClient
  ) { }

  ngOnInit(): void {
    this.currentUser = this.config.getOne("currentUser")

    if (!this.currentUser) this.authService.navigateToLogin()

    this.route.paramMap.subscribe(params => {
      const userName = params.get('userName') ?? '';

      this.getUserInformation(userName);
    });
  }

  getUserInformation(username: string): void {
    this.profileService.getProfileByUserName(username).subscribe({
      next: user => {
        this.user = user;
        this.photoUrl = user.profilePhoto
          ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
          : 'assets/images/default-avatar.png';
      },
      error: () => this.error = 'profile cannot be loaded'
    }).add(() => this.onSearchTravelExperiences());
  }

  onSearchTravelExperiences(criteria?: SearchCriteria): void {
    this.currentPage = 1;

    if (criteria) {
      this.keyWord = criteria.keyword;
      this.appreciation = criteria.appreciation;
    }

    this.performSearchTravelExperiences();
  }

  performSearchTravelExperiences(): void {
    const request: FilterTravelExperiencesByUserRequestDTO = {
      pagingAndSorting:  {
        skipCount: (this.currentPage - 1) * this.itemsPerPage,
        maxResultCount: this.itemsPerPage
      },
      userId: this.user?.id ?? '',
      keyWord: this.keyWord ?? '',
      appreciation: this.appreciation as Appreciation
    }
    
    this.isLoadingTravelExperiences = true;

    this.travelExperienceService
      .filterTravelExperiencesForUserByFilter(request).subscribe(teList => {
        this.travelExperienceList = teList?.items ?? [];
        this.totalCount = teList?.totalCount ?? 0
      }).add(() => this.isLoadingTravelExperiences = false);
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.performSearchTravelExperiences();
  }

  onEditTravelExperience(travelExperience: TravelExperienceDTO): void {
    this.selectedTravelExperience = travelExperience;
    this.isCreateTravelExperienceModalOpen = true;
  }

  closeCreateTravelExperienceModal(): void {
    this.isCreateTravelExperienceModalOpen = false;
    this.selectedTravelExperience = null;
  }

  onTravelExperienceSaved(): void {
    this.isCreateTravelExperienceModalOpen = false;
    this.selectedTravelExperience = null;
    this.currentPage = 1;
    this.performSearchTravelExperiences();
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
          this.performSearchTravelExperiences();
        },
        error: error => {
          console.error('Error deleting travel experience:', error);
          this.isDeletingTravelExperience = false;
        }
      });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];

    if (!['image/png', 'image/jpeg'].includes(file.type)) {
      this.error = 'Solo se permiten imágenes PNG o JPG';
      return;
    }

    const formData = new FormData();
    formData.append('file', file);

    this.uploading = true;

    this.http.post(
      `${environment.apis.default.url}/api/profile/upload-photo`,
      formData
    ).subscribe({
      next: () => {
        this.photoUrl = `${environment.apis.default.url}/api/profile/photo/${this.user.id}?t=${Date.now()}`;
        this.uploading = false;
      },
      error: () => {
        this.error = 'Error al subir la imagen';
        this.uploading = false;
      }
    });
  }
}