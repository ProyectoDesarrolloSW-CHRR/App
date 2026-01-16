import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { StarRatingComponent } from 'src/app/star-rating/star-rating'
import { DestinationDTO, DestinationService, CalificationDTO } from 'src/app/proxy/destinations';
import { CommonModule } from '@angular/common';
import { IdentityUserService } from '@abp/ng.identity/proxy';
import { FormsModule } from '@angular/forms';
import { ConfigStateService } from '@abp/ng.core';

export interface Calification {
  calification: CalificationDTO;
  userName: string;
}

@Component({
  selector: 'app-destination-detail',
  imports: [StarRatingComponent, CommonModule, FormsModule],
  templateUrl: './destination-detail.html',
  styleUrl: './destination-detail.scss'
})
export class DestinationDetail implements OnInit {
  destination: DestinationDTO;
  califications: Calification[] = [];
  comment: string = '';
  user: any;
  
  constructor(
    private route: ActivatedRoute,
    private destinationService: DestinationService,
    private identityUserService: IdentityUserService,
    private config: ConfigStateService
  ) {}

  ngOnInit() {
    this.user = this.config.getOne('currentUser');
    this.route.paramMap.subscribe(params => {
      const apiId = params.get('apiId');

      this.destinationService.getDestinationByApiIdFromApiByApiId(parseInt(apiId)).subscribe(dest => {
        this.destination = dest;
        this.destinationService.getCalificationsByDestDTO(this.destination).subscribe(cals => {

          cals.forEach(async (cal) => {
            const user = await this.identityUserService.get(cal.userId).toPromise();
            this.califications.push({
              calification: cal,
              userName: user.userName
            });
          });
        })
      })

    });
  } 

  createCalification() {
    this.destinationService.createCalificationByDestDTOAndRatingAndComment(this.destination, 5, this.comment)
      .subscribe(() => {
        this.califications.push({
          calification: {
            destinationId: this.destination.id,
            userId: this.user.id,
            rating: 5,
            comment: this.comment,
            creationTime: new Date()
          },
          userName: this.user.userName
        });
        this.comment = '';
      });
  }
}
