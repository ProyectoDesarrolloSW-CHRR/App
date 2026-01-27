import { Component, Input} from '@angular/core';
import { DestinationDTO } from '../proxy/destinations';
import { CommonModule } from '@angular/common';
import { DestinationCard } from '../destination-card/destination-card';

@Component({
  selector: 'app-destinations-list',
  imports: [CommonModule, DestinationCard],
  templateUrl: './destinations-list.html',
  styleUrl: './destinations-list.scss'
})
export class DestinationsList {
  @Input() destinations: DestinationDTO[] = [];
}
