import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { StarRatingComponent } from 'src/app/star-rating/star-rating';
import { DestinationDTO, DestinationService, CalificationDTO, CalificationService, CalificationResponseDTO } from 'src/app/proxy/destinations';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService, ConfigStateService } from '@abp/ng.core';
import { LocationIcon } from 'src/app/shared/icons/location-icon/location-icon';
import { PopulationIcon } from 'src/app/shared/icons/population-icon/population-icon';
import { EditIcon } from 'src/app/shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from 'src/app/shared/icons/delete-icon/delete-icon';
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
    DeleteIcon
  ],
  templateUrl: './destination-detail.html',
  styleUrl: './destination-detail.scss'
})
export class DestinationDetail implements OnInit {
  destination!: DestinationDTO;
  califications: CalificationResponseDTO[] = [];

  comment = '';
  selectedRating = 0;
  
  user: any;
  userCalification: CalificationResponseDTO | null = null;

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
          this.destination = dest;
          this.loadCalifications();
        });
    });
  }

  loadCalifications() {
    this.califications = [];
    this.userCalification = null;

    this.destinationService
      .getCalificationsByDestDTO(this.destination)
      .subscribe(async cals => {
        console.log(cals)
        for (const cal of cals) {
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
    this.comment = cal.comment;

    setTimeout(() => {
      document
        .getElementById('comment-section')
        ?.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });
  }

  createUpdateCalification() {
    if (!this.selectedRating || !this.comment.trim()) return;

    if (this.userCalification) {
      this.calificationService
        .update(this.userCalification.calification.id, {
          destinationId: this.userCalification.calification.destinationId,
          rating: this.selectedRating,
          comment: this.comment
        })
        .subscribe(() => {
          this.userCalification!.calification.rating = this.selectedRating;
          this.userCalification!.calification.comment = this.comment;
          this.userCalification!.calification.lastModificationTime = new Date();

          this.resetForm();
        });

      return;
    }

    this.destinationService
      .createCalificationByDestDTOAndRatingAndComment(
        this.destination,
        this.selectedRating,
        this.comment
      )
      .subscribe(() => {
        this.resetForm();
        this.loadCalifications();
      });
  }

  deleteCalification(id: string) {
    this.calificationService.delete(id).subscribe(() => {
      this.loadCalifications();
    })
  }

  resetForm() {
    this.comment = '';
    this.selectedRating = 0;
  }

  hasUserCalification(): boolean {
    return !!this.userCalification;
  }
}

