import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { OrganizerLayoutComponent } from './organizer-layout/organizer-layout.component';
import { AllOrganizersComponent } from './all-organizers/all-organizers.component';
import { OrganizerReportComponent } from './organizer-report/organizer-report.component';
import { OrganizerSettingsComponent } from './organizer-settings/organizer-settings.component';
import { OrganizerMyEventsComponent } from './organizer-my-events/organizer-my-events.component';

const routes: Routes = [
  {
    path: '',
    component: OrganizerLayoutComponent,
    children: [
      { path: '', redirectTo: 'events', pathMatch: 'full' },
      { path: 'home', component: AllOrganizersComponent },
      { path: 'events', component: OrganizerMyEventsComponent },
      { path: 'organizers', component: AllOrganizersComponent },
      { path: 'report', component: OrganizerReportComponent },
      { path: 'settings', component: OrganizerSettingsComponent },
      { path: '**', redirectTo: 'events' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class OrganizerRoutingModule { }
