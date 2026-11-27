import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-user-badge',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './user-badge.html',
  styleUrl: './user-badge.scss'
})
export class UserBadge implements OnChanges {
  readonly defaultAvatar = 'assets/images/default-avatar.png';

  @Input({ required: true }) userName: string = '';
  @Input() photoUrl: string = this.defaultAvatar;
  @Input() size: 'sm' | 'md' = 'md';
  @Input() isCurrentUser: boolean = false;

  @Output() userClick = new EventEmitter<void>();

  private hasPhotoError = false;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['photoUrl']) {
      this.hasPhotoError = false;
    }
  }

  get resolvedPhotoUrl(): string {
    if (this.hasPhotoError || !this.photoUrl) {
      return this.defaultAvatar;
    }
    return this.photoUrl;
  }

  onPhotoError(): void {
    this.hasPhotoError = true;
  }

  onUserClick(event: Event): void {
    event.stopPropagation();
    this.userClick.emit();
  }
}
