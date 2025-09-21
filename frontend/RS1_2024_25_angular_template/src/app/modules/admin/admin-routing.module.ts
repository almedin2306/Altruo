import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { OrganizersComponent } from './organizers/organizers.component';
import {UsersComponent} from './users/users.component';
import {UserEditComponent} from './users/users-edit/user-edit.component';


const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      { path: '', redirectTo: 'organizers', pathMatch: 'full' },
      { path: 'organizers', component: OrganizersComponent },
      {path: 'users', component: UsersComponent },
      { path: 'users/new', component: UserEditComponent },
      { path: 'users/edit/:id', component: UserEditComponent },
      { path: '**', component: OrganizersComponent } // Default route for undefined paths
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminRoutingModule { }
