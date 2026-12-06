import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { SearchForm } from 'src/app/shared/components/search-form/search-form';
import { FieldConfig, FieldType } from 'src/app/shared/components/search-form/search-form.types';

export interface SearchCriteria {
  username: string;
}

@Component({
  selector: 'app-profile-search-form',
  imports: [SearchForm],
  templateUrl: './profile-search-form.html',
  styleUrl: './profile-search-form.scss'
})
export class ProfileSearchForm implements OnInit {
  @Input() initialUsername: string = '';
  
  @Output() searchUsers = new EventEmitter<SearchCriteria>();

  formValues: Record<string, any> = {
    username: ''
  };

  ngOnInit() {
    this.formValues = {
      username: this.initialUsername || ''
    };
  }

  get fields(): FieldConfig[] {
    return [
      {
        key: 'username',
        label: 'Username',
        type: FieldType.Text,
        placeholder: 'Search by username'
      }
    ];
  }

  onSearchUsers(values?: Record<string, any>) {
    const searchVals = values || this.formValues;
    this.searchUsers.emit({
      username: searchVals['username'] || '',
    });
  }

  clear() {
    this.formValues = {
      username: '',
    };
    this.onSearchUsers(this.formValues);
  }
}
