import { Component, Input, Output, EventEmitter } from '@angular/core';
import { DestinationDTO } from '../../../proxy/destinations';
import { CommonModule } from '@angular/common';
import { DestinationCard } from '../destination-card/destination-card';
import { Pagination } from '../../../shared/components/pagination/pagination';

@Component({
  selector: 'app-destinations-list',
  imports: [CommonModule, DestinationCard, Pagination],
  templateUrl: './destinations-list.html',
  styleUrl: './destinations-list.scss'
})
export class DestinationsList {
  @Input() destinations: DestinationDTO[] = [];
  @Input() totalCount: number = 0;
  @Input() itemsPerPage: number = 10;
  @Input() currentPage: number = 1;
  
  @Output() pageChange = new EventEmitter<number>();
  
  onPageChange(page: number) {
    this.pageChange.emit(page);
  }
}
