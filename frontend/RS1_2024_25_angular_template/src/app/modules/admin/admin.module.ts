import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { AdminRoutingModule } from './admin-routing.module';
import { OrganizersComponent } from './organizers/organizers.component';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { FormsModule } from '@angular/forms';
import { SharedModule } from '../shared/shared.module';

import { UsersComponent } from './users/users.component';
import { UserEditComponent } from './users/users-edit/user-edit.component';
import { AdminReportComponent } from './admin-report/admin-report.component';

import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { HomeComponent } from './home/home.component';
import { MatPaginator } from '@angular/material/paginator';


@NgModule({
  declarations: [
    OrganizersComponent,
    AdminLayoutComponent,
    UsersComponent,
    UserEditComponent,
  ],
  imports: [
    CommonModule,
    AdminRoutingModule,
    FormsModule,
    SharedModule,
    MatTableModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    HomeComponent,
    MatPaginator,
    AdminReportComponent  // standalone component
  ],
  providers: []
})
export class AdminModule {
}
