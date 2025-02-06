import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { VolunteerRoutingModule } from './volunteer-routing.module';
import { VolunteerMainPageComponent } from './volunteer-main-page/volunteer-main-page.component';


@NgModule({
  declarations: [
    VolunteerMainPageComponent
  ],
  imports: [
    CommonModule,
    VolunteerRoutingModule
  ]
})
export class VolunteerModule { }
