import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { StarRatingComponent } from 'src/app/star-rating/star-rating';
import { DestinationDTO, DestinationService, CalificationDTO, CalificationService } from 'src/app/proxy/destinations';
import { CommonModule } from '@angular/common';
import { IdentityUserService } from '@abp/ng.identity/proxy';
import { FormsModule } from '@angular/forms';
import { ConfigStateService } from '@abp/ng.core';
import { LocationIcon } from 'src/app/shared/icons/location-icon/location-icon';
import { PopulationIcon } from 'src/app/shared/icons/population-icon/population-icon';
import { EditIcon } from 'src/app/shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from 'src/app/shared/icons/delete-icon/delete-icon';

export interface Calification {
  calification: CalificationDTO;
  userName: string;
}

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
  califications: Calification[] = [];

  comment = '';
  selectedRating = 0;
  
  user: any;
  userCalification: CalificationDTO | null = null;

  constructor(
    private route: ActivatedRoute,
    private destinationService: DestinationService,
    private identityUserService: IdentityUserService,
    private config: ConfigStateService,
    private calificationService: CalificationService
  ) {}

  ngOnInit() {
    this.user = this.config.getOne('currentUser');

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
        for (const cal of cals) {
          const user = await this.identityUserService
            .get(cal.userId)
            .toPromise();

          const entry = {
            calification: cal,
            userName:
              user.id === this.user.id
                ? `${user.userName} (you)`
                : user.userName
          };

          if (user.id === this.user.id) {
            this.userCalification = cal;
            this.califications.unshift(entry);
          } else {
            this.califications.push(entry);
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
        .update(this.userCalification.id, {
          destinationId: this.userCalification.destinationId,
          rating: this.selectedRating,
          comment: this.comment
        })
        .subscribe(() => {
          this.userCalification!.rating = this.selectedRating;
          this.userCalification!.comment = this.comment;
          this.userCalification!.lastModificationTime = new Date();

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

