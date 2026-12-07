import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-confirm-modal',
  standalone: true,
  templateUrl: './confirm-modal.html',
  styleUrl: './confirm-modal.scss'
})
export class ConfirmModal {

  @Input() isOpen = false;
  @Input() title = 'Confirm action';
  @Input() message = 'Are you sure you want to continue?';
  @Input() isLoading = false;

  @Output() confirm = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();

  onConfirm(): void {
    if (this.isLoading) return;
    this.confirm.emit();
  }

  onCancel(): void {
    if (this.isLoading) return;
    this.cancel.emit();
  }

  onOverlayClick(): void {
    if (this.isLoading) return;
    this.cancel.emit();
  }
}