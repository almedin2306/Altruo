import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import {UserLayoutComponent} from './user-layout/user-layout.component';
import {OrganizersComponent} from '../admin/organizers/organizers.component';

const routes: Routes = [
  {
    path: '',
    component: UserLayoutComponent,
    children: [
      { path: '', redirectTo: 'organizers', pathMatch: 'full' },
      { path: 'organizers', component: OrganizersComponent },// Default route for undefined paths
    ]
  },


];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UserRoutingModule { }
