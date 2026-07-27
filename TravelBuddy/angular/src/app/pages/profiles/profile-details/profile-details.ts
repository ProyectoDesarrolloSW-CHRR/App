import { Component, OnInit } from '@angular/core';
import { ProfileService, PublicProfileDTO } from 'src/app/proxy/profiles';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { environment } from 'src/environments/environment';
import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { TravelExperienceDTO, TravelExperienceService } from 'src/app/proxy/travel-experiences';
import { ProfileInfo } from './components/profile-info/profile-info';
import { TravelExperiencesList } from 'src/app/travel-experiences-list/travel-experiences-list';
import { ActivatedRoute } from '@angular/router';
import { Loader } from 'src/app/shared/components/loader/loader';

@Component({
  selector: 'app-profile-details',
  imports: [CommonModule, ProfileInfo, TravelExperiencesList, Loader],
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

  currentPage: number = 1;
  itemsPerPage: number = 5;
  totalCount: number = 0;

  currentUser: any;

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
    }).add(() => this.getTravelExperiences());
  }

  getTravelExperiences(): void {
    const pagedRequest: PagedAndSortedResultRequestDto = {
      skipCount: (this.currentPage - 1) * this.itemsPerPage,
      maxResultCount: this.itemsPerPage
    }
    
    this.isLoadingTravelExperiences = true;

    this.travelExperienceService
      .getListForUserByInputAndUserId(pagedRequest, this.user?.id ?? '').subscribe(teList => {
        this.travelExperienceList = teList?.items ?? [];
        this.totalCount = teList?.totalCount ?? 0
      }).add(() => this.isLoadingTravelExperiences = false);
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.getTravelExperiences();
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