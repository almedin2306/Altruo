import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './auth-guards/auth-guard.service';


const routes: Routes = [
  {
    path: 'admin',
    canActivate: [AuthGuard],
    data: { roles: ['Admin'] },
    loadChildren: () => import('./modules/admin/admin.module').then(m => m.AdminModule)
  },
  {
    path: 'organizer',
    canActivate: [AuthGuard],
    data: { roles: ['Organizer'] },
    loadChildren: () => import('./modules/organizer/organizer.module').then(m => m.OrganizerModule)
  },
  {
    path: 'volunteer',
    canActivate: [AuthGuard],
    data: { roles: ['Volunteer'] },
    loadChildren: () => import('./modules/volunteer/volunteer.module').then(m => m.VolunteerModule)
  },
  {
    path: 'shared',
    loadChildren: () => import('./modules/shared/shared.module').then(m => m.SharedModule)
  },
  {
    path: 'landingpage',
    loadChildren: () => import('./modules/landingpage/landingpage.module').then(m => m.LandingpageModule)
  },
  {
    path: 'managment',
    loadChildren: () => import('./modules/managment/managment.module').then(m => m.ManagmentModule)
  },

  { path: '**', redirectTo: 'landingpage', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
