import { Component, Inject } from '@angular/core';
import {
  MAT_DIALOG_DATA, MatDialogActions, MatDialogClose,
  MatDialogContent, MatDialogRef, MatDialogTitle
} from '@angular/material/dialog';
import { MatButton } from '@angular/material/button';

@Component({
  selector: 'app-dialog-template',
  imports: [MatDialogTitle, MatDialogContent, MatDialogActions, MatButton, MatDialogClose],
  template: `
    <h2 mat-dialog-title>{{ data.dialogHeader }}</h2>
    <mat-dialog-content class="mat-typography">
      {{ data.dialogContent }}
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>{{ data.btn1 }}</button>
      <button mat-button color="warn" (click)="onConfirm()" cdkFocusInitial>{{ data.btn2 }}</button>
    </mat-dialog-actions>
  `,
  standalone: true,
  styles: [`
    :host { display: block; }
    mat-dialog-content { padding: 16px 24px; }
    mat-dialog-actions { padding: 8px 24px 16px; }
  `]
})
export class DialogTemplateComponent {
  constructor(
    public dialogRef: MatDialogRef<DialogTemplateComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { dialogHeader: string; dialogContent: string; btn1: string; btn2: string }
  ) {}

  onConfirm(): void {
    this.dialogRef.close(true);
  }
}
