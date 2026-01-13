import { Component, Input } from '@angular/core';
import { DestinationDTO } from '../proxy/destinations';
import { LocationIcon } from '../shared/icons/location-icon/location-icon';
import { PopulationIcon } from '../shared/icons/population-icon/population-icon';
import { MapIcon } from '../shared/icons/map-icon/map-icon';
import { CommonModule } from '@angular/common';
import { StarRatingComponent } from '../star-rating/star-rating';

@Component({
  selector: 'app-destinations-list',
  imports: [LocationIcon, PopulationIcon, MapIcon, CommonModule, StarRatingComponent],
  templateUrl: './destinations-list.html',
  styleUrl: './destinations-list.scss'
})
export class DestinationsList {
  @Input() destinations: DestinationDTO[] = [];
}
