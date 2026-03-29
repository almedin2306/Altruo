import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { LandingpageRoutingModule } from './landingpage-routing.module';
import { MainLandingPageComponent } from './main-landing-page/main-landing-page.component';
import { VolunteerRegistrationComponent } from './volunteer-registration/volunteer-registration.component';
import { OrganizationRegistrationComponent } from './organization-registration/organization-registration.component';
import { LoginComponent } from './login/login.component';


import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import { MatStepperModule } from '@angular/material/stepper';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatIcon, MatIconModule} from "@angular/material/icon";


import { MatTableModule } from '@angular/material/table';
import { MatDialogModule } from '@angular/material/dialog';
import {TranslatePipe} from '@ngx-translate/core';
import {MatProgressSpinner} from "@angular/material/progress-spinner";




@NgModule({
  declarations: [
    MainLandingPageComponent,

    OrganizationRegistrationComponent,
    LoginComponent,

  ],
    imports: [
        CommonModule,
        LandingpageRoutingModule,
        ReactiveFormsModule,
        MatStepperModule,
        MatInputModule,
        MatButtonModule,
        MatSelectModule,
        FormsModule,
        MatFormFieldModule,
        MatIconModule,
        MatTableModule,
        MatDialogModule,
        TranslatePipe,
        VolunteerRegistrationComponent,
        MatProgressSpinner,

    ]
})
export class LandingpageModule {

}
