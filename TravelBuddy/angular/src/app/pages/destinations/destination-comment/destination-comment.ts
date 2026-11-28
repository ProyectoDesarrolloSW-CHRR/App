import { Component, EventEmitter, Input, Output, OnChanges, SimpleChanges, HostListener, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CalificationResponseDTO } from 'src/app/proxy/califications';
import { ProfileService } from 'src/app/proxy/profiles/profile.service';
import { environment } from 'src/environments/environment';
import { StarRatingComponent } from 'src/app/shared/components/star-rating/star-rating';
import { UserBadge } from 'src/app/shared/components/user-badge/user-badge';
import { EditIcon } from 'src/app/shared/icons/edit-icon/edit-icon';
import { DeleteIcon } from 'src/app/shared/icons/delete-icon/delete-icon';
import { DotsIcon } from 'src/app/shared/icons/dots-icon/dots-icon';
import { DateUtils } from 'src/app/shared/helpers/DateUtils';

@Component({
  selector: 'app-destination-comment',
  imports: [CommonModule, StarRatingComponent, UserBadge, EditIcon, DeleteIcon, DotsIcon],
  templateUrl: './destination-comment.html',
  styleUrl: './destination-comment.scss'
})
export class DestinationComment implements OnChanges {
  @Input({ required: true }) comment!: CalificationResponseDTO;
  @Input() userId: string = '';
  @Input() destinationApiId!: number;

  @Output() editCalification = new EventEmitter<any>();
  @Output() deleteCalification = new EventEmitter<string>();

  readonly defaultAvatar = 'assets/images/default-avatar.png';

  profilePhotoUrl = this.defaultAvatar;
  menuOpen = false;

  constructor(
    private profileService: ProfileService,
    private elementRef: ElementRef
  ) {}

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void {
    if (this.menuOpen && !this.elementRef.nativeElement.contains(event.target)) {
      this.menuOpen = false;
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['comment'] && this.comment?.calification?.userId) {
      this.loadProfilePhoto(this.comment.calification.userId);
    }
  }

  private loadProfilePhoto(userId: string): void {
    this.profilePhotoUrl = this.defaultAvatar;

    this.profileService.getProfile(userId).subscribe({
      next: profile => {
        this.profilePhotoUrl = profile.profilePhoto
          ? `${environment.apis.default.url}/api/profile/photo/${userId}`
          : this.defaultAvatar;
      },
      error: () => {
        this.profilePhotoUrl = this.defaultAvatar;
      }
    });
  }

  get formattedDate(): string {
    const date =
      this.comment?.calification?.lastModificationTime ||
      this.comment?.calification?.creationTime;

    return DateUtils.formatDate(date);
  }

  onProfilePhotoError(): void {
    this.profilePhotoUrl = this.defaultAvatar;
  }

  toggleMenu(): void {
    this.menuOpen = !this.menuOpen;
  }

  onEdit(): void {
    this.menuOpen = false;
    this.editCalification.emit(this.comment.calification);
  }

  onDelete(): void {
    this.menuOpen = false;
    const id = this.comment.calification?.id;

    if (id) {
      this.deleteCalification.emit(id);
    }
  }
}