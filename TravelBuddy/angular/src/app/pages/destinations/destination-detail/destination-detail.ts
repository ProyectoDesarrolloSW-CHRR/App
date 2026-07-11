import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { StarRatingComponent } from 'src/app/star-rating/star-rating';
import { DestinationDTO, DestinationService, CalificationDTO, CalificationService, CalificationResponseDTO, CreateFavDestinationDTO, CreateUpdateDestinationDTO, CreateUpdateCalificationDTO, CalificationsRequestDTO } from 'src/app/proxy/destinations';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { LocationIcon } from 'src/app/shared/icons/location-icon/location-icon';
import { PopulationIcon } from 'src/app/shared/icons/population-icon/population-icon';
import { EditIcon } from 'src/app/shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from 'src/app/shared/icons/delete-icon/delete-icon';
import { AddToFavListIcon } from 'src/app/shared/icons/add-to-fav-list-icon/add-to-fav-list-icon';
import { MAX_RESULT_COUNTS } from 'src/app/constants';

@Component({
  selector: 'app-destination-detail',
  imports: [
    StarRatingComponent,
    CommonModule,
    FormsModule,
    LocationIcon,
    PopulationIcon,
    EditIcon,
    RouterModule,
    DeleteIcon,
    AddToFavListIcon
  ],
  templateUrl: './destination-detail.html',
  styleUrl: './destination-detail.scss'
})
export class DestinationDetail implements OnInit {
  destination!: DestinationDTO
  califications: CalificationResponseDTO[] = []

  isFavourite: boolean = false
  idFavList: string | null = null

  comment = ''
  selectedRating = 0
  
  user: any
  userCalification: CalificationResponseDTO | null = null

  constructor(
    private route: ActivatedRoute,
    private destinationService: DestinationService,
    private config: ConfigStateService,
    private authService: AuthService,
    private calificationService: CalificationService
  ) {}

  ngOnInit() {
    this.user = this.config.getOne('currentUser');

    if (!this.user) this.authService.navigateToLogin()

    this.route.paramMap.subscribe(params => {
      const apiId = Number(params.get('apiId'));

      this.destinationService
        .getDestinationByApiIdFromApiByApiId(apiId)
        .subscribe(dest => {
          const { id, ...createUpdateDestDTO } = dest

          this.destinationService.create(createUpdateDestDTO as CreateUpdateDestinationDTO).subscribe(d => {
            this.destination = d
            this.getAverage()
            this.getCountCalifications()
            this.loadCalifications()
            this.isInFavouriteList()
          })
        });
    });
  }

  isInFavouriteList() {
    this.destinationService.getDestinationInFavouriteListByIdDestination(this.destination?.id ?? '').subscribe(favDest => {
      this.isFavourite = favDest.destination.name !== null
      this.idFavList = favDest?.id ?? ''
    })
  }

  getAverage() {
    this.destinationService.getAvgCalificationByDestinationIdByDestinationId(this.destination?.id ?? '').subscribe(avg => {
      this.destination.avgCalification = avg
    })
  }

  getCountCalifications() {
    this.destinationService.getCalificationsCountByDestinationIdByDestinationId(this.destination?.id ?? '').subscribe(count => {
      this.destination.countCalifications = count
    })
  }

  loadCalifications() {
    this.califications = [];
    this.userCalification = null;

    const calificationRequest: CalificationsRequestDTO = {
      pagingAndSorting: {
        skipCount: 0,
        maxResultCount: MAX_RESULT_COUNTS
      },
      destinationId: this.destination.id
    }

    this.destinationService
      .getCalificationsByCalificationsRequestDTO(calificationRequest)
      .subscribe(async cals => {
        for (const cal of cals?.items ?? []) {
          const username = cal.calification.userId === this.user.id ? `${cal.userName} (you)` : cal.userName

          cal.userName = username

          if (cal.calification.userId === this.user.id) {
            this.userCalification = cal;
            this.califications.unshift(cal);
          } else {
            this.califications.push(cal);
          }
        }
      });
  }

  onRatingSelected(rating: number) {
    this.selectedRating = rating;
  }

  onEdit(cal: CalificationDTO) {
    this.selectedRating = cal.rating;
    this.comment = cal?.comment ?? '';

    setTimeout(() => {
      document
        .getElementById('comment-section')
        ?.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });
  }

  createUpdateCalification() {
    if (!this.selectedRating || !this.comment.trim()) return;

    const cal = this.userCalification?.calification;
    const destinationId = cal?.destinationId ?? ''

    if (this.userCalification) {
      this.calificationService
        .update(cal?.id ?? '', {
          destinationId,
          rating: this.selectedRating,
          comment: this.comment
        })
        .subscribe(() => {
          this.userCalification!.calification.rating = this.selectedRating;
          this.userCalification!.calification.comment = this.comment;
          this.userCalification!.calification.lastModificationTime = new Date();

          this.resetForm()
          this.getAverage()
          this.getCountCalifications()
        });

      return;
    }

    const createUpdateCalificationDTO : CreateUpdateCalificationDTO = {
      destinationId: this.destination?.id ?? '',
      rating: this.selectedRating,
      comment: this.comment
    }

    this.destinationService
      .createCalificationByCreateUpdateCalificationDTO(createUpdateCalificationDTO)
      .subscribe(() => {
        this.resetForm();
        this.getAverage()
        this.getCountCalifications()
        this.loadCalifications();
      });
  }

  deleteCalification(id: string) {
    this.calificationService.delete(id).subscribe(() => {
      this.loadCalifications();
      this.getAverage()
      this.getCountCalifications()
    })
  }

  resetForm() {
    this.comment = '';
    this.selectedRating = 0;
  }

  hasUserCalification(): boolean {
    return !!this.userCalification;
  }

  addToFavouriteList() {
    const createFavDest : CreateFavDestinationDTO = {
      destinationId: this.destination?.id ?? '',
    }

    this.destinationService.addDestinationToFavListByCreateFavDestinationDTO(createFavDest).subscribe(fav => {
      this.isFavourite = true
      this.idFavList = fav?.id ?? ''
    })
  }

  deleteFromFavouriteList() {
    this.destinationService.deleteDestinationFromFavouriteListByIdFavDest(this?.idFavList ?? '').subscribe(_ => {
      this.isFavourite = false
      this.idFavList = null
    })
  }
}

