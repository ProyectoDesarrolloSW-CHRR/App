
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RightChevronIcon } from 'src/app/shared/icons/right-chevron-icon/right-chevron-icon';

export interface SidebarItem {
  id: string;
  title: string;
}

@Component({
  selector: 'app-admin-sidebar',
  standalone: true,
  imports: [RightChevronIcon],
  templateUrl: './admin-sidebar.html',
  styleUrls: ['./admin-sidebar.scss'],
})
export class AdminSidebar {
  @Input() title = 'Navigation';
  @Input() items: SidebarItem[] = [];
  @Input() selectedItem = '';

  @Output() selectedItemChange = new EventEmitter<string>();

  selectItem(id: string): void {
    if (id !== this.selectedItem) {
      this.selectedItemChange.emit(id);
    }
  }
}
