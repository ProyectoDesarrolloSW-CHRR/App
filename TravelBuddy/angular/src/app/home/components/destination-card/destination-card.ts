import { Component, Input } from '@angular/core';
import { DestinationDTO } from '../../../proxy/destinations';
import { StarRatingComponent } from '../../../shared/components/star-rating/star-rating';
import { PopulationIcon } from '../../../shared/icons/population-icon/population-icon';
import { LocationIcon } from '../../../shared/icons/location-icon/location-icon';
import { MapIcon } from '../../../shared/icons/map-icon/map-icon';
import { SearchIcon } from '../../../shared/icons/search-icon/search-icon';

@Component({
  selector: 'app-destination-card',
  imports: [
    StarRatingComponent,
    PopulationIcon,
    LocationIcon,
    MapIcon,
    SearchIcon
  ],
  templateUrl: './destination-card.html',
  styleUrl: './destination-card.scss'
})
export class DestinationCard {
  @Input() city!: DestinationDTO
}
