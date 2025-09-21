import {NgModule} from '@angular/core';
import {RouterModule, Routes} from '@angular/router';
import {UnauthorizedComponent} from './modules/shared/unauthorized/unauthorized.component';
import {AuthGuard} from './auth-guards/auth-guard.service';


const routes: Routes = [
  //{ path: 'unauthorized', component: UnauthorizedComponent },
  {
    path: 'admin',
    //canActivate: [AuthGuard],
    //data: { isAdmin: true },
    loadChildren: () => import('./modules/admin/admin.module').then(m => m.AdminModule)
  },
  {
    path: 'organizer',
    loadChildren: () => import('./modules/organizer/organizer.module').then(m => m.OrganizerModule)
  },
  {
    path: 'shared',
    loadChildren: () => import('./modules/shared/shared.module').then(m => m.SharedModule)
  },
  {
    path: 'volunteer',
    loadChildren: () => import('./modules/volunteer/volunteer.module').then(m => m.VolunteerModule)
  },
  {
    path: 'landingpage',
    loadChildren: () => import('./modules/landingpage/landingpage.module').then(m => m.LandingpageModule)
  },
  {
    path: 'managment',
    loadChildren: () => import('./modules/managment/managment.module').then(m => m.ManagmentModule)
  },

  { path: '**', redirectTo: 'landingpage', pathMatch: 'full' } // Default fallback
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
