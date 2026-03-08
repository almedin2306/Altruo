import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AllOrganizersComponent } from './all-organizers/all-organizers.component';
import { OrganizerLayoutComponent } from './organizer-layout/organizer-layout.component';
import { OrganizerRoutingModule } from './organizer-routing.module';
import { OrganizerReportComponent } from './organizer-report/organizer-report.component';
import { OrganizerSettingsComponent } from './organizer-settings/organizer-settings.component';
import { OrganizerMyEventsComponent } from './organizer-my-events/organizer-my-events.component';

import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatDialogModule } from '@angular/material/dialog';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatMenuModule } from '@angular/material/menu';
import { MatRadioModule } from '@angular/material/radio';
import { MatDividerModule } from '@angular/material/divider';
import { MatSortModule } from '@angular/material/sort';

@NgModule({
  declarations: [
    AllOrganizersComponent,
    OrganizerLayoutComponent,
    OrganizerSettingsComponent,
    OrganizerMyEventsComponent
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
    MatIconModule,
    MatPaginatorModule,
    MatDialogModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatMenuModule,
    MatRadioModule,
    MatDividerModule,
    MatSortModule,
    OrganizerReportComponent  // standalone component - imported directly
  ]
})
export class OrganizerModule { }
