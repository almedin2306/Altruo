import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { MyAuthService } from '../../../services/auth-services/my-auth.service';

@Component({
  selector: 'app-organizer-layout',
  standalone: false,
  templateUrl: './organizer-layout.component.html',
  styleUrls: ['./organizer-layout.component.css']
})
export class OrganizerLayoutComponent {

  constructor(
    public router: Router,
    private authService: MyAuthService
  ) {}

  isLinkActive(url: string): boolean {
    return this.router.url.includes(url);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/landingpage/login']);
  }
}
