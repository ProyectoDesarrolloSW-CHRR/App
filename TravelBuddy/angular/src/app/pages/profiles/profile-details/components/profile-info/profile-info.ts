import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PublicProfileDTO } from 'src/app/proxy/profiles';
import { CameraIcon } from 'src/app/shared/icons/camera-icon/camera-icon';

@Component({
  selector: 'app-profile-info',
  standalone: true,
  imports: [CommonModule, CameraIcon],
  templateUrl: './profile-info.html',
  styleUrls: ['./profile-info.scss'],
})
export class ProfileInfo {
  @Input() user?: PublicProfileDTO;
  @Input() photoUrl?: string;
  @Input() uploading = false;
  @Input() error?: string;
  @Input() currentUser: any;

  @Output() fileSelected = new EventEmitter<Event>();

  onFileSelected(event: Event) {
    this.fileSelected.emit(event);
  }
}
