import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FilterIcon } from 'src/app/shared/icons/filter-icon/filter-icon';

@Component({
  selector: 'app-filter-button',
  standalone: true,
  imports: [FilterIcon],
  templateUrl: './filter-button.html',
  styleUrl: './filter-button.scss'
})
export class FilterButton {
  @Input() label: string = 'Filters';
  @Input() hasActiveFilters: boolean = false;
  @Input() disabled: boolean = false;

  @Output() btnClick = new EventEmitter<void>();

  onClick(): void {
    if (this.disabled) return;
    this.btnClick.emit();
  }
}