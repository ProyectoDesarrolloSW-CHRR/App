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
    RouterModule
  ],
  templateUrl: './destination-detail.html',
  styleUrl: './destination-detail.scss'
})
export class DestinationDetail implements OnInit {
  destination!: DestinationDTO;
  califications: Calification[] = [];
  comment: string = '';
  selectedRating: number = 0;
  editingCalification: CalificationDTO | null = null;
  user: any;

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
          this.getCalifications();
        });
    });
  }

  getCalifications() {
    this.califications = [];

    this.destinationService
      .getCalificationsByDestDTO(this.destination)
      .subscribe(cals => {
        cals.forEach(async cal => {
          const user = await this.identityUserService.get(cal.userId).toPromise();

          const entry = {
            calification: cal,
            userName:
              user.id === this.user.id
                ? `${user.userName} (you)`
                : user.userName
          };
          console.log(entry);
          user.id === this.user.id
            ? this.califications.unshift(entry)
            : this.califications.push(entry);
        });
      });
  }

  onRatingSelected(rating: number) {
    this.selectedRating = rating;
  }

  onEdit(cal: CalificationDTO) {
    this.editingCalification = cal;
    this.selectedRating = cal.rating;
    this.comment = cal.comment;

    setTimeout(() => {
      document
        .getElementById('comment-section')
        ?.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });
  }

  createUpdateCalification() {
    if (this.selectedRating === 0) return;

    if (this.editingCalification) {
      this.destinationService.getByApiId(this.destination.apiId!).subscribe(destination => {

      this.calificationService
        .update(
          this.editingCalification.id,
          {
            destinationId: destination.id,
            rating: this.selectedRating,
            comment: this.comment
          })
        .subscribe(() => {
          this.editingCalification!.rating = this.selectedRating;
          this.editingCalification!.comment = this.comment;
          this.resetForm();
        });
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
        this.califications.unshift({
          calification: {
            destinationId: this.destination.id,
            userId: this.user.id,
            rating: this.selectedRating,
            comment: this.comment,
            creationTime: new Date()
          },
          userName: `${this.user.userName} (you)`
        });

        this.resetForm();
      });
  }

  resetForm() {
    this.comment = '';
    this.selectedRating = 0;
    this.editingCalification = null;
  }

  currentUserHasCalification(): boolean {
    return this.califications.some(
      cal => cal.calification.userId === this.user.id
    );
  }
}
