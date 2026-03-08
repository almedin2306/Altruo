import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {UnauthorizedComponent} from './unauthorized/unauthorized.component';
import {RouterLink} from '@angular/router';
import { ConfirmDialogComponent } from './confirm-dialog/confirm-dialog.component';

import { MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';

import { EventCardComponent } from './event-card/event-card.component';
import { TaskCardComponent } from './task-card/task-card.component';
import { EventDetailModalComponent } from './event-detail-modal/event-detail-modal.component';


@NgModule({
  declarations: [
    UnauthorizedComponent,
    ConfirmDialogComponent,
    EventCardComponent,
    TaskCardComponent,
    EventDetailModalComponent,
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterLink,
    MatDialogModule,
    MatButtonModule
  ],
  exports: [
    UnauthorizedComponent,
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    ConfirmDialogComponent,
    EventCardComponent,
    TaskCardComponent,
    EventDetailModalComponent,
  ]
})
export class SharedModule {
}
