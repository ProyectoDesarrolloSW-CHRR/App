import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CalificationResponseDTO } from 'src/app/proxy/destinations';
import { StarRatingComponent } from 'src/app/star-rating/star-rating';
import { EditIcon } from 'src/app/shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from 'src/app/shared/icons/delete-icon/delete-icon';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Loader } from 'src/app/shared/components/loader/loader';

@Component({
  selector: 'app-destination-comments',
  imports: [StarRatingComponent, EditIcon, DeleteIcon, CommonModule, RouterModule, Loader],
  templateUrl: './destination-comments.html',
  styleUrl: './destination-comments.scss'
})
export class DestinationComments {
  @Input() califications: CalificationResponseDTO[] = [];
  @Input() userId: string = '';
  @Input() destinationApiId!: number;
  @Input() isLoading: boolean = false;

  @Output() editCalification = new EventEmitter<any>();
  @Output() deleteCalification = new EventEmitter<string>();

  onEdit(cal: any) {
    this.editCalification.emit(cal);
  }

  onDelete(id: string) {
    this.deleteCalification.emit(id);
  }
}
