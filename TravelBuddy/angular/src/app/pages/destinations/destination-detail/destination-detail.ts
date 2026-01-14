import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { StarRatingComponent } from 'src/app/star-rating/star-rating'
import { DestinationDTO, DestinationService, CalificationDTO } from 'src/app/proxy/destinations';
import { CommonModule } from '@angular/common';
import { IdentityUserService } from '@abp/ng.identity/proxy';

@Component({
  selector: 'app-destination-detail',
  imports: [StarRatingComponent, CommonModule],
  templateUrl: './destination-detail.html',
  styleUrl: './destination-detail.scss'
})
export class DestinationDetail implements OnInit {
  destination: DestinationDTO;
  califications: CalificationDTO[];
  
  constructor(
    private route: ActivatedRoute,
    private destinationService: DestinationService,
    private identityUserService: IdentityUserService
  ) {}

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const apiId = params.get('apiId');

      this.destinationService.getDestinationByApiIdFromApiByApiId(parseInt(apiId)).subscribe(dest => {
        this.destination = dest;
        this.destinationService.getCalificationsByDestDTO(this.destination).subscribe(cals => {
          this.califications = cals;

          this.califications.forEach(async (cal) => {
            const user = await this.identityUserService.get(cal.userId).toPromise();
            cal['userName'] = user.userName;
          });
        })
      })

    });
  } 
}
