import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import {VolunteerMainPageComponent} from './volunteer-main-page/volunteer-main-page.component';

const routes: Routes = [
  {path:'', component:VolunteerMainPageComponent}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class VolunteerRoutingModule { }
