import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import {VolunteerMainPageComponent} from './volunteer-main-page/volunteer-main-page.component';
import {LayoutVolunteerComponent} from './layout-volunteer-component/layout-volunteer-component';
import {SettingsComponent} from './settings/settings.component';
import {VolunteerEventsComponent} from './volunteer-events/volunteer-events.component';

const routes: Routes = [
  {
    path:'',
    component:LayoutVolunteerComponent,
    children: [
      {path: '', redirectTo: 'home', pathMatch: 'full'},
      {path: 'home', component: VolunteerMainPageComponent},
      {path: 'settings', component: SettingsComponent},
      {path: 'events',   component: VolunteerEventsComponent},
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class VolunteerRoutingModule { }
