import { NgModule, CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { VolunteerRoutingModule } from './volunteer-routing.module';

import { SharedModule } from '../shared/shared.module';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatTabsModule } from '@angular/material/tabs';
import { TranslateModule } from '@ngx-translate/core';
import { ImageCropperComponent } from 'ngx-image-cropper';

import { VolunteerMainPageComponent } from './volunteer-main-page/volunteer-main-page.component';
import { LayoutVolunteerComponent } from './layout-volunteer-component/layout-volunteer-component';
import { SettingsComponent } from './settings/settings.component';
import { VolunteerEventsComponent } from './volunteer-events/volunteer-events.component';


import { MyAuthService } from '../../services/auth-services/my-auth.service';



@NgModule({
  declarations: [
    VolunteerMainPageComponent,
    LayoutVolunteerComponent,
    SettingsComponent,
    VolunteerEventsComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    VolunteerRoutingModule,
    SharedModule,
    TranslateModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatSlideToggleModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatTabsModule,
    ImageCropperComponent,
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class VolunteerModule { }
