import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Pagination } from '../pagination/pagination';
import { Loader } from '../loader/loader';

export interface TableColumn<T = any> {
  header: string;
  field?: keyof T | string;
  valueGetter?: (item: T) => any;
  type?: 'text' | 'badge';
  badgeTextGetter?: (item: T) => string;
  badgeClassGetter?: (item: T) => string;
}

@Component({
  selector: 'app-table',
  standalone: true,
  imports: [CommonModule, Pagination, Loader],
  templateUrl: './table.html',
  styleUrl: './table.scss'
})
export class TableComponent<T = any> {
  @Input() data: T[] = [];
  @Input() columns: TableColumn<T>[] = [];
  @Input() isLoading: boolean = false;
  @Input() emptyText: string = 'No items found.';
  @Input() totalCount: number = 0;
  @Input() itemsPerPage: number = 10;
  @Input() currentPage: number = 1;
  @Input() alignCenter: boolean = false;

  @Output() pageChange = new EventEmitter<number>();

  onPageChange(page: number): void {
    this.pageChange.emit(page);
  }

  getCellValue(item: T, col: TableColumn<T>): any {
    if (col.valueGetter) {
      return col.valueGetter(item);
    }
    if (col.field) {
      return (item as any)[col.field];
    }
    return '';
  }

  getBadgeText(item: T, col: TableColumn<T>): string {
    if (col.badgeTextGetter) {
      return col.badgeTextGetter(item);
    }
    return this.getCellValue(item, col);
  }

  getBadgeClass(item: T, col: TableColumn<T>): string {
    if (col.badgeClassGetter) {
      return col.badgeClassGetter(item);
    }
    return 'tb-badge';
  }
}
