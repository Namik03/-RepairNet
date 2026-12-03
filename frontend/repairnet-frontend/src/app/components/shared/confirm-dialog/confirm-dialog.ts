import { Component, input, output } from '@angular/core';

// Reusable "Are you sure?" modal for actions that cannot be undone.
// <app-confirm-dialog [open]="x" title="..." message="..." (confirmed)="..." (cancelled)="..." />
@Component({
  selector: 'app-confirm-dialog',
  templateUrl: './confirm-dialog.html',
})
export class ConfirmDialog {
  open = input(false);
  title = input('Are you sure?');
  message = input('');
  confirmText = input('Delete');

  confirmed = output<void>();
  cancelled = output<void>();
}