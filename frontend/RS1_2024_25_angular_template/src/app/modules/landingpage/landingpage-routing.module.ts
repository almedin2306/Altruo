import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainLandingPageComponent } from './main-landing-page/main-landing-page.component';
import { LoginComponent } from './login/login.component';
import { OrganizationRegistrationComponent } from './organization-registration/organization-registration.component';
import { VolunteerRegistrationComponent } from './volunteer-registration/volunteer-registration.component';


const routes: Routes = [
  { path: '', component: MainLandingPageComponent },
  { path: 'login', component: LoginComponent },
  { path: 'organization-registration', component: OrganizationRegistrationComponent },
  { path: 'volunteer-registration', component: VolunteerRegistrationComponent },

  { path: '**', redirectTo: '', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class LandingpageRoutingModule {}
