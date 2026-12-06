import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { LeftChevronIcon } from '../../icons/left-chevron-icon/left-chevron-icon';
import { RightChevronIcon } from '../../icons/right-chevron-icon/right-chevron-icon';

@Component({
  selector: 'app-pagination',
  imports: [LeftChevronIcon, RightChevronIcon],
  templateUrl: './pagination.html',
  styleUrl: './pagination.scss'
})
export class Pagination implements OnChanges {
  @Input() totalItems: number = 0;
  @Input() itemsPerPage: number = 5;
  @Input() currentPage: number = 1;
  @Input() position: 'fixed' | 'inline' = 'fixed';
  @Input() showResultsInfo: boolean = true;

  @Output() pageChange = new EventEmitter<number>();

  readonly Math = Math;
  totalPages: number = 1;
  pages: (number | string)[] = [];

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['totalItems'] || changes['itemsPerPage'] || changes['currentPage']) {
      this.calculatePages();
    }
  }

  private calculatePages(): void {
    this.totalPages = Math.max(1, Math.ceil(this.totalItems / this.itemsPerPage));
    this.pages = [];

    if (this.totalPages <= 7) {
      for (let i = 1; i <= this.totalPages; i++) {
        this.pages.push(i);
      }
    } else {
      if (this.currentPage <= 4) {
        this.pages.push(1, 2, 3, 4, 5, '...', this.totalPages);
      } else if (this.currentPage >= this.totalPages - 3) {
        this.pages.push(1, '...', this.totalPages - 4, this.totalPages - 3, this.totalPages - 2, this.totalPages - 1, this.totalPages);
      } else {
        this.pages.push(1, '...', this.currentPage - 1, this.currentPage, this.currentPage + 1, '...', this.totalPages);
      }
    }
  }

  goToPage(page: number | string): void {
    if (page === '...' || page === this.currentPage) return;
    
    let targetPage = typeof page === 'number' ? page : this.currentPage;

    if (targetPage < 1) targetPage = 1;
    if (targetPage > this.totalPages) targetPage = this.totalPages;

    if (targetPage !== this.currentPage) {
      this.pageChange.emit(targetPage);
    }
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.goToPage(this.currentPage - 1);
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.goToPage(this.currentPage + 1);
    }
  }
}
