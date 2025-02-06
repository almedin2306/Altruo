import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {AllOrganizersComponent} from './all-organizers/all-organizers.component';
import {OrganizerRoutingModule} from './organizer-routing.module';


import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';


import { MatPaginatorModule } from '@angular/material/paginator';
import { MatDialogModule } from '@angular/material/dialog';
import { ConfirmDialogComponent } from '../shared/confirm-dialog/confirm-dialog.component';

// Angular Material modules you need for this component



@NgModule({
  declarations: [

    AllOrganizersComponent

  ],
  imports: [
    CommonModule,
    OrganizerRoutingModule,

    FormsModule,
    ReactiveFormsModule,

    MatTableModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatPaginatorModule,
    MatDialogModule,

  ]
})
export class OrganizerModule { }
