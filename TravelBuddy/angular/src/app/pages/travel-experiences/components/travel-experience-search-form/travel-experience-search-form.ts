import { Component, EventEmitter, Input, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Appreciation } from 'src/app/proxy/travel-experiences';
import { SearchIcon } from 'src/app/shared/icons/search-icon/search-icon';
import { ClearIcon } from 'src/app/shared/icons/clear-icon/clear-icon';

export interface SearchCriteria {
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
  @Input() initialAppreciation?: Appreciation | string;
  
  @Output() search = new EventEmitter<SearchCriteria>();

  keyword: string = '';
  appreciation?: string;

  ngOnInit() {
    this.keyword = this.initialKeyword;
    this.appreciation = this.initialAppreciation?.toString() ?? undefined;
  }

  onSearch() {
    let parsedAppreciation: Appreciation | undefined = undefined;
    if (this.appreciation !== undefined && this.appreciation !== '' && this.appreciation !== 'null') {
      parsedAppreciation = Number(this.appreciation) as Appreciation;
    }

    this.search.emit({
      keyword: this.keyword,
      appreciation: parsedAppreciation
    });
  }

  clear() {
    this.keyword = '';
    this.appreciation = undefined;
    this.onSearch();
  }
}
