import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { MAX_RESULT_COUNTS } from 'src/app/constants';
import { DestinationCard } from 'src/app/destination-card/destination-card';
import { DestinationService, FavDestinationDTO } from 'src/app/proxy/destinations';

@Component({
  selector: 'app-favourite-list',
  imports: [CommonModule, DestinationCard],
  templateUrl: './favourite-list.html',
  styleUrl: './favourite-list.scss'
})

export class FavouriteList implements OnInit {
  user: any
  favList: FavDestinationDTO[] = []

  constructor(
    private destinationService: DestinationService,
    private config: ConfigStateService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.user = this.config.getOne("currentUser")

    if (!this.user) this.authService.navigateToLogin()

    const pagedRequest: PagedAndSortedResultRequestDto = {
      skipCount: 0,
      maxResultCount: MAX_RESULT_COUNTS
    }

    this.destinationService.getDestinationFavouriteListByPagedAndSortedResultRequestDto(pagedRequest).subscribe(favList => {
      this.favList = favList?.items ?? []
    })
  }
}
