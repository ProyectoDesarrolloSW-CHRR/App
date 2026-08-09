import { Component, EventEmitter, Input, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Appreciation, appreciationOptions as options } from 'src/app/proxy/travel-experiences';
import { SearchIcon } from 'src/app/shared/icons/search-icon/search-icon';
import { ClearIcon } from 'src/app/shared/icons/clear-icon/clear-icon';

export interface SearchCriteria {
  destinationId: string;
  keyword: string;
  appreciation?: Appreciation;
}

@Component({
  selector: 'app-travel-experience-search-form',
  standalone: true,
  imports: [CommonModule, FormsModule, SearchIcon, ClearIcon],
  templateUrl: './travel-experience-search-form.html',
  styleUrls: ['./travel-experience-search-form.scss']
})
export class TravelExperienceSearchForm implements OnInit {
  @Input() initialKeyword: string = '';
  @Input() initialAppreciation?: number;
  @Input() destinationId: string = '';
  
  @Output() searchTravelExperiences = new EventEmitter<SearchCriteria>();

  appreciationOptions = options;

  keyword: string = '';
  appreciation?: number;

  ngOnInit() {
    this.keyword = this.initialKeyword;
    this.appreciation = this.initialAppreciation ?? undefined;
  }

  onSearchTravelExperiences() {
    this.searchTravelExperiences.emit({
      destinationId: this.destinationId,
      keyword: this.keyword,
      appreciation: this.appreciation
    });
  }

  clear() {
    this.keyword = '';
    this.appreciation = undefined;
    this.onSearchTravelExperiences();
  }
}
