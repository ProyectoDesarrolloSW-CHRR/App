import { AuthService, ConfigStateService, PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { MAX_RESULT_COUNTS } from 'src/app/constants';
import { DestinationCard } from 'src/app/home/components/destination-card/destination-card';
import { DestinationService } from 'src/app/proxy/destinations';
import { FavDestinationDTO } from 'src/app/proxy/favorite-destinations';
import { Loader } from 'src/app/shared/components/loader/loader';
import { Pagination } from 'src/app/shared/components/pagination/pagination';

@Component({
  selector: 'app-favourite-list',
  imports: [CommonModule, DestinationCard, Pagination, Loader],
  templateUrl: './favourite-list.html',
  styleUrl: './favourite-list.scss'
})

export class FavouriteList implements OnInit {
  user: any
  isLoading: boolean = false
  favList: FavDestinationDTO[] = []
  totalCount: number = 0;
  currentPage: number = 1;
  itemsPerPage: number = MAX_RESULT_COUNTS;

  constructor(
    private destinationService: DestinationService,
    private config: ConfigStateService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.user = this.config.getOne("currentUser")

    if (!this.user) this.authService.navigateToLogin()

    this.loadFavList();
  }

  loadFavList() {
    this.isLoading = true

    const pagedRequest: PagedAndSortedResultRequestDto = {
      skipCount: (this.currentPage - 1) * this.itemsPerPage,
      maxResultCount: this.itemsPerPage
    }

    this.destinationService.getFavDestinationsForUser(pagedRequest)
      .subscribe(favList => {
          this.favList = favList?.items ?? []
          this.totalCount = favList?.totalCount ?? 0;
        }
      ).add(() => this.isLoading = false)
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.loadFavList();
  }
}
