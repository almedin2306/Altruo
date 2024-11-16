import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { DestinationComponent } from './destination/destination.component';
import { OrganizersComponent } from './organizers/organizers.component';
import { OrganizersEditComponent } from './organizers/organizers-edit/organizers-edit.component';
import { ReservationComponent } from './reservation/reservation.component';
import { AdminErrorPageComponent } from './admin-error-page/admin-error-page.component';
import { CitiesComponent } from './cities/cities.component';
import { CitiesEditComponent } from './cities/cities-edit/cities-edit.component';
import {UsersComponent} from './users/users.component';
import {UserEditComponent} from './users/users-edit/user-edit.component';


const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      { path: '', redirectTo: 'organizers', pathMatch: 'full' },
      { path: 'organizers', component: OrganizersComponent },
      { path: 'organizers/new', component: OrganizersEditComponent },
      { path: 'organizers/edit/:id', component: OrganizersEditComponent },
      { path: 'cities', component: CitiesComponent },
      { path: 'cities/new', component: CitiesEditComponent },
      { path: 'cities/edit/:id', component: CitiesEditComponent },
      { path: 'destination', component: DestinationComponent },
      { path: 'order', component: ReservationComponent },
      {path: 'users', component: UsersComponent },
      { path: 'users/new', component: UserEditComponent },
      { path: 'users/edit/:id', component: UserEditComponent },
      { path: '**', component: AdminErrorPageComponent } // Default route for undefined paths
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminRoutingModule { }
