import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { OrganizersComponent } from './organizers/organizers.component';
import { UsersComponent } from './users/users.component';
import { UserEditComponent } from './users/users-edit/user-edit.component';
import { HomeComponent } from './home/home.component';
import { AdminReportComponent } from './admin-report/admin-report.component';
import {AdminVolunteersComponent} from './volunteers/admin-volunteers/admin-volunteers.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      { path: '', redirectTo: 'home', pathMatch: 'full' },
      { path: 'home', component: HomeComponent },
      { path: 'organizations', component: OrganizersComponent },
      { path: 'volunteers', component: AdminVolunteersComponent },
      { path: 'report', component: AdminReportComponent },
      { path: '**', redirectTo: 'home' }
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminRoutingModule { }
