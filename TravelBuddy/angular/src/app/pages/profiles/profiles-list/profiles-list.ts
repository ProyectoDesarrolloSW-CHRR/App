import { Component, Input } from '@angular/core';
import { PublicProfileDTO } from 'src/app/proxy/profiles';
import { ProfileCard } from '../profile-card/profile-card';

@Component({
  selector: 'app-profiles-list',
  imports: [ProfileCard],
  templateUrl: './profiles-list.html',
  styleUrl: './profiles-list.scss'
})
export class ProfilesList {
  @Input() users: PublicProfileDTO[] = [];
}
