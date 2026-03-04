import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {FormsModule} from '@angular/forms';

import { VolunteerRoutingModule } from './volunteer-routing.module';
import { VolunteerMainPageComponent } from './volunteer-main-page/volunteer-main-page.component';
import { LayoutVolunteerComponent } from './layout-volunteer-component/layout-volunteer-component';
import {MyAuthService} from '../../services/auth-services/my-auth.service';
import {SharedModule} from '../shared/shared.module';

import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';



@NgModule({
  declarations: [
    VolunteerMainPageComponent,
    LayoutVolunteerComponent
  ],
  imports: [
    CommonModule,
    VolunteerRoutingModule,
    FormsModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    SharedModule,
  ]
})
export class VolunteerModule { }
