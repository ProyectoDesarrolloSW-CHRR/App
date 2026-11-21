import { Component, EventEmitter, Input, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Appreciation, appreciationOptions as options } from 'src/app/proxy/travel-experiences';
import { SearchForm } from 'src/app/shared/components/search-form/search-form';
import { FieldConfig, FieldType } from 'src/app/shared/components/search-form/search-form.types';

export interface SearchCriteria {
  destinationId: string;
  keyword: string;
  appreciation?: Appreciation;
}

@Component({
  selector: 'app-travel-experience-search-form',
  standalone: true,
  imports: [CommonModule, SearchForm],
  templateUrl: './travel-experience-search-form.html',
  styleUrls: ['./travel-experience-search-form.scss']
})
export class TravelExperienceSearchForm implements OnInit {
  @Input() initialKeyword: string = '';
  @Input() initialAppreciation?: number;
  @Input() destinationId: string = '';
  
  @Output() searchTravelExperiences = new EventEmitter<SearchCriteria>();

  appreciationOptions = options;

  formValues: Record<string, any> = {
    keyword: '',
    appreciation: undefined
  };

  ngOnInit() {
    this.formValues = {
      keyword: this.initialKeyword || '',
      appreciation: this.initialAppreciation ?? undefined
    };
  }

  get fields(): FieldConfig[] {
    return [
      {
        key: 'keyword',
        label: 'Keyword',
        type: FieldType.Text,
        placeholder: 'Search by keyword (e.g. food, view)'
      },
      {
        key: 'appreciation',
        label: 'Appreciation',
        type: FieldType.Select,
        options: [
          { label: 'All', value: undefined },
          ...this.appreciationOptions.map(opt => ({
            label: opt.key,
            value: opt.value
          }))
        ]
      }
    ];
  }

  onSearchTravelExperiences(values?: Record<string, any>) {
    const searchVals = values || this.formValues;
    this.searchTravelExperiences.emit({
      destinationId: this.destinationId,
      keyword: searchVals['keyword'] || '',
      appreciation: searchVals['appreciation']
    });
  }

  clear() {
    this.formValues = {
      keyword: '',
      appreciation: undefined
    };
    this.onSearchTravelExperiences(this.formValues);
  }
}
