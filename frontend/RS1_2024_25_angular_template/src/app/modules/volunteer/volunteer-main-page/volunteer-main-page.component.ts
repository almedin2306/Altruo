import { Component } from '@angular/core';
import {Router} from '@angular/router';

@Component({
  selector: 'app-volunteer-main-page',
  standalone: false,
  templateUrl: './volunteer-main-page.component.html',
  styleUrl: './volunteer-main-page.component.css'
})
export class VolunteerMainPageComponent {
  constructor(private router: Router) {
  }




  logout(): void {
    localStorage.removeItem('user');
    this.router.navigateByUrl('login');
  }
}
