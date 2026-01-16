import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { StarRatingComponent } from 'src/app/star-rating/star-rating'
import { DestinationDTO, DestinationService, CalificationDTO } from 'src/app/proxy/destinations';
import { CommonModule } from '@angular/common';
import { IdentityUserService } from '@abp/ng.identity/proxy';
import { FormsModule } from '@angular/forms';
import { ConfigStateService } from '@abp/ng.core';
import { LocationIcon } from 'src/app/shared/icons/location-icon/location-icon';
import { PopulationIcon } from 'src/app/shared/icons/population-icon/population-icon';

export interface Calification {
  calification: CalificationDTO;
  userName: string;
}

@Component({
  selector: 'app-destination-detail',
  imports: [StarRatingComponent, CommonModule, FormsModule, LocationIcon, PopulationIcon],
  templateUrl: './destination-detail.html',
  styleUrl: './destination-detail.scss'
})
export class DestinationDetail implements OnInit {
  destination: DestinationDTO;
  califications: Calification[] = [];
  comment: string = '';
  user: any;
  selectedRating: number = 0;

  
  constructor(
    private route: ActivatedRoute,
    private destinationService: DestinationService,
    private identityUserService: IdentityUserService,
    private config: ConfigStateService
  ) {}

  getCalifications() {
    this.destinationService.getCalificationsByDestDTO(this.destination).subscribe(cals => {
      cals.forEach(async (cal) => {
        const user = await this.identityUserService.get(cal.userId).toPromise();

        if (user.id === this.user.id) {
          this.califications.unshift({
            calification: cal,
            userName: `${user.userName} (you)`
          });
        } else {
          this.califications.push({
            calification: cal,
            userName: user.userName
          });
        }

      });
    })
  }

  ngOnInit() {
    this.user = this.config.getOne('currentUser');
    this.route.paramMap.subscribe(params => {
      const apiId = params.get('apiId');

      this.destinationService.getDestinationByApiIdFromApiByApiId(parseInt(apiId)).subscribe(dest => {
        this.destination = dest;
        this.getCalifications();
      });
    });
  } 

  onRatingSelected(rating: number) {
    this.selectedRating = rating;
  }

createCalification() {
  if (this.selectedRating === 0) return;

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

      this.comment = '';
      this.selectedRating = 0;
    });
}

}
