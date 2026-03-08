import { Component, Inject, OnInit, OnDestroy } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormField, MatInput, MatError } from '@angular/material/input';
import { MatButton, MatIconButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { NgIf } from '@angular/common';
import { DialogTemplateComponent } from '../dialog-template/dialog-template.component';

@Component({
  selector: 'app-create-task-dialog',
  imports: [
    MatIcon, MatIconButton, MatDialogTitle, FormsModule,
    MatFormField, MatInput, ReactiveFormsModule, MatError,
    NgIf, MatButton
  ],
  templateUrl: './create-task-dialog.component.html',
  standalone: true,
  styleUrls: ['./create-task-dialog.component.css']
})
export class CreateTaskDialogComponent implements OnInit {

  editMode = false;

  taskForm = new FormGroup({
    name: new FormControl('', Validators.required),
    description: new FormControl('', Validators.required),
    requiredVolunteers: new FormControl<number | null>(null, [Validators.required, Validators.min(1)])
  });

  constructor(
    public dialogRef: MatDialogRef<CreateTaskDialogComponent>,
    public dialog: MatDialog,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {}

  ngOnInit(): void {
    if (this.data) {
      this.taskForm.patchValue(this.data);
      this.editMode = true;
    }
  }

  submit(): void {
    if (this.taskForm.invalid) {
      Object.keys(this.taskForm.controls).forEach(key => {
        this.taskForm.get(key)?.markAsTouched();
      });
      return;
    }
    this.dialogRef.close(this.taskForm.value);
  }

  onNoClick(): void {
    const dialogRef = this.dialog.open(DialogTemplateComponent, {
      width: '400px',
      data: {
        dialogHeader: 'Potvrdi izlaz',
        dialogContent: 'Da li ste sigurni da želite napustiti kreiranje zadatka?',
        btn1: 'Odustani',
        btn2: 'Izađi'
      },
      disableClose: true
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) this.dialogRef.close(null);
    });
  }
}
