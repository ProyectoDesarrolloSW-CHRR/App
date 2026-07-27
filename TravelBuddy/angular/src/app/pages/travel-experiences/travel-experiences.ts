import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { Appreciation, TravelExperienceDTO, TravelExperienceService } from 'src/app/proxy/travel-experiences';
import { TravelExperiencesList } from 'src/app/travel-experiences-list/travel-experiences-list';
import { TravelExperienceSearchForm, SearchCriteria } from './components/travel-experience-search-form/travel-experience-search-form';
import { PagedAndSortedResultRequestDto } from '@abp/ng.core';
import { Loader } from 'src/app/shared/components/loader/loader';

@Component({
  selector: 'app-travel-experiences-page',
  standalone: true,
  imports: [CommonModule, TravelExperiencesList, TravelExperienceSearchForm, Loader],
  templateUrl: './travel-experiences.html',
  styleUrls: ['./travel-experiences.scss']
})
export class TravelExperiencesPage implements OnInit {
  travelExperienceList: TravelExperienceDTO[] = [];
  
  keyword: string = '';
  appreciation?: Appreciation;

  currentPage: number = 1;
  itemsPerPage: number = 5;
  totalCount: number = 0;

  isLoading: boolean = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private travelExperienceService: TravelExperienceService
  ) {}

  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      this.keyword = params['keyword'] || '';
      const appParam = params['appreciation'];
      
      if (appParam !== undefined && appParam !== null && appParam !== '') {
        this.appreciation = Number(appParam) as Appreciation;
      } else {
        this.appreciation = undefined;
      }
      
      this.currentPage = 1;
      this.fetchExperiences();
    });
  }

  fetchExperiences() {
    const request: PagedAndSortedResultRequestDto = {
      skipCount: (this.currentPage - 1) * this.itemsPerPage,
      maxResultCount: this.itemsPerPage,
    };

    this.isLoading = true;

    this.travelExperienceService.filterTravelExperiencesByInputAndKeyWordAndAppreciation(request, this.keyword, this.appreciation as Appreciation).subscribe(res => {
      this.travelExperienceList = res?.items ?? [];
      this.totalCount = res?.totalCount ?? 0;
    }).add(() => this.isLoading = false);
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.fetchExperiences();
  }

  onSearch(criteria: SearchCriteria) {
    this.router.navigate(['/travel-experiences'], { 
      queryParams: { 
        keyword: criteria.keyword || null, 
        appreciation: criteria.appreciation !== undefined ? criteria.appreciation : null 
      } 
    });
  }
}
