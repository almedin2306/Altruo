import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import {OrganizerMainPageComponent} from './organizer-main-page/organizer-main-page.component';

import {AllOrganizersComponent} from './all-organizers/all-organizers.component';



const routes: Routes = [
  { path: '', component: AllOrganizersComponent },
  { path: 'organizers', component: AllOrganizersComponent },
  { path: '**', redirectTo: 'organizers', pathMatch: 'full' }

];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class OrganizerRoutingModule { }
