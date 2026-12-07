import { Component, Input, Output, EventEmitter } from '@angular/core';
import { DestinationDTO } from 'src/app/proxy/destinations';
import { StarRatingComponent } from 'src/app/shared/components/star-rating/star-rating';
import { LocationIcon } from 'src/app/shared/icons/location-icon/location-icon';
import { PopulationIcon } from 'src/app/shared/icons/population-icon/population-icon';
import { AddToFavListIcon } from 'src/app/shared/icons/add-to-fav-list-icon/add-to-fav-list-icon';

@Component({
  selector: 'app-destination-info',
  imports: [StarRatingComponent, LocationIcon, PopulationIcon, AddToFavListIcon],
  templateUrl: './destination-info.html',
  styleUrl: './destination-info.scss'
})
export class DestinationInfo {
  @Input() destination!: DestinationDTO;
  @Input() isFavourite: boolean = false;

  @Output() toggleFavourite = new EventEmitter<void>();

  onToggleFavourite() {
    this.toggleFavourite.emit();
  }
}
