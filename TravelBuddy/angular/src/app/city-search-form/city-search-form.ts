import { Component, EventEmitter, Output } from '@angular/core';
import { SearchIcon } from '../shared/icons/search-icon/search-icon';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-city-search-form',
  imports: [FormsModule, SearchIcon],
  templateUrl: './city-search-form.html',
  styleUrl: './city-search-form.scss'
})
export class CitySearchForm {
  namePrefix: string = '';

  @Output() search = new EventEmitter<string>();

  searchCities() {
    this.search.emit(this.namePrefix);
  }
}
