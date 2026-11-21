import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CalificationResponseDTO } from 'src/app/proxy/califications';
import { Loader } from 'src/app/shared/components/loader/loader';
import { DestinationComment } from '../destination-comment/destination-comment';
import { Pagination } from 'src/app/shared/components/pagination/pagination';

@Component({
  selector: 'app-destination-comments',
  imports: [Loader, DestinationComment, Pagination],
  templateUrl: './destination-comments.html',
  styleUrl: './destination-comments.scss'
})
export class DestinationComments {
  @Input() califications: CalificationResponseDTO[] = [];
  @Input() userId: string = '';
  @Input() destinationApiId!: number;
  @Input() isLoading: boolean = false;

  @Input() currentPage: number = 1;
  @Input() itemsPerPage: number = 5;
  @Input() totalCount: number = 0;

  @Output() editCalification = new EventEmitter<any>();
  @Output() deleteCalification = new EventEmitter<string>();
  @Output() onPageChange = new EventEmitter<number>();

  onEdit(calification: any): void {
    this.editCalification.emit(calification);
  }

  onDelete(id: string): void {
    this.deleteCalification.emit(id);
  }

  onPageChanged(page: number): void {
    this.onPageChange.emit(page);
  }
}