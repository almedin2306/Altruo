import { Component } from '@angular/core';

@Component({
  selector: 'app-main-landing-page',
  standalone: false,
  templateUrl: './main-landing-page.component.html',
  styleUrl: './main-landing-page.component.css'
})
export class MainLandingPageComponent {
  openLoginForm() {
    alert('Login form will open here.');
  }

  openVolunteerRegistration() {
    alert('Volunteer registration form will open here.');
  }

  openOrganizationRegistration() {
    alert('Organization registration form will open here.');
  }

}
