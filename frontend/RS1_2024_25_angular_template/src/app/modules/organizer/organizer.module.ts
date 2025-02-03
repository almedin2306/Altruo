import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { OrganizerRoutingModule } from './organizer-routing.module';
import { OrganizerMainPageComponent } from './organizer-main-page/organizer-main-page.component';


@NgModule({
  declarations: [
    OrganizerMainPageComponent
  ],
  imports: [
    CommonModule,
    OrganizerRoutingModule
  ]
})
export class OrganizerModule { }
