import { Component, Input } from '@angular/core';
import { PublicProfileDTO } from 'src/app/proxy/profiles';
import { RouterLink } from '@angular/router';
import { RightArrowIcon } from 'src/app/shared/icons/right-arrow-icon/right-arrow-icon';

@Component({
  selector: 'app-profile-card',
  imports: [RouterLink, RightArrowIcon],
  templateUrl: './profile-card.html',
  styleUrl: './profile-card.scss'
})
export class ProfileCard {
  @Input() user: PublicProfileDTO | null = null;
}
