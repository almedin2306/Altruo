import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import {OrganizerMainPageComponent} from './organizer-main-page/organizer-main-page.component';

const routes: Routes = [
  {path:'', component:OrganizerMainPageComponent},

];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class OrganizerRoutingModule { }
