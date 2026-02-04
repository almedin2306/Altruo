import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { OrganizersComponent } from './organizers/organizers.component';
import {UsersComponent} from './users/users.component';
import {UserEditComponent} from './users/users-edit/user-edit.component';
import {HomeComponent} from './home/home.component';


const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      { path: '', redirectTo: 'home', pathMatch: 'full' },
      { path: 'home', component: HomeComponent },
      { path: 'organizations', component: OrganizersComponent },
     // { path: 'admin/volunteers', component: VolunteersComponent },
     // { path: 'admin/events', component: EventsComponent },
      //{ path: 'admin/administration', component: AdministrationComponent },
      //{ path: 'admin/problems', component: ProblemsComponent },
      //{ path: 'admin/settings', component: SettingsComponent },
     // { path: 'admin/organizers', component: OrganizersComponent },
     // { path: 'admin/users', component: UsersComponent },
     // { path: 'admin/users/new', component: UserEditComponent },
      //{ path: 'admin/users/edit/:id', component: UserEditComponent },
     { path: '**', redirectTo: 'home' } // Redirect any other path back to home
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminRoutingModule { }
